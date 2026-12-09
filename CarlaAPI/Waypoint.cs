using Python.Runtime;

namespace CarlaAPI;

public sealed class Waypoint : PythonObject
{
    public Waypoint(PyObject pythonObject) : base(pythonObject) { }
    public Waypoint() : base(PythonUtils.Create("Waypoint")) { }

    // Instance variables
    public int Id => GetProperty<int>("id");
    public Transform Transform => GetProperty<Transform>("transform")!;
    public int RoadId => GetProperty<int>("road_id");
    public int SectionId => GetProperty<int>("section_id");
    public int LaneId => GetProperty<int>("lane_id");
    public float S => GetProperty<float>("s");
    public bool IsJunction => GetProperty<bool>("is_junction");
    public float LaneWidth => GetProperty<float>("lane_width");
    public LaneChange LaneChange => GetProperty<LaneChange>("lane_change");
    public LaneType LaneType => GetProperty<LaneType>("lane_type");
    public LaneMarking? RightLaneMarking => GetProperty<LaneMarking>("right_lane_marking");
    public LaneMarking? LeftLaneMarking => GetProperty<LaneMarking>("left_lane_marking");

    // Methods
    public List<Waypoint> Next(float distance) =>
        Invoke<List<Waypoint>>("next", distance) ?? [];

    public List<Waypoint> NextUntilLaneEnd(float distance) =>
        Invoke<List<Waypoint>>("next_until_lane_end", distance) ?? [];

    public List<Waypoint> Previous(float distance) =>
        Invoke<List<Waypoint>>("previous", distance) ?? [];

    public List<Waypoint> PreviousUntilLaneStart(float distance) =>
        Invoke<List<Waypoint>>("previous_until_lane_start", distance) ?? [];

    // Getter methods (no arguments)
    public Junction? Junction => Invoke<Junction>("get_junction");

    public Waypoint? LeftLane => Invoke<Waypoint>("get_left_lane");

    public Waypoint? RightLane => Invoke<Waypoint>("get_right_lane");

    // Getter methods (with arguments)
    public List<Landmark> GetLandmarks(
        float distance,
        bool stopAtJunction = false) =>
        Invoke<List<Landmark>>("get_landmarks", distance, stopAtJunction) ?? [];

    public List<Landmark> GetLandmarksOfType(
        float distance,
        string type,
        bool stopAtJunction = false) =>
        Invoke<List<Landmark>>("get_landmarks_of_type", distance, type, stopAtJunction) ?? [];

    // Dunder methods
    public string ToStringValue => 
        Invoke<string>("__str__") ?? $"<Waypoint: {Id}>";
}