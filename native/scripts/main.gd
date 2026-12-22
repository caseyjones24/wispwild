# The vertical slice: Emberfall. Builds the greybox island, the hero and the camera, and runs the loop.
# Command-line options (after `--`): --test=<name> runs a scripted test and quits;
# --shot=<file.png> --at=x,y,z --yaw=<rad> --pitch=<rad> --frames=<n> saves a screenshot and quits.
extends Node3D

var player: Player
var cam: CameraRig
var override_pad: Pad = null   # set by tests each physics frame
var args := {}
var ground_mat: StandardMaterial3D
var pond_y := 0.0
var pond_c := Vector3.ZERO
var pond_r := 0.0

func _ready() -> void:
	for a in OS.get_cmdline_user_args():
		var kv := a.trim_prefix("--").split("=", true, 1)
		args[kv[0]] = kv[1] if kv.size() > 1 else "1"
	_build_environment()
	_build_world()
	player = Player.new()
	player.name = "Player"
	add_child(player)
	player.can_glide = true # the slice starts with Gale's glide on for now; wisps come next
	player.in_water_at = func(p: Vector3) -> bool:
		return Vector2(p.x - pond_c.x, p.z - pond_c.z).length() < pond_r and p.y < pond_y + 0.05
	cam = CameraRig.new()
	cam.player = player
	add_child(cam)
	cam.make_current()
	var start := Emberfall.P("main", 0, 46, 0.2) # the bridge landing
	if args.has("at"):
		var p: PackedStringArray = args.at.split(",")
		start = Vector3(float(p[0]), float(p[1]), float(p[2]))
	player.teleport(start, PI)
	cam.cam_yaw = float(args.get("yaw", "0"))
	cam.pitch = float(args.get("pitch", "0.32"))
	cam.snap()
	if args.has("test") or args.has("shot"):
		get_tree().create_timer(float(args.get("timeout", "80"))).timeout.connect(func():
			print("TIMEOUT"); get_tree().quit(2))
	if args.has("test"):
		var t: Node = load("res://tests/%s.gd" % args.test).new()
		t.name = "Test"
		add_child(t)
		t.call_deferred("run", self)
	elif args.has("shot"):
		_shoot.call_deferred()
	else:
		Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _shoot() -> void:
	for i in int(args.get("frames", "30")):
		await get_tree().process_frame
	var img := get_viewport().get_texture().get_image()
	img.save_png(args.shot)
	print("saved ", args.shot)
	get_tree().quit()

func _physics_process(dt: float) -> void:
	var pad := override_pad if override_pad else Pad.from_input()
	player.step(dt, pad, cam.cam_yaw)
	cam.step(dt, pad)
	if pad.is_pressed("spell2") and not player.grounded:
		player.gust_hop() # placeholder until the wisps arrive: Y in the air is a gust-hop

func _unhandled_input(e: InputEvent) -> void:
	if e is InputEventKey and e.pressed and e.physical_keycode == KEY_ESCAPE:
		Input.mouse_mode = Input.MOUSE_MODE_VISIBLE
	elif e is InputEventMouseButton and e.pressed:
		Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

# ---------- environment: the asleep palette (cool, dim) ----------
func _build_environment() -> void:
	var env := Environment.new()
	var sky := Sky.new()
	var sm := ProceduralSkyMaterial.new()
	sm.sky_top_color = Color(0.17, 0.2, 0.32)
	sm.sky_horizon_color = Color(0.49, 0.54, 0.65)
	sm.ground_bottom_color = Color(0.12, 0.13, 0.2)
	sm.ground_horizon_color = Color(0.49, 0.54, 0.65)
	sky.sky_material = sm
	env.background_mode = Environment.BG_SKY
	env.sky = sky
	env.ambient_light_source = Environment.AMBIENT_SOURCE_SKY
	env.ambient_light_energy = 0.9
	env.tonemap_mode = Environment.TONE_MAPPER_FILMIC
	env.fog_enabled = true
	env.fog_light_color = Color(0.45, 0.5, 0.62)
	env.fog_density = 0.0035
	env.fog_sky_affect = 0.3
	var we := WorldEnvironment.new()
	we.environment = env
	add_child(we)
	var sun := DirectionalLight3D.new()
	sun.rotation = Vector3(deg_to_rad(-50), deg_to_rad(35), 0)
	sun.light_energy = 1.1
	sun.light_color = Color(0.9, 0.92, 1.0)
	sun.shadow_enabled = true
	sun.directional_shadow_max_distance = 120
	add_child(sun)

# ---------- greybox Emberfall ----------
func _build_world() -> void:
	ground_mat = StandardMaterial3D.new()
	ground_mat.vertex_color_use_as_albedo = true
	ground_mat.roughness = 0.95
	for isl in Emberfall.ISLANDS:
		add_child(Emberfall.build(isl, ground_mat))
	# pond
	pond_c = Emberfall.P("main", Emberfall.POND.lx, Emberfall.POND.lz)
	pond_y = Emberfall.POND.level
	pond_r = Emberfall.POND.r * Emberfall.SC
	# you wade, you don't sink: an invisible floor 0.75 m under the surface
	var floor_sh := CylinderShape3D.new(); floor_sh.radius = pond_r + 1.0; floor_sh.height = 0.4
	_static(Vector3(pond_c.x, pond_y - 0.95, pond_c.z), floor_sh, 0.0, [])
	var water := MeshInstance3D.new()
	var wm := CylinderMesh.new(); wm.top_radius = pond_r + 1.5; wm.bottom_radius = pond_r + 1.5; wm.height = 0.05
	water.mesh = wm
	var wmat := StandardMaterial3D.new()
	wmat.albedo_color = Color(0.3, 0.45, 0.6, 0.7); wmat.transparency = BaseMaterial3D.TRANSPARENCY_ALPHA; wmat.roughness = 0.1
	water.material_override = wmat
	water.position = Vector3(pond_c.x, pond_y, pond_c.z)
	add_child(water)
	var rng := RandomNumberGenerator.new()
	rng.seed = 2
	var main_isl: Dictionary = Emberfall.ISLANDS[0]
	# hand-placed landmarks first, so scatter never buries them (a lesson from the browser game)
	var keep_clear := [Vector2(0, 0), Vector2(6, 34), Vector2(22, -30), Vector2(-26, -8), Vector2(-4, -40), Vector2(24, 12), Vector2(17, 25), Vector2(-14, 30), Vector2(0, 46)]
	var keep_r := [12.0, 6.0, 9.0, 13.0, 9.0, 13.0, 10.0, 7.0, 8.0]
	_brazier(Emberfall.P("main", 6, 34))
	_brazier(Emberfall.P("main", 22, -30))
	_brazier(Emberfall.P("perch", 0, 0))
	_heartstone(Emberfall.P("main", 0, 0))
	for i in 7: # the stone ring where Terra waits
		var a := TAU * i / 7.0 + 0.4
		_pillar(Emberfall.P("main", -4 + cos(a) * 6.5, -40 + sin(a) * 6.5, -0.2), 1.5, 3.2, Color(0.55, 0.53, 0.55))
	_box(Emberfall.P("main", 15, 27), Vector3(6, 5, 5), -2.2, Color(0.75, 0.7, 0.62)) # cottages
	_box(Emberfall.P("main", 22, 22), Vector3(6, 5, 5), 2.6, Color(0.75, 0.7, 0.62))
	_box(Emberfall.P("main", 23, 31), Vector3(5, 2, 5), 1.1, Color(0.6, 0.56, 0.5)) # the ruined house
	_pillar(Emberfall.P("main", 13, 19), 1.3, 1.6, Color(0.6, 0.6, 0.62)) # well
	_pillar(Emberfall.P("main", -14, 30), 2.6, 11.0, Color(0.72, 0.68, 0.6)) # windmill tower
	# scatter: trees and rocks, seeded so the island is identical every run
	var trees := 0
	var tries := 0
	while trees < 110 and tries < 3000:
		tries += 1
		var ang := rng.randf() * TAU
		var r := sqrt(rng.randf()) * 50.0
		var lx := cos(ang) * r
		var lz := sin(ang) * r
		if r > Emberfall.edge_r(main_isl, ang) - 2.5 or Emberfall.dist_to_paths(main_isl, lx, lz) < 2.2:
			continue
		var blocked := false
		for k in keep_clear.size():
			if Vector2(lx, lz).distance_to(keep_clear[k]) < keep_r[k]:
				blocked = true
		if Vector2(lx - Emberfall.POND.lx, lz - Emberfall.POND.lz).length() < Emberfall.POND.r + 3:
			blocked = true
		if blocked:
			continue
		if rng.randf() < 0.72:
			_tree(Emberfall.P("main", lx, lz, -0.1), rng.randf_range(0.8, 1.3))
			trees += 1
		else:
			_rock(Emberfall.P("main", lx, lz, -0.3), rng.randf_range(0.7, 1.8), rng.randf() * TAU)

func _static(pos: Vector3, shape: Shape3D, shape_y: float, meshes: Array) -> StaticBody3D:
	var b := StaticBody3D.new()
	b.position = pos
	var cs := CollisionShape3D.new()
	cs.shape = shape
	cs.position.y = shape_y
	b.add_child(cs)
	for m in meshes:
		b.add_child(m)
	add_child(b)
	return b

func _mat(c: Color) -> StandardMaterial3D:
	var m := StandardMaterial3D.new()
	m.albedo_color = c
	m.roughness = 0.9
	return m

func _mesh(mesh: Mesh, c: Color, y: float) -> MeshInstance3D:
	var mi := MeshInstance3D.new()
	mi.mesh = mesh
	mi.material_override = _mat(c)
	mi.position.y = y
	return mi

func _tree(p: Vector3, s: float) -> void:
	var trunk := CylinderMesh.new(); trunk.top_radius = 0.22 * s; trunk.bottom_radius = 0.35 * s; trunk.height = 2.4 * s
	var crown := CylinderMesh.new(); crown.top_radius = 0.0; crown.bottom_radius = 1.9 * s; crown.height = 4.2 * s
	var cs := CylinderShape3D.new(); cs.radius = 0.4 * s; cs.height = 6.0 * s
	_static(p, cs, 3.0 * s, [_mesh(trunk, Color(0.4, 0.3, 0.22), 1.2 * s), _mesh(crown, Color(0.25, 0.45, 0.28), 4.2 * s)])

func _rock(p: Vector3, s: float, rot: float) -> void:
	var rm := SphereMesh.new(); rm.radius = 1.0 * s; rm.height = 1.4 * s; rm.radial_segments = 7; rm.rings = 4
	var sh := SphereShape3D.new(); sh.radius = 0.9 * s
	var b := _static(p, sh, 0.3 * s, [_mesh(rm, Color(0.5, 0.49, 0.5), 0.35 * s)])
	b.rotation.y = rot

func _pillar(p: Vector3, r: float, h: float, c: Color) -> void:
	var m := CylinderMesh.new(); m.top_radius = r * 0.85; m.bottom_radius = r; m.height = h
	var sh := CylinderShape3D.new(); sh.radius = r; sh.height = h
	_static(p, sh, h / 2, [_mesh(m, c, h / 2)])

func _box(p: Vector3, size: Vector3, rot: float, c: Color) -> void:
	var m := BoxMesh.new(); m.size = size
	var sh := BoxShape3D.new(); sh.size = size
	var b := _static(p, sh, size.y / 2, [_mesh(m, c, size.y / 2)])
	b.rotation.y = rot

func _brazier(p: Vector3) -> void:
	var base := CylinderMesh.new(); base.top_radius = 0.42; base.bottom_radius = 0.62; base.height = 1.9
	var bowl := CylinderMesh.new(); bowl.top_radius = 1.05; bowl.bottom_radius = 0.5; bowl.height = 0.6
	var sh := CylinderShape3D.new(); sh.radius = 1.0; sh.height = 2.4
	_static(p, sh, 1.2, [_mesh(base, Color(0.55, 0.53, 0.58), 0.95), _mesh(bowl, Color(0.3, 0.29, 0.35), 2.2)])

func _heartstone(p: Vector3) -> void:
	var dais := CylinderMesh.new(); dais.top_radius = 5.2; dais.bottom_radius = 5.8; dais.height = 0.5
	var crystal := SphereMesh.new(); crystal.radius = 1.5; crystal.height = 6.3; crystal.radial_segments = 4; crystal.rings = 2
	var sh := CylinderShape3D.new(); sh.radius = 1.2; sh.height = 1.2
	var b := _static(p, sh, 0.6, [_mesh(dais, Color(0.6, 0.58, 0.65), 0.2), _mesh(crystal, Color(0.23, 0.25, 0.36), 5.0)])
	var dc := CylinderShape3D.new(); dc.radius = 5.5; dc.height = 0.5
	var cs := CollisionShape3D.new(); cs.shape = dc; cs.position.y = 0.2
	b.add_child(cs)
