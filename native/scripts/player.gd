# The hero. Movement is the first toy: every number here comes from the browser game's src/player.js
# and is described in docs/real/DESIGN-BIBLE.md section 3. Change them there and here together.
class_name Player
extends CharacterBody3D

const RUN := 8.4
const SPRINT := 1.5          # ground sprint multiplier (1.2 while airborne in a sprint)
const JUMP_V := 13.4
const G_UP := 31.0           # gravity while rising
const G_DOWN := 44.0         # gravity while falling
const TERMINAL := 45.0
const GLIDE_SPEED := 11.0
const GLIDE_SINK := 2.3
const DODGE_V := 18.0
const LONG_V := 15.5
const LONG_UP := 9.5
const KICK_UP := 12.6
const KICK_OUT := 8.5
const POUND_V := 40.0
const POUND_R := 3.4
const HOP_V := 10.5          # gust-hop
const DOUBLE_V := 11.8       # Feather Step upgrade
const COYOTE := 0.12
const JUMP_BUFFER := 0.13
const ACC_GROUND := 70.0
const ACC_AIR := 26.0
const ACC_GLIDE := 30.0
const ACC_LONG := 7.0
const ACC_COAST := 6.0       # in the air with the stick let go
const TURN_GROUND := 16.0
const TURN_AIR := 9.0
const SHORT_HOP_DAMP := 9.0

signal landed(speed: float)
signal pounded(at: Vector3)
signal hurt_taken

var yaw := PI                # facing = (sin yaw, 0, cos yaw)
var grounded := false
var coyote := 0.0
var jump_buf := 0.0
var gliding := false
var can_glide := false
var can_double := false
var doubled := false
var dodge_t := 0.0
var dodge_cd := 0.0
var air_dodged := false
var iframes := 0.0
var hurt_t := 0.0
var air_t := 0.0
var land_t := 0.0
var long_j := false
var launched := false        # thrown by something: no short-hop damping until we fall
var wall_t := 0.0
var wall_n := Vector3.ZERO
var pound := false
var pound_t := 0.0
var sprint := false
var still_t := 0.0
var gust_hops := 0
var max_gust_hops := 1
var lift := 0.0              # rising air: set each frame by anything that lifts
var wading := false
var frozen := false
var hp := 3
var max_hp := 3
var last_safe := Vector3.ZERO
var safe_t := 0.0
var water_level := -INF      # set by the level: wading below this inside the pond
var in_water_at: Callable    # (Vector3) -> bool

var model: Node3D
var sail: Node3D
var body_mesh: MeshInstance3D

func _ready() -> void:
	floor_max_angle = deg_to_rad(50)
	floor_snap_length = 0.55
	floor_stop_on_slope = true
	safe_margin = 0.02
	var cs := CollisionShape3D.new()
	var cap := CapsuleShape3D.new()
	cap.radius = 0.45
	cap.height = 1.8
	cs.shape = cap
	cs.position.y = 0.9
	add_child(cs)
	_build_look()
	last_safe = global_position

func facing() -> Vector3:
	return Vector3(sin(yaw), 0, cos(yaw))

func teleport(p: Vector3, y := yaw) -> void:
	global_position = p
	velocity = Vector3.ZERO
	yaw = y
	grounded = false
	last_safe = p

func gust_hop() -> bool:
	if grounded or gust_hops >= max_gust_hops:
		return false
	gust_hops += 1
	velocity.y = maxf(velocity.y, HOP_V)
	launched = true
	return true

func step(dt: float, pad: Pad, cam_yaw: float) -> void:
	var v := velocity
	iframes -= dt; dodge_cd -= dt; hurt_t -= dt; land_t -= dt
	var m := Vector2.ZERO if frozen else pad.move
	var mag := minf(1.0, m.length())
	# camera-relative wish direction: forward is away from the camera
	var fwd := Vector3(-sin(cam_yaw), 0, -cos(cam_yaw))
	var right := Vector3(cos(cam_yaw), 0, -sin(cam_yaw))
	var wish := fwd * -m.y + right * m.x
	var wl := wish.length()
	if wl > 0.001:
		wish /= wl

	# ground pound: dodge in the air with the stick let go
	if not frozen and pad.is_pressed("dodge") and not grounded and wl < 0.001 and not pound and air_t > 0.1:
		pound = true; pound_t = 0.16; long_j = false; v = Vector3.ZERO
		pad.consume("dodge")
	if pound:
		pound_t -= dt
		v.x = 0; v.z = 0
		v.y = 0.0 if pound_t > 0 else -POUND_V

	# dodge, or air dash once per airtime
	if not frozen and pad.is_pressed("dodge") and dodge_cd <= 0 and (grounded or not air_dodged):
		var d := wish if wl > 0.001 else facing()
		v.x = d.x * DODGE_V; v.z = d.z * DODGE_V
		if not grounded:
			v.y = maxf(v.y, 3.5); air_dodged = true
		yaw = atan2(d.x, d.z)
		dodge_t = 0.3; dodge_cd = 0.65; iframes = maxf(iframes, 0.38)
	dodge_t -= dt

	# sprint: a toggle that lasts until you stop
	if not frozen and pad.is_pressed("sprint") and mag > 0.2:
		sprint = not sprint
	still_t = still_t + dt if mag < 0.2 else 0.0
	if still_t > 0.25 or frozen:
		sprint = false

	# horizontal movement: ease toward the target velocity
	var max_sp: float
	if long_j: max_sp = LONG_V
	elif gliding: max_sp = GLIDE_SPEED
	else: max_sp = RUN * (SPRINT if sprint and grounded else (1.2 if sprint else 1.0))
	if wading: max_sp *= 0.6
	if dodge_t <= 0 and not pound:
		var acc := ACC_GROUND if grounded else (ACC_LONG if long_j else (ACC_GLIDE if gliding else ACC_AIR))
		if mag <= 0.01 and not grounded:
			acc = ACC_COAST
		var target := wish * mag * max_sp
		var hv := Vector2(v.x, v.z)
		var tv := Vector2(target.x, target.z)
		hv = hv.move_toward(tv, acc * dt)
		v.x = hv.x; v.z = hv.y
		if mag > 0.05:
			var dd := wrapf(atan2(wish.x, wish.z) - yaw, -PI, PI)
			yaw += dd * minf(1.0, dt * (TURN_GROUND if grounded else TURN_AIR))

	# jumps
	if not frozen and pad.is_pressed("jump"):
		jump_buf = JUMP_BUFFER
	jump_buf -= dt; coyote -= dt; wall_t -= dt
	if jump_buf > 0 and coyote > 0 and dodge_t > 0 and grounded:
		# long jump: jump out of a ground dodge
		var f := facing()
		v.x = f.x * LONG_V; v.z = f.z * LONG_V; v.y = LONG_UP
		dodge_t = 0; long_j = true; launched = true
		_leave_ground()
	elif jump_buf > 0 and not grounded and wall_t > 0 and coyote <= 0 and not frozen and not pound:
		# wall kick
		v.x = wall_n.x * KICK_OUT; v.z = wall_n.z * KICK_OUT; v.y = KICK_UP
		yaw = atan2(wall_n.x, wall_n.z); wall_t = 0; jump_buf = 0; long_j = false
		air_dodged = false; launched = true
	elif jump_buf > 0 and coyote > 0:
		v.y = JUMP_V
		_leave_ground()
	elif jump_buf > 0 and not grounded and not pound and can_double and not doubled and coyote <= 0 and air_t > 0.08 and not frozen:
		v.y = DOUBLE_V; jump_buf = 0; doubled = true; launched = false; gliding = false
	# short hop: let go of jump early while rising
	if not pad.is_held("jump") and v.y > 0 and not grounded and lift <= 0 and not launched:
		v.y -= v.y * minf(1.0, dt * SHORT_HOP_DAMP)

	# gravity, glide, rising air
	var was_gliding := gliding
	gliding = not grounded and can_glide and pad.is_held("jump") and v.y < 1 and dodge_t <= 0 and not frozen and air_t > 0.12 and not pound and not long_j
	if not grounded:
		air_t += dt
		if gliding and v.y <= -GLIDE_SINK:
			v.y += (-GLIDE_SINK - v.y) * minf(1.0, dt * 12)
		elif not pound:
			v.y -= (G_UP if v.y > 0 else G_DOWN) * dt
		if lift > 0:
			v.y += (lift - v.y) * minf(1.0, dt * 6)
		v.y = maxf(v.y, -TERMINAL)
		if v.y < 0:
			launched = false
	lift = 0.0

	# move
	var was_grounded := grounded
	var fall_speed := v.y
	velocity = v
	if not was_grounded or v.y > 0:
		floor_snap_length = 0.0 if v.y > 0 else 0.55
	else:
		floor_snap_length = 0.55
	move_and_slide()

	# walls you can kick off (trees, rocks, pillars, steep cliffs)
	if not is_on_floor() and get_slide_collision_count() > 0 and velocity.y < 6:
		for i in get_slide_collision_count():
			var n := get_slide_collision(i).get_normal()
			if absf(n.y) < 0.5:
				wall_n = Vector3(n.x, 0, n.z).normalized(); wall_t = 0.2; long_j = false
				break

	# ground
	if is_on_floor() and velocity.y <= 0.01:
		if not was_grounded:
			if air_t > 0.25:
				land_t = 0.12
				landed.emit(-fall_speed)
			if pound:
				_pound_land()
		long_j = false
		grounded = true; coyote = COYOTE; air_dodged = false; doubled = false; gust_hops = 0; air_t = 0; launched = false
		velocity.y = 0
	else:
		if was_grounded:
			air_t = 0
		grounded = false
	wading = grounded and in_water_at.is_valid() and in_water_at.call(global_position)

	# remember the last safe spot; fall off the world and you come back there, one heart lighter
	if grounded:
		safe_t -= dt
		if safe_t <= 0 and _safe_here():
			safe_t = 0.4; last_safe = global_position
	if global_position.y < -45:
		take_hit(global_position, true)
		teleport(last_safe, yaw)

	_pose(dt)

func _leave_ground() -> void:
	jump_buf = 0; coyote = 0; grounded = false

func _safe_here() -> bool:
	# at least 2.2 m from any edge: probe the ground in eight directions
	var space := get_world_3d().direct_space_state
	for k in 8:
		var a := TAU * k / 8.0
		var from := global_position + Vector3(cos(a) * 2.2, 1.0, sin(a) * 2.2)
		var q := PhysicsRayQueryParameters3D.create(from, from + Vector3(0, -4, 0))
		q.exclude = [get_rid()]
		if space.intersect_ray(q).is_empty():
			return false
	return true

func _pound_land() -> void:
	pound = false; land_t = 0.25; dodge_cd = 0.3
	pounded.emit(global_position)

func take_hit(from: Vector3, fall := false) -> bool:
	if not fall and (iframes > 0 or frozen):
		return false
	hp -= 1; iframes = 1.1; hurt_t = 1.1
	if not fall:
		var d := Vector3(global_position.x - from.x, 0, global_position.z - from.z)
		d = d.normalized() if d.length() > 0.01 else -facing()
		velocity = Vector3(d.x * 11, 7, d.z * 11); grounded = false; dodge_t = 0.18
	hurt_taken.emit()
	return true

# ---------- greybox look: a hooded figure with a nose so you can see where it faces ----------
func _build_look() -> void:
	model = Node3D.new()
	add_child(model)
	var cloak := StandardMaterial3D.new()
	cloak.albedo_color = Color(0.13, 0.17, 0.33)
	var trim := StandardMaterial3D.new()
	trim.albedo_color = Color(0.85, 0.68, 0.3)
	body_mesh = MeshInstance3D.new()
	var body := CylinderMesh.new()
	body.top_radius = 0.28; body.bottom_radius = 0.5; body.height = 1.2
	body_mesh.mesh = body; body_mesh.material_override = cloak; body_mesh.position.y = 0.6
	model.add_child(body_mesh)
	var head := MeshInstance3D.new()
	var hs := SphereMesh.new(); hs.radius = 0.3; hs.height = 0.6
	head.mesh = hs; head.material_override = cloak; head.position.y = 1.45
	model.add_child(head)
	var hood := MeshInstance3D.new()
	var hc := CylinderMesh.new(); hc.top_radius = 0.0; hc.bottom_radius = 0.3; hc.height = 0.5
	hood.mesh = hc; hood.material_override = cloak; hood.position = Vector3(0, 1.75, -0.12); hood.rotation.x = -0.5
	model.add_child(hood)
	var face := MeshInstance3D.new()
	var fb := BoxMesh.new(); fb.size = Vector3(0.36, 0.14, 0.1)
	face.mesh = fb; face.material_override = trim; face.position = Vector3(0, 1.45, 0.27)
	model.add_child(face)
	var staff := MeshInstance3D.new()
	var sc := CylinderMesh.new(); sc.top_radius = 0.04; sc.bottom_radius = 0.04; sc.height = 1.9
	staff.mesh = sc; staff.material_override = trim; staff.position = Vector3(0.45, 0.95, 0.1)
	model.add_child(staff)
	# the glide sail: a half ring over the head
	sail = MeshInstance3D.new()
	var tm := TorusMesh.new(); tm.inner_radius = 1.1; tm.outer_radius = 1.25
	(sail as MeshInstance3D).mesh = tm
	var sm := StandardMaterial3D.new()
	sm.albedo_color = Color(0.67, 0.95, 1.0); sm.emission_enabled = true; sm.emission = Color(0.5, 0.9, 1.0)
	(sail as MeshInstance3D).material_override = sm
	sail.position.y = 2.0; sail.scale = Vector3(1, 1, 0.55); sail.visible = false
	model.add_child(sail)

func _pose(dt: float) -> void:
	model.rotation.y = yaw
	var tilt := 0.5 if gliding else 0.0
	model.rotation.x += (tilt - model.rotation.x) * minf(1.0, dt * 8)
	sail.visible = gliding
	var sq := 1.0 - land_t * 1.6 if land_t > 0 else 1.0
	model.scale = Vector3(1.0 / sqrt(sq), sq, 1.0 / sqrt(sq))
	model.visible = not (iframes > 0 and hurt_t > 0 and int(Time.get_ticks_msec() / 50) % 2 == 0)
