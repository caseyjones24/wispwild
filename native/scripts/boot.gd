# Autoload: the input map, built in code so it stays readable and diffable.
# Controller first (Xbox layout), keyboard and mouse second. See docs/real/DESIGN-BIBLE.md section 10.
extends Node

const DEADZONE := 0.18

func _enter_tree() -> void:
	_axis("move_left", JOY_AXIS_LEFT_X, -1.0, [KEY_A])
	_axis("move_right", JOY_AXIS_LEFT_X, 1.0, [KEY_D])
	_axis("move_forward", JOY_AXIS_LEFT_Y, -1.0, [KEY_W])
	_axis("move_back", JOY_AXIS_LEFT_Y, 1.0, [KEY_S])
	_axis("look_left", JOY_AXIS_RIGHT_X, -1.0, [KEY_LEFT])
	_axis("look_right", JOY_AXIS_RIGHT_X, 1.0, [KEY_RIGHT])
	_axis("look_up", JOY_AXIS_RIGHT_Y, -1.0, [KEY_UP])
	_axis("look_down", JOY_AXIS_RIGHT_Y, 1.0, [KEY_DOWN])
	_button("jump", [JOY_BUTTON_A], [KEY_SPACE])
	_button("dodge", [JOY_BUTTON_B], [KEY_SHIFT])
	_trigger("dodge", JOY_AXIS_TRIGGER_LEFT) # Edge may treat B as "back"; LT always dodges
	_button("spell1", [JOY_BUTTON_X], [KEY_J])
	_button("spell2", [JOY_BUTTON_Y], [KEY_K])
	_trigger("combo", JOY_AXIS_TRIGGER_RIGHT)
	_button("combo", [], [KEY_L])
	_button("swap1", [JOY_BUTTON_LEFT_SHOULDER], [KEY_Q])
	_button("swap2", [JOY_BUTTON_RIGHT_SHOULDER], [KEY_E])
	_button("interact", [JOY_BUTTON_X], [KEY_F])
	_button("sprint", [JOY_BUTTON_LEFT_STICK], [KEY_CTRL, KEY_C])
	_button("pause", [JOY_BUTTON_START], [KEY_ESCAPE])
	_button("map", [JOY_BUTTON_BACK, JOY_BUTTON_DPAD_UP], [KEY_M, KEY_TAB])

func _ensure(action: StringName) -> void:
	if not InputMap.has_action(action):
		InputMap.add_action(action, DEADZONE)

func _axis(action: StringName, axis: JoyAxis, dir: float, keys: Array) -> void:
	_ensure(action)
	var e := InputEventJoypadMotion.new()
	e.axis = axis
	e.axis_value = dir
	InputMap.action_add_event(action, e)
	for k in keys:
		var ke := InputEventKey.new()
		ke.physical_keycode = k
		InputMap.action_add_event(action, ke)

func _trigger(action: StringName, axis: JoyAxis) -> void:
	_ensure(action)
	var e := InputEventJoypadMotion.new()
	e.axis = axis
	e.axis_value = 1.0
	InputMap.action_add_event(action, e)

func _button(action: StringName, buttons: Array, keys: Array) -> void:
	_ensure(action)
	for b in buttons:
		var be := InputEventJoypadButton.new()
		be.button_index = b
		InputMap.action_add_event(action, be)
	for k in keys:
		var ke := InputEventKey.new()
		ke.physical_keycode = k
		InputMap.action_add_event(action, ke)
