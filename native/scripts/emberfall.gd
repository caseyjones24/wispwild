# Emberfall, greybox. The ground is the browser game's height function (src/world.js), so every
# distance in the design bible holds. Local coordinates: x east, z south, in metres from the island centre.
# The main island's ground level is y = 0 (the browser game's 2).
class_name Emberfall
extends RefCounted

const SC := 1.6 # the story islands are 1.6 times their design size

static func hash2(x: float, z: float) -> float:
	var s := sin(x * 127.1 + z * 311.7) * 43758.5453
	return s - floor(s)

static func vnoise(x: float, z: float) -> float:
	var xi := floorf(x)
	var zi := floorf(z)
	var fx := x - xi
	var fz := z - zi
	fx = fx * fx * (3.0 - 2.0 * fx)
	fz = fz * fz * (3.0 - 2.0 * fz)
	var a := hash2(xi, zi)
	var b := hash2(xi + 1.0, zi)
	var c := hash2(xi, zi + 1.0)
	var d := hash2(xi + 1.0, zi + 1.0)
	return a + (b - a) * fx + (c - a) * fz + (a - b - c + d) * fx * fz

static func fbm(x: float, z: float) -> float:
	var v := 0.0
	var a := 0.5
	for i in 4:
		v += a * vnoise(x, z)
		x = x * 2.03 + 7.1
		z = z * 2.03 + 3.7
		a *= 0.5
	return v

static func g(dx: float, dz: float, s: float) -> float:
	return exp(-(dx * dx + dz * dz) / (2.0 * s * s))

static func sstep(a: float, b: float, x: float) -> float:
	var t := clampf((x - a) / (b - a), 0.0, 1.0)
	return t * t * (3.0 - 2.0 * t)

# Each island: centre (world), design radius R, scale S, underside depth, edge wobble, seed, height kind, paths.
const ISLANDS := [
	{ "id": "main", "c": Vector3(0, 0, 0), "R": 52.0, "S": SC, "depth": 34.0, "seed": 2, "wob": 0.09, "h": "main",
	  "paths": [[[0, 52], [2, 40], [5, 30], [2, 16], [0, 8]], [[2, 16], [-10, 10], [-18, 2], [-24, -6]], [[0, -8], [2, -22], [-2, -36]], [[4, -6], [14, -18], [20, -27]], [[5, 30], [13, 26]]] },
	{ "id": "perch", "c": Vector3(-26 * SC - 38, 7, -8 * SC - 2), "R": 8.0, "S": 1.0, "depth": 9.0, "seed": 3, "wob": 0.1, "h": "perch", "paths": [] },
	{ "id": "step1", "c": Vector3(30 * SC + 3, 6.4, 24 * SC - 2), "R": 2.7, "S": 1.0, "depth": 3.5, "seed": 4, "wob": 0.12, "h": "flat", "paths": [] },
	{ "id": "step2", "c": Vector3(30 * SC + 7, 9.1, 24 * SC - 9), "R": 2.7, "S": 1.0, "depth": 3.5, "seed": 5, "wob": 0.12, "h": "flat", "paths": [] },
	{ "id": "crown", "c": Vector3(30 * SC + 1, 11.6, 24 * SC - 16), "R": 6.0, "S": 1.0, "depth": 7.0, "seed": 6, "wob": 0.1, "h": "crown", "paths": [] },
]

const POND := { "lx": 24.0, "lz": 12.0, "r": 9.5, "level": -1.55 }

static func height(kind: String, x: float, z: float) -> float:
	match kind:
		"main":
			return (fbm(x * 0.045 + 10, z * 0.045 + 3) - 0.5) * 2.2 \
				+ 13.0 * g(x + 26, z + 8, 11) + 2.4 * sstep(13, 8, sqrt(x * x + z * z)) - 3.2 * g(x - 24, z - 12, 7) \
				+ 4.0 * g(x - 22, z + 30, 9) + 3.0 * g(x + 4, z + 40, 10)
		"perch":
			return (fbm(x * 0.2, z * 0.2) - 0.5) * 0.6 + 0.8 * g(x, z, 3)
		"crown":
			return 0.7 * g(x, z, 2.5)
	return 0.0

static func edge_r(isl: Dictionary, ang: float) -> float:
	var s: float = isl.seed * 1.7
	var w: float = isl.wob
	return isl.R * (1.0 + w * sin(3 * ang + s) + w * 0.6 * sin(5 * ang + s * 2.3) + w * 0.4 * sin(9 * ang + s * 4.1))

static func local_h(isl: Dictionary, lx: float, lz: float) -> float:
	var r := sqrt(lx * lx + lz * lz)
	return height(isl.h, lx, lz) - 1.1 * sstep(0.86, 1.0, r / edge_r(isl, atan2(lz, lx)))

static func dist_to_paths(isl: Dictionary, lx: float, lz: float) -> float:
	var best := 1e9
	for p in isl.paths:
		for i in p.size() - 1:
			var ax: float = p[i][0]
			var az: float = p[i][1]
			var dx: float = p[i + 1][0] - ax
			var dz: float = p[i + 1][1] - az
			var t := clampf(((lx - ax) * dx + (lz - az) * dz) / (dx * dx + dz * dz), 0.0, 1.0)
			best = minf(best, Vector2(lx - ax - dx * t, lz - az - dz * t).length())
	return best

# A world point on an island's ground: P('main', lx, lz) in the browser game.
static func P(id: String, lx: float, lz: float, up := 0.0) -> Vector3:
	for isl in ISLANDS:
		if isl.id == id:
			var S: float = isl.S
			return isl.c + Vector3(lx * S, local_h(isl, lx, lz) + up, lz * S)
	return Vector3.ZERO

const GRASS := Color(0.42, 0.62, 0.3)
const GRASS_DARK := Color(0.3, 0.5, 0.26)
const PATH := Color(0.66, 0.56, 0.4)
const ROCK := Color(0.52, 0.5, 0.5)
const SAND := Color(0.82, 0.74, 0.55)
const UNDER := Color(0.36, 0.3, 0.28)

# Builds the island's mesh (top and underside, vertex coloured) and a static collider for the top.
static func build(isl: Dictionary, material: Material) -> StaticBody3D:
	var S: float = isl.S
	var R: float = isl.R
	var rings := int(clampf(R * 0.9, 6, 46))
	var segs := int(clampf(R * 3.2, 24, 160))
	var st := SurfaceTool.new()
	st.begin(Mesh.PRIMITIVE_TRIANGLES)
	# grid of (ring, seg) points over the top, ring 0 is the centre
	var pts := []
	var cols := []
	for ri in rings + 1:
		var row := []
		var crow := []
		var n := 1 if ri == 0 else segs
		for si in n:
			var ang := TAU * si / segs
			var er := edge_r(isl, ang)
			var r := er * ri / rings
			var lx := cos(ang) * r
			var lz := sin(ang) * r
			var y := local_h(isl, lx, lz)
			row.append(Vector3(lx * S, y, lz * S))
			crow.append(_colour(isl, lx, lz, y))
		pts.append(row)
		cols.append(crow)
	for ri in rings:
		for si in segs:
			var s2 := (si + 1) % segs
			var a: Vector3 = pts[ri][0 if ri == 0 else si]
			var ca: Color = cols[ri][0 if ri == 0 else si]
			var b: Vector3 = pts[ri][0 if ri == 0 else s2]
			var cb: Color = cols[ri][0 if ri == 0 else s2]
			var c: Vector3 = pts[ri + 1][si]
			var cc: Color = cols[ri + 1][si]
			var d: Vector3 = pts[ri + 1][s2]
			var cd: Color = cols[ri + 1][s2]
			_tri(st, a, d, c, ca, cd, cc)
			if ri > 0:
				_tri(st, a, b, d, ca, cb, cd)
	# underside: a lumpy cone down to `depth` below the rim
	var rim: Array = pts[rings]
	var layers := 5
	var prev := rim
	for li in range(1, layers + 1):
		var t := float(li) / layers
		var row := []
		for si in segs:
			var p: Vector3 = rim[si]
			var k := (1.0 - t) * (1.0 - t) * 0.92 + 0.04 + 0.05 * sin(si * 1.7 + li * 2.3)
			row.append(Vector3(p.x * k, p.y - isl.depth * t - 1.5 * sin(si * 0.9 + li), p.z * k))
		for si in segs:
			var s2 := (si + 1) % segs
			var shade := UNDER.darkened(t * 0.5)
			_tri(st, prev[si], prev[s2], row[si], shade, shade, shade)
			_tri(st, prev[s2], row[s2], row[si], shade, shade, shade)
		prev = row
	st.generate_normals()
	var mesh := st.commit()
	var body := StaticBody3D.new()
	body.name = isl.id
	body.position = isl.c
	var mi := MeshInstance3D.new()
	mi.mesh = mesh
	mi.material_override = material
	body.add_child(mi)
	var cs := CollisionShape3D.new()
	var shape := mesh.create_trimesh_shape()
	shape.backface_collision = true
	cs.shape = shape
	body.add_child(cs)
	return body

static func _tri(st: SurfaceTool, a: Vector3, b: Vector3, c: Vector3, ca: Color, cb: Color, cc: Color) -> void:
	# emitted in reverse so the faces point outward in Godot's winding
	st.set_color(cc); st.add_vertex(c)
	st.set_color(cb); st.add_vertex(b)
	st.set_color(ca); st.add_vertex(a)

static func _colour(isl: Dictionary, lx: float, lz: float, y: float) -> Color:
	var n := fbm(lx * 0.08 + isl.seed, lz * 0.08)
	var c := GRASS.lerp(GRASS_DARK, sstep(0.4, 0.7, n))
	var e := 0.6
	var sx := local_h(isl, lx + e, lz) - local_h(isl, lx - e, lz)
	var sz := local_h(isl, lx, lz + e) - local_h(isl, lx, lz - e)
	var slope: float = Vector2(sx, sz).length() / (2.0 * e * isl.S)
	c = c.lerp(ROCK, sstep(0.62, 0.9, slope))
	if not isl.paths.is_empty():
		c = c.lerp(PATH, (1.0 - sstep(1.1, 2.3, dist_to_paths(isl, lx, lz))) * 0.9)
	if isl.id == "main":
		var dp := Vector2(lx - POND.lx, lz - POND.lz).length()
		c = c.lerp(SAND, 1.0 - sstep(POND.r - 1.5, POND.r + 2.2, dp))
		c = c.lerp(ROCK, (1.0 - sstep(6.5, 8.0, sqrt(lx * lx + lz * lz))) * 0.85)
	return c
