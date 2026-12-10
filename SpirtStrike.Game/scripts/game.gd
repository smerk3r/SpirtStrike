extends Node3D

const PLAYER_SCENE := preload("res://scenes/player.tscn")
const MAP_FACTORY := preload("res://scripts/map_factory.gd")
const CRYSTAL_SCENE := preload("res://scenes/crystal.tscn")

var player: CharacterBody3D
var hud: CanvasLayer
var status_label: Label
var map_index := 0
var score := 0
var round_time := 0.0

func _ready() -> void:
    _build_world()
    _spawn_player()
    _build_hud()
    _spawn_crystals()
    Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _process(delta: float) -> void:
    round_time += delta
    if is_instance_valid(status_label):
        status_label.text = "SPIRTSTRIKE  |  ARENA RUN\nCRYSTALS  %03d     TIME  %02d:%02d     MAP  %s" % [score, int(round_time / 60.0), int(round_time) % 60, "RAILYARD" if map_index == 0 else "WAREHOUSE"]

func _unhandled_input(event: InputEvent) -> void:
    if event.is_action_pressed("pause_game"):
        Input.mouse_mode = Input.MOUSE_MODE_VISIBLE if Input.mouse_mode == Input.MOUSE_MODE_CAPTURED else Input.MOUSE_MODE_CAPTURED
    if event is InputEventKey and event.pressed and event.keycode == KEY_F1:
        map_index = 1 - map_index
        _build_world()
        _spawn_player()
        _spawn_crystals()

func _build_world() -> void:
    for child in get_children():
        if child.is_in_group("generated_world"):
            child.queue_free()
    var world_root := Node3D.new()
    world_root.name = "GeneratedWorld"
    world_root.add_to_group("generated_world")
    add_child(world_root)
    if map_index == 0:
        MAP_FACTORY.build_railyard(world_root)
    else:
        MAP_FACTORY.build_warehouse(world_root)
    var env := WorldEnvironment.new()
    var environment := Environment.new()
    environment.background_mode = Environment.BG_SKY
    environment.sky = Sky.new()
    var sky_material := ProceduralSkyMaterial.new()
    sky_material.sky_top_color = Color("#263b5b")
    sky_material.sky_horizon_color = Color("#a6a7a5")
    sky_material.ground_bottom_color = Color("#171d27")
    sky_material.ground_horizon_color = Color("#59606b")
    environment.sky.sky_material = sky_material
    environment.ambient_light_source = Environment.AMBIENT_SOURCE_COLOR
    environment.ambient_light_color = Color("#9aaac8")
    environment.ambient_light_energy = 0.55
    env.environment = environment
    world_root.add_child(env)
    var sun := DirectionalLight3D.new()
    sun.rotation_degrees = Vector3(-48, -28, 0)
    sun.light_energy = 1.25
    sun.shadow_enabled = true
    world_root.add_child(sun)

func _spawn_player() -> void:
    if is_instance_valid(player):
        player.queue_free()
    player = PLAYER_SCENE.instantiate()
    add_child(player)
    player.global_position = Vector3(0, 1.2, 8)

func _spawn_crystals() -> void:
    for old_crystal in get_tree().get_nodes_in_group("arena_crystals"):
        old_crystal.queue_free()
    var points := [
        Vector3(-24, 1.2, -25), Vector3(24, 1.2, -39),
        Vector3(-5, 1.2, -8), Vector3(10, 1.2, -29),
        Vector3(-10, 1.2, -43), Vector3(0, 1.2, -55),
        Vector3(-30, 1.2, -8), Vector3(30, 1.2, -50)
    ] if map_index == 0 else [
        Vector3(-22, 1.2, -8), Vector3(22, 1.2, -28),
        Vector3(-22, 1.2, -43), Vector3(22, 1.2, -8),
        Vector3(0, 1.2, -30), Vector3(0, 1.2, -45),
        Vector3(-10, 1.2, -16), Vector3(10, 1.2, -16)
    ]
    for point in points:
        var crystal := CRYSTAL_SCENE.instantiate()
        crystal.add_to_group("arena_crystals")
        add_child(crystal)
        crystal.global_position = point
        crystal.collected.connect(_on_crystal_collected)

func _on_crystal_collected() -> void:
    score += 1

func _build_hud() -> void:
    hud = CanvasLayer.new()
    add_child(hud)
    status_label = Label.new()
    status_label.position = Vector2(24, 20)
    status_label.add_theme_font_size_override("font_size", 18)
    status_label.add_theme_color_override("font_color", Color("#f0f2ff"))
    hud.add_child(status_label)
    var help := Label.new()
    help.text = "WASD — move   SPACE — jump   F1 — change map   ESC — release/capture mouse"
    help.set_anchors_preset(Control.PRESET_BOTTOM_LEFT)
    help.position = Vector2(24, -42)
    help.add_theme_color_override("font_color", Color("#d0d5e5"))
    hud.add_child(help)
    var crosshair := Label.new()
    crosshair.text = "•"
    crosshair.add_theme_font_size_override("font_size", 22)
    crosshair.set_anchors_preset(Control.PRESET_CENTER)
    crosshair.position = Vector2(-5, -15)
    hud.add_child(crosshair)
