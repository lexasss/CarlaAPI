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
    public List<Waypoint> GenerateWaypoints(double distance) =>
        Invoke<List<Waypoint>>("generate_waypoints", distance) ?? [];

    public void SaveToDisk(string path) =>
        Invoke("save_to_disk", path);

    public string ToOpenDrive =>
        Invoke<string>("to_opendrive") ?? string.Empty;

    public GeoLocation? TransformToGeoLocation(Location location) =>
        Invoke<GeoLocation>("transform_to_geolocation", location);

    // Getter methods
    public List<Landmark> AllLandmarks =>
        Invoke<List<Landmark>>("get_all_landmarks") ?? [];

    public List<Landmark> GetAllLandmarksFromId(string openDriveId) =>
        Invoke<List<Landmark>>("get_all_landmarks_from_id", openDriveId) ?? [];

    public List<Landmark> GetAllLandmarksOfType(string type) =>
        Invoke<List<Landmark>>("get_all_landmarks_of_type", type) ?? [];

    public List<Location> Crosswalks =>
        Invoke<List<Location>>("get_crosswalks") ?? [];

    public List<Landmark> GetLandmarkGroup(Landmark landmark) =>
        Invoke<List<Landmark>>("get_landmark_group", landmark) ?? [];

    public List<Transform> SpawnPoints =>
        Invoke<List<Transform>>("get_spawn_points") ?? [];

    public List<(Waypoint Start, Waypoint End)> Topology =>
        Invoke<List<(Waypoint Start, Waypoint End)>>("get_topology") ?? [];

    public Waypoint? GetWaypoint(
        Location location,
        bool projectToRoad = true,
        LaneType laneType = LaneType.Driving) =>
        Invoke<Waypoint?>("get_waypoint", location, projectToRoad, laneType);

    public Waypoint? GetWaypointXodr(int roadId, int laneId, double s) =>
        Invoke<Waypoint?>("get_waypoint_xodr", roadId, laneId, s);
}