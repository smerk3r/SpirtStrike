extends CharacterBody3D

const SPEED := 7.0
const JUMP_VELOCITY := 5.2
const MOUSE_SENSITIVITY := 0.0022

var gravity: float = ProjectSettings.get_setting("physics/3d/default_gravity")
var camera: Camera3D

func _ready() -> void:
    _make_collision()
    _make_camera()

func _physics_process(delta: float) -> void:
    if not is_on_floor():
        velocity.y -= gravity * delta
    if Input.is_action_just_pressed("jump") and is_on_floor():
        velocity.y = JUMP_VELOCITY
    var input_dir := Input.get_vector("move_left", "move_right", "move_forward", "move_back")
    var direction := (global_transform.basis * Vector3(input_dir.x, 0, input_dir.y)).normalized()
    if direction.length_squared() > 0.0:
        velocity.x = direction.x * SPEED
        velocity.z = direction.z * SPEED
    else:
        velocity.x = move_toward(velocity.x, 0, SPEED * 7 * delta)
        velocity.z = move_toward(velocity.z, 0, SPEED * 7 * delta)
    move_and_slide()

func _unhandled_input(event: InputEvent) -> void:
    if event is InputEventMouseMotion and Input.mouse_mode == Input.MOUSE_MODE_CAPTURED:
        rotate_y(-event.relative.x * MOUSE_SENSITIVITY)
        camera.rotate_x(-event.relative.y * MOUSE_SENSITIVITY)
        camera.rotation.x = clampf(camera.rotation.x, deg_to_rad(-85), deg_to_rad(85))

func _make_collision() -> void:
    var shape := CollisionShape3D.new()
    var capsule := CapsuleShape3D.new()
    capsule.radius = 0.38
    capsule.height = 1.8
    shape.shape = capsule
    shape.position.y = 0.9
    add_child(shape)

func _make_camera() -> void:
    camera = Camera3D.new()
    camera.position = Vector3(0, 1.58, 0)
    camera.current = true
    add_child(camera)
