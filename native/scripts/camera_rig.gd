# Third-person orbit camera. Numbers and rules from docs/real/DESIGN-BIBLE.md section 4:
# free on the right stick, drifts behind you when left alone, looks up by pulling in and aiming high,
# and when something blocks the view it rises over it rather than zooming into the hero's back.
class_name CameraRig
extends Camera3D

const DIST := 9.5
const DIST_GLIDE := 11.5
const CAM_MIN := 5.0
const YAW_SPEED := 2.9
const PITCH_SPEED := 1.9
const PITCH_MIN := -0.85
const PITCH_MAX := 1.15

var player: Player
var cam_yaw := 0.0           # camera sits at target + (sin yaw, ., cos yaw) * dist
var pitch := 0.32
var idle := 0.0
var dist_now := DIST
var target := Vector3.ZERO
var clip := DIST
var lift_now := 0.0
var shake := 0.0
var mouse := Vector2.ZERO

func _ready() -> void:
	fov = 58
	near = 0.2
	far = 1500

func _unhandled_input(e: InputEvent) -> void:
	if e is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
		mouse += e.relative

func snap() -> void:
	target = player.global_position + Vector3(0, 1.7, 0)
	step(0.0, Pad.new(), true)

func step(dt: float, pad: Pad, snap_now := false) -> void:
	var lx := pad.look.x
	var ly := pad.look.y
	cam_yaw -= lx * YAW_SPEED * dt + mouse.x * 0.0026
	pitch += ly * PITCH_SPEED * dt + mouse.y * 0.002
	idle = 0.0 if (lx != 0 or ly != 0 or mouse != Vector2.ZERO) else idle + dt
	mouse = Vector2.ZERO
	var sp := Vector2(player.velocity.x, player.velocity.z).length()
	if idle > 1.1 and sp > 2.0:
		# drift behind the hero, but never swing round when running at the camera
		var d := wrapf((player.yaw - PI) - cam_yaw, -PI, PI)
		if absf(d) < 2.3:
			cam_yaw += d * minf(1.0, dt * 0.9)
	pitch = clampf(pitch, PITCH_MIN, PITCH_MAX)

	var want := DIST_GLIDE if player.gliding else DIST
	dist_now += (want - dist_now) * minf(1.0, dt * 2)
	var t := player.global_position + Vector3(0, 1.7, 0)
	if snap_now:
		target = t
	else:
		var k := minf(1.0, dt * 12)
		target.x += (t.x - target.x) * k
		target.z += (t.z - target.z) * k
		target.y += (t.y - target.y) * minf(1.0, dt * 7)

	var up := maxf(0.0, -pitch) / 0.85 # 0 level, 1 looking all the way up
	var dist := dist_now * (1.0 - 0.42 * up)
	var cp := cos(pitch)
	var dir := Vector3(sin(cam_yaw) * cp, sin(pitch), cos(cam_yaw) * cp)

	# something between camera and hero: come in, but never nearer than CAM_MIN; rise over it instead
	var lift := 0.0
	var space := get_world_3d().direct_space_state
	var q := PhysicsRayQueryParameters3D.create(target, target + dir * dist)
	q.exclude = [player.get_rid()]
	var hit := space.intersect_ray(q)
	if not hit.is_empty() and hit.normal.y < 0.6: # a wall, a tree, a rock; terrain only lifts the camera (below)
		var d: float = target.distance_to(hit.position) - 0.6
		dist = maxf(CAM_MIN, d)
		if d < CAM_MIN:
			lift = clampf(CAM_MIN - d, 0.0, 5.0)
	clip = dist if snap_now else minf(dist, clip + dt * 5)
	lift_now += (lift - lift_now) * (1.0 if snap_now else minf(1.0, dt * 4))
	var pos := target + dir * clip + Vector3(0, 0.6 + lift_now, 0)
	# never sink into a hill
	var gq := PhysicsRayQueryParameters3D.create(pos + Vector3(0, 6, 0), pos + Vector3(0, -2, 0))
	gq.exclude = [player.get_rid()]
	var gh := space.intersect_ray(gq)
	if not gh.is_empty() and pos.y < gh.position.y + 0.7:
		pos.y = gh.position.y + 0.7
	if shake > 0:
		pos += Vector3(randf() - 0.5, randf() - 0.5, 0) * shake
		shake = maxf(0.0, shake - dt * 1.6)
	global_position = pos
	look_at(target + Vector3(0, up * up * 11, 0), Vector3.UP)
