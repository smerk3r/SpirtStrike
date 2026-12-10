extends Area3D

signal collected

var spin_speed := 1.8

func _ready() -> void:
    var collision := CollisionShape3D.new()
    var sphere := SphereShape3D.new()
    sphere.radius = 0.9
    collision.shape = sphere
    add_child(collision)
    var mesh_instance := MeshInstance3D.new()
    var mesh := PrismMesh.new()
    mesh.size = Vector3(0.7, 1.1, 0.7)
    mesh_instance.mesh = mesh
    var material := StandardMaterial3D.new()
    material.albedo_color = Color("#8c78ff")
    material.emission_enabled = true
    material.emission = Color("#6045ff")
    material.emission_energy_multiplier = 1.6
    material.metallic = 0.35
    mesh_instance.material_override = material
    add_child(mesh_instance)
    body_entered.connect(_on_body_entered)

func _process(delta: float) -> void:
    rotate_y(spin_speed * delta)

func _on_body_entered(body: Node3D) -> void:
    if body is CharacterBody3D:
        collected.emit()
        queue_free()
