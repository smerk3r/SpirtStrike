extends CharacterBody3D

signal hit_target(target: Node)

const SPEED := 7.0
const JUMP_VELOCITY := 5.2
const MOUSE_SENSITIVITY := 0.0022
const MAGAZINE_SIZE := 24

var ammo := MAGAZINE_SIZE
var fire_cooldown := 0.0
var gravity: float = ProjectSettings.get_setting("physics/3d/default_gravity")
var camera: Camera3D
var weapon: MeshInstance3D

func _ready() -> void:
    _make_collision()
    _make_camera_and_weapon()

func _physics_process(delta: float) -> void:
    fire_cooldown = maxf(0.0, fire_cooldown - delta)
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
    if Input.is_action_just_pressed("fire"):
        _fire()
    if Input.is_action_just_pressed("reload"):
        ammo = MAGAZINE_SIZE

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

func _make_camera_and_weapon() -> void:
    camera = Camera3D.new()
    camera.position = Vector3(0, 1.58, 0)
    camera.current = true
    add_child(camera)
    weapon = MeshInstance3D.new()
    var mesh := BoxMesh.new()
    mesh.size = Vector3(0.18, 0.16, 0.62)
    weapon.mesh = mesh
    weapon.position = Vector3(0.28, -0.22, -0.48)
    var material := StandardMaterial3D.new()
    material.albedo_color = Color("#303847")
    material.metallic = 0.65
    material.roughness = 0.35
    weapon.material_override = material
    camera.add_child(weapon)

func _fire() -> void:
    if fire_cooldown > 0.0 or ammo <= 0:
        return
    fire_cooldown = 0.12
    ammo -= 1
    var origin := camera.global_position
    var end := origin + -camera.global_transform.basis.z * 100.0
    var query := PhysicsRayQueryParameters3D.create(origin, end)
    query.exclude = [self]
    var hit := get_world_3d().direct_space_state.intersect_ray(query)
    if not hit.is_empty():
        var collider: Object = hit.get("collider")
        if collider is Node:
            hit_target.emit(collider)
