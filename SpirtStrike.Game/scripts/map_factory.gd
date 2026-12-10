extends RefCounted

static func _mat(color: Color, metallic := 0.0, roughness := 0.8) -> StandardMaterial3D:
    var material := StandardMaterial3D.new()
    material.albedo_color = color
    material.metallic = metallic
    material.roughness = roughness
    return material

static func _box(parent: Node3D, size: Vector3, pos: Vector3, color: Color, collision := true) -> MeshInstance3D:
    var mesh_instance := MeshInstance3D.new()
    var mesh := BoxMesh.new()
    mesh.size = size
    mesh_instance.mesh = mesh
    mesh_instance.position = pos
    mesh_instance.material_override = _mat(color)
    parent.add_child(mesh_instance)
    if collision:
        var body := StaticBody3D.new()
        body.position = pos
        var shape := CollisionShape3D.new()
        var box_shape := BoxShape3D.new()
        box_shape.size = size
        shape.shape = box_shape
        body.add_child(shape)
        parent.add_child(body)
    return mesh_instance

static func build_railyard(root: Node3D) -> void:
    _box(root, Vector3(110, 0.5, 110), Vector3(0, -0.35, -20), Color("#343c46"))
    for x in [-42.0, -14.0, 14.0, 42.0]:
        _box(root, Vector3(0.28, 0.12, 100), Vector3(x, 0.02, -20), Color("#858b91"))
        _box(root, Vector3(1.0, 0.08, 100), Vector3(x + 1.1, 0.0, -20), Color("#4b5057"))
    for i in range(13):
        var z := -55.0 + i * 6.0
        _box(root, Vector3(105, 0.16, 0.35), Vector3(0, -0.02, z), Color("#6a5547"))
    _box(root, Vector3(14, 4.5, 30), Vector3(-24, 2.25, -25), Color("#38536b"))
    _box(root, Vector3(14, 4.5, 30), Vector3(24, 2.25, -39), Color("#7a4f43"))
    _box(root, Vector3(8, 3.2, 8), Vector3(-5, 1.6, -8), Color("#a07a4d"))
    _box(root, Vector3(8, 3.2, 8), Vector3(10, 1.6, -29), Color("#a07a4d"))
    _box(root, Vector3(9, 2.8, 7), Vector3(-10, 1.4, -43), Color("#65717a"))
    _box(root, Vector3(110, 12, 1), Vector3(0, 6, -76), Color("#252e3a"))
    for x in [-48.0, 48.0]:
        _box(root, Vector3(1, 12, 110), Vector3(x, 6, -20), Color("#252e3a"))
    _add_train(root, Vector3(0, 0, -23), Color("#a84f3e"))
    _add_lamp(root, Vector3(-38, 0, -12))
    _add_lamp(root, Vector3(38, 0, -48))

static func _add_train(root: Node3D, pos: Vector3, color: Color) -> void:
    _box(root, Vector3(12, 3.8, 18), pos + Vector3(0, 2.0, 0), color)
    _box(root, Vector3(12.4, 0.35, 18.4), pos + Vector3(0, 4.05, 0), Color("#252b32"))
    for z in [-6.0, 6.0]:
        for x in [-4.0, 4.0]:
            var wheel := MeshInstance3D.new()
            var cylinder := CylinderMesh.new()
            cylinder.top_radius = 0.72
            cylinder.bottom_radius = 0.72
            cylinder.height = 0.32
            wheel.mesh = cylinder
            wheel.position = pos + Vector3(x, 0.75, z)
            wheel.rotation_degrees.z = 90
            wheel.material_override = _mat(Color("#20242b"), 0.7)
            root.add_child(wheel)

static func _add_lamp(root: Node3D, pos: Vector3) -> void:
    _box(root, Vector3(0.25, 9, 0.25), pos + Vector3(0, 4.5, 0), Color("#454b55"))
    var light := OmniLight3D.new()
    light.position = pos + Vector3(0, 8.5, 0)
    light.light_color = Color("#e5d6a8")
    light.light_energy = 1.8
    light.omni_range = 18
    root.add_child(light)

static func build_warehouse(root: Node3D) -> void:
    _box(root, Vector3(72, 0.5, 72), Vector3(0, -0.35, -15), Color("#424a52"))
    _box(root, Vector3(72, 14, 1), Vector3(0, 7, -51), Color("#68717a"))
    _box(root, Vector3(1, 14, 72), Vector3(-36, 7, -15), Color("#68717a"))
    _box(root, Vector3(1, 14, 72), Vector3(36, 7, -15), Color("#68717a"))
    _box(root, Vector3(72, 1, 72), Vector3(0, 14, -15), Color("#333b46"))
    for x in [-22.0, 0.0, 22.0]:
        _box(root, Vector3(2, 13, 2), Vector3(x, 6.5, -20), Color("#89929b"))
    for x in [-22.0, 22.0]:
        for z in [-8.0, -28.0, -43.0]:
            _box(root, Vector3(8, 4, 6), Vector3(x, 2, z), Color("#98764c"))
    for z in [-10.0, -30.0, -45.0]:
        var lamp := OmniLight3D.new()
        lamp.position = Vector3(0, 12.5, z)
        lamp.light_color = Color("#d6e0ff")
        lamp.light_energy = 2.0
        lamp.omni_range = 24
        root.add_child(lamp)
    _box(root, Vector3(14, 5, 2), Vector3(0, 2.5, -49), Color("#4b5c70"))
