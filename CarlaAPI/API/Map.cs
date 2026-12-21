using Python.Runtime;

namespace Carla.API;

[Flags]
public enum MapLayer : ushort
{
    None = 0,
    Buildings = 0x1,
    Decals = 0x1 << 1,
    Foliage = 0x1 << 2,
    Ground = 0x1 << 3,
    ParkedVehicles = 0x1 << 4,
    Particles = 0x1 << 5,
    Props = 0x1 << 6,
    StreetLights = 0x1 << 7,
    Walls = 0x1 << 8,
    All = 0xFFFF
}

public sealed class Map : PythonObject
{
    public Map(PyObject pythonObject) : base(pythonObject) { }
    public Map() : base(Create("Map")) { }

    // Instance variables
    public string Name => GetProperty<string>("name") ?? string.Empty;

    // Methods
    public IReadOnlyList<Waypoint> GenerateWaypoints(double distance) =>
        Invoke<IReadOnlyList<Waypoint>>("generate_waypoints", distance) ?? [];

    public void SaveToDisk(string path) =>
        Invoke("save_to_disk", path);

    public string ToOpenDrive =>
        Invoke<string>("to_opendrive") ?? string.Empty;

    public GeoLocation? TransformToGeoLocation(Location location) =>
        Invoke<GeoLocation>("transform_to_geolocation", location);

#if CARLA_VERSION_16_OR_GREATER
    public Location GeoLocationToTransform(GeoLocation location) =>
        Invoke<Location>("geolocation_to_transform", location);
#endif

    // Getter methods
    public IReadOnlyList<Landmark> AllLandmarks =>
        Invoke<IReadOnlyList<Landmark>>("get_all_landmarks") ?? [];

    public IReadOnlyList<Landmark> GetAllLandmarksFromId(string openDriveId) =>
        Invoke<IReadOnlyList<Landmark>>("get_all_landmarks_from_id", openDriveId) ?? [];

    public IReadOnlyList<Landmark> GetAllLandmarksOfType(string type) =>
        Invoke<IReadOnlyList<Landmark>>("get_all_landmarks_of_type", type) ?? [];

    public IReadOnlyList<Location> Crosswalks =>
        Invoke<IReadOnlyList<Location>>("get_crosswalks") ?? [];

    public IReadOnlyList<Landmark> GetLandmarkGroup(Landmark landmark) =>
        Invoke<IReadOnlyList<Landmark>>("get_landmark_group", landmark) ?? [];

    public IReadOnlyList<Transform> SpawnPoints =>
        Invoke<IReadOnlyList<Transform>>("get_spawn_points") ?? [];

    public IReadOnlyList<(Waypoint Start, Waypoint End)> Topology =>
        Invoke<IReadOnlyList<(Waypoint Start, Waypoint End)>>("get_topology") ?? [];

    public Waypoint? GetWaypoint(
        Location location,
        bool projectToRoad = true,
        LaneType laneType = LaneType.Driving) =>
        Invoke<Waypoint?>("get_waypoint", location, projectToRoad, laneType);

    public Waypoint? GetWaypointXodr(int roadId, int laneId, double s) =>
        Invoke<Waypoint?>("get_waypoint_xodr", roadId, laneId, s);
}