using Python.Runtime;

namespace CarlaAPI;

public sealed class Map : PythonObject
{
    public Map(PyObject pythonObject) : base(pythonObject) { }
    public Map() : base(PythonUtils.Create("Map")) { }

    // Instance variables
    public string Name => GetProperty<string>("name") ?? string.Empty;

    // Methods
    public List<Waypoint> GenerateWaypoints(float distance) =>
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

    public Waypoint? GetWaypointXodr(int roadId, int laneId, float s) =>
        Invoke<Waypoint?>("get_waypoint_xodr", roadId, laneId, s);
}