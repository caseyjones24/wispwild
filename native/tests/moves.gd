# Scripted checks that the hero's movement matches the design bible (section 3).
# Run: godot --headless --path native -- --test=moves
extends Node

var main
var fails := 0

func frames(n: int, pad: Pad) -> void:
	for i in n:
		# a pressed button is pressed for the first frame only
		var p := Pad.make(pad.move, pad.held.keys(), pad.pressed.keys() if i == 0 else [])
		main.override_pad = p
		await get_tree().physics_frame
	main.override_pad = Pad.new()

func settle(at: Vector3, yaw := 0.0) -> void:
	main.player.teleport(at, yaw)
	main.cam.cam_yaw = yaw + PI # camera behind: stick forward runs along the facing
	await frames(40, Pad.new())

func check(name: String, got: float, want: float, tol: float) -> void:
	var ok := absf(got - want) <= tol
	if not ok: fails += 1
	print("%s  %-34s got %7.2f  want %7.2f +- %.2f" % ["PASS" if ok else "FAIL", name, got, want, tol])

func run(m) -> void:
	main = m
	var pl: Player = main.player
	var flat: Vector3 = Emberfall.P("main", 0, 0, 1.0) # the heartstone dais is flat
	flat.x += 3.6 # stand on the dais beside the crystal

	# full jump
	await settle(flat)
	var y0 := pl.global_position.y
	var top := y0
	await frames(1, Pad.make(Vector2.ZERO, ["jump"], ["jump"]))
	for i in 60:
		await frames(1, Pad.make(Vector2.ZERO, ["jump"]))
		top = maxf(top, pl.global_position.y)
	check("full jump apex (m)", top - y0, 2.9, 0.15)

	# short hop
	await settle(flat)
	top = pl.global_position.y
	await frames(1, Pad.make(Vector2.ZERO, ["jump"], ["jump"]))
	for i in 60:
		await frames(1, Pad.new())
		top = maxf(top, pl.global_position.y)
	check("tap jump apex (m)", top - y0, 0.9, 0.4)

	# run speed on the flat path north from the dais
	await settle(Emberfall.P("main", 2, 12, 1.0), PI)
	await frames(60, Pad.make(Vector2(0, -1)))
	check("run speed (m/s)", Vector2(pl.velocity.x, pl.velocity.z).length(), 8.4, 0.1)

	# dodge distance
	await settle(flat, 0.0)
	var p0 := pl.global_position
	await frames(1, Pad.make(Vector2(0, -1), [], ["dodge"]))
	await frames(17, Pad.new())
	check("dodge distance (m)", Vector2(pl.global_position.x - p0.x, pl.global_position.z - p0.z).length(), 5.4, 0.8)

	# long jump: dodge, then jump inside the dodge (on the flat dais, so the ground does not lift us)
	await settle(flat - Vector3(3.6, 0, 0) + Vector3(-1.0, 0, 3.5), PI / 2)
	await frames(1, Pad.make(Vector2(0, -1), [], ["dodge"]))
	await frames(3, Pad.make(Vector2(0, -1)))
	y0 = pl.global_position.y
	top = y0
	await frames(1, Pad.make(Vector2(0, -1), ["jump"], ["jump"]))
	check("long jump take-off speed (m/s)", Vector2(pl.velocity.x, pl.velocity.z).length(), 15.5, 0.6)
	for i in 30:
		await frames(1, Pad.make(Vector2(0, -1), ["jump"]))
		top = maxf(top, pl.global_position.y)
	check("long jump rise (m)", top - y0, 1.46, 0.2)

	# glide: jump off the west hill and hold A
	await settle(Emberfall.P("main", -26, -8, 1.0), 0.0)
	await frames(1, Pad.make(Vector2.ZERO, ["jump"], ["jump"]))
	await frames(70, Pad.make(Vector2(0, -1), ["jump"]))
	check("glide sink (m/s)", -pl.velocity.y, 2.3, 0.1)
	check("glide speed (m/s)", Vector2(pl.velocity.x, pl.velocity.z).length(), 11.0, 0.3)
	if not pl.gliding: fails += 1; print("FAIL  not gliding")

	# ground pound: jump, let go of the stick, dodge at the top
	await settle(flat)
	var pounds := [0]
	pl.pounded.connect(func(_p): pounds[0] += 1)
	await frames(1, Pad.make(Vector2.ZERO, ["jump"], ["jump"]))
	await frames(20, Pad.make(Vector2.ZERO, ["jump"]))
	await frames(1, Pad.make(Vector2.ZERO, [], ["dodge"]))
	await frames(11, Pad.new())
	check("pound fall speed (m/s)", -pl.velocity.y, 40.0, 0.5)
	await frames(40, Pad.new())
	check("pound landed", pounds[0], 1, 0)

	# wall kick off a standing stone in Terra's ring
	var a := 0.4
	var stone := Emberfall.P("main", -4 + cos(a) * 6.5, -40 + sin(a) * 6.5)
	var toward := Vector3(stone.x - (-4 * 1.6), 0, stone.z - (-40 * 1.6)).normalized() # from the ring's centre outward
	var start := Vector3(stone.x, 0, stone.z) - toward * 4.0
	start.y = Emberfall.P("main", (start.x) / 1.6, start.z / 1.6, 1.0).y
	var yaw := atan2(toward.x, toward.z)
	await settle(start, yaw)
	await frames(8, Pad.make(Vector2(0, -1)))
	await frames(1, Pad.make(Vector2(0, -1), ["jump"], ["jump"]))
	var kicked := false
	for i in 40:
		if pl.wall_t > 0 and not pl.grounded:
			await frames(1, Pad.make(Vector2(0, -1), ["jump"], ["jump"]))
			kicked = true
			break
		await frames(1, Pad.make(Vector2(0, -1), ["jump"]))
	check("wall kick fired", 1 if kicked else 0, 1, 0)
	check("wall kick up speed (m/s)", pl.velocity.y, 12.6, 1.0)

	# gust-hop in the air
	await settle(flat)
	await frames(1, Pad.make(Vector2.ZERO, ["jump"], ["jump"]))
	await frames(25, Pad.make(Vector2.ZERO, ["jump"]))
	pl.gust_hop()
	check("gust-hop speed (m/s)", pl.velocity.y, 10.5, 0.01)
	check("second gust-hop refused", 1 if pl.gust_hop() else 0, 0, 0)

	print("RESULT %s (%d failed)" % ["PASS" if fails == 0 else "FAIL", fails])
	get_tree().quit(1 if fails else 0)
