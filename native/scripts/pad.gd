# One frame of player input. The game fills it from the real controller; tests fill it by hand,
# so every move can be checked without a person holding a pad.
class_name Pad
extends RefCounted

const ACTIONS := ["jump", "dodge", "spell1", "spell2", "combo", "swap1", "swap2", "interact", "sprint", "pause", "map"]

var move := Vector2.ZERO # x right, y down (forward is negative y), like a stick
var look := Vector2.ZERO
var held := {}
var pressed := {}

func is_held(a: String) -> bool: return held.get(a, false)
func is_pressed(a: String) -> bool: return pressed.get(a, false)
func consume(a: String) -> void: pressed[a] = false

static func from_input() -> Pad:
	var p := Pad.new()
	p.move = Input.get_vector("move_left", "move_right", "move_forward", "move_back")
	p.look = Input.get_vector("look_left", "look_right", "look_up", "look_down")
	for a in ACTIONS:
		p.held[a] = Input.is_action_pressed(a)
		p.pressed[a] = Input.is_action_just_pressed(a)
	return p

static func make(move := Vector2.ZERO, held_list := [], pressed_list := []) -> Pad:
	var p := Pad.new()
	p.move = move
	for a in held_list: p.held[a] = true
	for a in pressed_list: p.pressed[a] = true
	return p
