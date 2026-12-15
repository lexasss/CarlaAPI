using Python.Runtime;

namespace Carla.API;

public sealed class Waypoint : PythonObject
{
    public Waypoint(PyObject pythonObject) : base(pythonObject) { }
    public Waypoint() : base(Create("Waypoint")) { }

    // Instance variables
    public int Id => GetProperty<int>("id");
    public Transform Transform => GetProperty<Transform>("transform")!;
    public int RoadId => GetProperty<int>("road_id");
    public int SectionId => GetProperty<int>("section_id");
    public int LaneId => GetProperty<int>("lane_id");
    public double S => GetProperty<double>("s");
    public bool IsJunction => GetProperty<bool>("is_junction");
    public double LaneWidth => GetProperty<double>("lane_width");
    public LaneChange LaneChange => GetProperty<LaneChange>("lane_change");
    public LaneType LaneType => GetProperty<LaneType>("lane_type");
    public LaneMarking? RightLaneMarking => GetProperty<LaneMarking>("right_lane_marking");
    public LaneMarking? LeftLaneMarking => GetProperty<LaneMarking>("left_lane_marking");

    // Methods
    public IReadOnlyList<Waypoint> Next(double distance) =>
        Invoke<IReadOnlyList<Waypoint>>("next", distance) ?? [];

    public IReadOnlyList<Waypoint> NextUntilLaneEnd(double distance) =>
        Invoke<IReadOnlyList<Waypoint>>("next_until_lane_end", distance) ?? [];

    public IReadOnlyList<Waypoint> Previous(double distance) =>
        Invoke<IReadOnlyList<Waypoint>>("previous", distance) ?? [];

    public IReadOnlyList<Waypoint> PreviousUntilLaneStart(double distance) =>
        Invoke<IReadOnlyList<Waypoint>>("previous_until_lane_start", distance) ?? [];

    // Getter methods (no arguments)
    public Junction? Junction => Invoke<Junction>("get_junction");

    public Waypoint? LeftLane => Invoke<Waypoint>("get_left_lane");

    public Waypoint? RightLane => Invoke<Waypoint>("get_right_lane");

    // Getter methods (with arguments)
    public IReadOnlyList<Landmark> GetLandmarks(
        double distance,
        bool stopAtJunction = false) =>
        Invoke<IReadOnlyList<Landmark>>("get_landmarks", distance, stopAtJunction) ?? [];

    public IReadOnlyList<Landmark> GetLandmarksOfType(
        double distance,
        string type,
        bool stopAtJunction = false) =>
        Invoke<IReadOnlyList<Landmark>>("get_landmarks_of_type", distance, type, stopAtJunction) ?? [];

    // Dunder methods
    public string ToStringValue => 
        Invoke<string>("__str__") ?? $"<Waypoint: {Id}>";
}