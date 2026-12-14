using Python.Runtime;
using System.Net.Mail;

namespace Carla.API;

public enum MaterialParameter
{
    Normal,
    AO_Roughness_Metallic_Emissive,
    Diffuse,
    Emissive
}

public enum AttachmentType
{
    Rigid,
    SpringArm,
}

public sealed class LabelledPoint : PythonObject
{
    public LabelledPoint(PyObject pythonObject) : base(pythonObject) { }

    public LabelledPoint() : base(Create("LabelledPoint")) { }

    // Instance variables
    public Vector3D Location => GetProperty<Vector3D>("location")!;
    public string Label => GetProperty<string>("label") ?? string.Empty;
}

public sealed class World : PythonObject
{
    public World(PyObject pythonObject) : base(pythonObject) { }

    public World() : base(Create("World")) { }

    // Instance variables

    public int Id => GetProperty<int>("id");

    public DebugHelper Debug => GetProperty<DebugHelper>("debug")!;


    // Methods

    public void ApplyColorTextureToObject(
        string objectName,
        MaterialParameter materialParameter,
        TextureColor texture)
        => Invoke("apply_color_texture_to_object",
            objectName, materialParameter, texture);

    public void ApplyColorTextureToObjects(
        IEnumerable<string> objectsNameList,
        MaterialParameter materialParameter,
        TextureColor texture)
        => Invoke("apply_color_texture_to_objects",
            objectsNameList, materialParameter, texture);

    public void ApplyFloatColorTextureToObject(
        string objectName,
        MaterialParameter materialParameter,
        TextureFloatColor texture)
        => Invoke("apply_float_color_texture_to_object",
            objectName, materialParameter, texture);

    public void ApplyFloatColorTextureToObjects(
        IEnumerable<string> objectsNameList,
        MaterialParameter materialParameter,
        TextureFloatColor texture)
        => Invoke("apply_float_color_texture_to_objects",
            objectsNameList, materialParameter, texture);

    public int ApplySettings(WorldSettings worldSettings)
        => Invoke<int>("apply_settings", worldSettings);

    public void ApplyTexturesToObject(
        string objectName,
        TextureColor diffuseTexture,
        TextureFloatColor emissiveTexture,
        TextureFloatColor normalTexture,
        TextureFloatColor aoRoughnessMetallicEmissiveTexture)
        => Invoke("apply_textures_to_object",
            objectName,
            diffuseTexture,
            emissiveTexture,
            normalTexture,
            aoRoughnessMetallicEmissiveTexture);

    public void ApplyTexturesToObjects(
        IEnumerable<string> objectsNameList,
        TextureColor diffuseTexture,
        TextureFloatColor emissiveTexture,
        TextureFloatColor normalTexture,
        TextureFloatColor aoRoughnessMetallicEmissiveTexture)
        => Invoke("apply_textures_to_objects",
            objectsNameList,
            diffuseTexture,
            emissiveTexture,
            normalTexture,
            aoRoughnessMetallicEmissiveTexture);

    public IReadOnlyList<LabelledPoint> CastRay(
        Location initialLocation,
        Location finalLocation)
        => (Invoke<IReadOnlyList<LabelledPoint>>(
            "cast_ray", initialLocation, finalLocation) ?? [])
        .Cast<LabelledPoint>()
        .ToList();

    public void EnableEnvironmentObjects(
        IEnumerable<int> envObjectsIds,
        bool enable)
        => Invoke("enable_environment_objects", envObjectsIds, enable);

    public void FreezeAllTrafficLights(bool frozen)
        => Invoke("freeze_all_traffic_lights", frozen);

    public LabelledPoint? GroundProjection(
        Location location,
        double searchDistance)
        => Invoke<LabelledPoint?>("ground_projection", location, searchDistance);

    public void LoadMapLayer(MapLayer mapLayers)
        => Invoke("load_map_layer", mapLayers);

    public int OnTick(Action<WorldSnapshot> callback)
        => Invoke<int>("on_tick", callback);

    public LabelledPoint? ProjectPoint(
        Location location,
        Vector3D direction,
        double searchDistance)
        => Invoke<LabelledPoint?>("project_point",
            location, direction, searchDistance);

    public void RemoveOnTick(int callbackId)
        => Invoke("remove_on_tick", callbackId);

    public void ResetAllTrafficLights()
        => Invoke("reset_all_traffic_lights");

    public Actor SpawnActor(
        ActorBlueprint blueprint,
        Transform transform,
        Actor? attachTo = null,
        AttachmentType attachment = default)
        => Invoke<Actor>("spawn_actor",
            blueprint, transform, attachTo, attachment)!;

    public int Tick(double seconds = 10.0f)
        => Invoke<int>("tick", seconds);

    public Actor? TrySpawnActor(
        ActorBlueprint blueprint,
        Transform transform,
        Actor? attachTo = null,
        AttachmentType attachment = default)
        => Invoke<Actor?>("try_spawn_actor", blueprint, transform, attachTo, attachment);

    public void UnloadMapLayer(MapLayer mapLayers)
        => Invoke("unload_map_layer", mapLayers);

    public WorldSnapshot WaitForTick(double seconds = 10.0f)
        => Invoke<WorldSnapshot>("wait_for_tick", seconds)!;


    // Getters

    public Actor? GetActor(int actorId)
        => Invoke<Actor?>("get_actor", actorId);

    /// <summary>
    /// CARLA returns empty list instead of all actors if null is passed.. 
    /// Pass a long list of IDs to overcome the issue.
    /// </summary>
    public ActorList GetActors(IEnumerable<int>? actorIds = null)
        => Invoke<ActorList>("get_actors", actorIds ?? []) ?? [];

    public BlueprintLibrary BlueprintLibrary
        => Invoke<BlueprintLibrary>("get_blueprint_library")!;

    public IReadOnlyList<EnvironmentObject> GetEnvironmentObjects(
        CityObjectLabel objectType = default)
        => (Invoke<List<object>>(
            "get_environment_objects", objectType) ?? [])
        .Cast<EnvironmentObject>()
        .ToList();

    public IReadOnlyList<BoundingBox> GetLevelBbs(
        CityObjectLabel actorType = default)
        => (Invoke<IReadOnlyList<BoundingBox>>(
            "get_level_bbs", actorType) ?? [])
        .Cast<BoundingBox>()
        .ToList();

    public LightManager LightManager
        => Invoke<LightManager>("get_lightmanager")!;

    public Map Map
        => Invoke<Map>("get_map")!;

    public IReadOnlyList<string> NamesOfAllObjects
        => (Invoke<IReadOnlyList<string>>("get_names_of_all_objects") ?? [])
        .Cast<string>()
        .ToList();

    public Location? RandomLocationFromNavigation
        => Invoke<Location?>("get_random_location_from_navigation");

    public WorldSettings Settings
        => Invoke<WorldSettings>("get_settings")!;

    public WorldSnapshot Snapshot
        => Invoke<WorldSnapshot>("get_snapshot")!;

    public Actor Spectator
        => Invoke<Actor>("get_spectator")!;

    public TrafficLight? GetTrafficLight(Landmark landmark)
        => Invoke<TrafficLight?>("get_traffic_light", landmark);

    public TrafficLight? GetTrafficLightFromOpenDriveId(string trafficLightId)
        => Invoke<TrafficLight?>(
            "get_traffic_light_from_opendrive_id", trafficLightId);

    public IReadOnlyList<TrafficLight> GetTrafficLightsFromWaypoint(
        Waypoint waypoint,
        double distance)
        => (Invoke<IReadOnlyList<TrafficLight>>(
            "get_traffic_lights_from_waypoint", waypoint, distance) ?? [])
        .Cast<TrafficLight>()
        .ToList();

    public IReadOnlyList<TrafficLight> GetTrafficLightsInJunction(int junctionId)
        => (Invoke<IReadOnlyList<TrafficLight>>(
            "get_traffic_lights_in_junction", junctionId) ?? [])
        .Cast<TrafficLight>()
        .ToList();

    public TrafficSign? GetTrafficSign(Landmark landmark)
        => Invoke<TrafficSign?>("get_traffic_sign", landmark);

    public IReadOnlyDictionary<int, VehicleLightState> VehiclesLightStates
        => Invoke<IReadOnlyDictionary<int, VehicleLightState>>("get_vehicles_light_states")!;

    // Getter / setter pairs

    public WeatherParameters Weather
    {
        get => Invoke<WeatherParameters>("get_weather")!;
        set => Invoke("set_weather", value);
    }

    public void SetPedestriansCrossFactor(double percentage = 0f)
        => Invoke("set_pedestrians_cross_factor", percentage);
    public void SetPedestriansCrossFactor(int seed)
        => Invoke("set_pedestrians_seed", seed);

    // Dunder methods

    public override string ToString()
        => Invoke<string>("__str__") ?? $"<World: {Id}>";
}
