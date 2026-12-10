extends StaticBody3D

signal destroyed

var health := 3

func _ready() -> void:
    var body_shape := CollisionShape3D.new()
    var capsule := CapsuleShape3D.new()
    capsule.radius = 0.48
    capsule.height = 1.9
    body_shape.shape = capsule
    body_shape.position.y = 0.95
    add_child(body_shape)
    var body := MeshInstance3D.new()
    var mesh := CapsuleMesh.new()
    mesh.radius = 0.48
    mesh.height = 1.9
    body.mesh = mesh
    body.position.y = 0.95
    var mat := StandardMaterial3D.new()
    mat.albedo_color = Color("#e6a84b")
    mat.roughness = 0.8
    body.material_override = mat
    add_child(body)
    var head := MeshInstance3D.new()
    var sphere := SphereMesh.new()
    sphere.radius = 0.24
    sphere.height = 0.48
    head.mesh = sphere
    head.position = Vector3(0, 2.08, 0)
    head.material_override = mat
    add_child(head)

func take_hit() -> void:
    health -= 1
    if health <= 0:
        destroyed.emit()
        queue_free()
