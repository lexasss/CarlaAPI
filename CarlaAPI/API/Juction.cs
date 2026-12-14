using Python.Runtime;

namespace Carla.API;

public sealed class Junction : PythonObject
{
    public Junction(PyObject pythonObject) : base(pythonObject) { }
    public Junction() : base(Create("Junction")) { }

    // Instance variables
    public int Id => GetProperty<int>("id");
    public BoundingBox BoundingBox => GetProperty<BoundingBox>("bounding_box")!;

    // Getter methods
    public List<(Waypoint Start, Waypoint End)> GetWaypoints(LaneType laneType) =>
        Invoke<List<(Waypoint Start, Waypoint End)>>("get_waypoints", laneType) ?? [];
}