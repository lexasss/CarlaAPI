using Python.Runtime;

namespace CarlaAPI;

public enum LaneType
{
    None,
    Driving,
    Stop,
    Shoulder,
    Biking,
    Sidewalk,
    Border,
    Restricted,
    Parking,
    Bidirectional,
    Median,
    Special1,
    Special2,
    Special3,
    RoadWorks,
    Tram,
    Rail,
    Entry,
    Exit,
    OffRamp,
    OnRamp,
    Any,
}

public enum LaneChange
{
    None,
    Right,
    Left,
    Both
}

public enum LaneMarkingColor
{
    Standard,
    Blue,
    Green,
    Red,
    White,
    Yellow,
    Other,
}

public enum LaneMarkingType
{
    None,
    Other,
    Broken,
    Solid,
    SolidSolid,
    SolidBroken,
    BrokenSolid,
    BrokenBroken,
    BottsDots,
    Grass,
    Curb,
}

public sealed class LaneMarking : PythonObject
{
    public LaneMarking(PyObject pythonObject) : base(pythonObject) { }
    public LaneMarking() : base(PythonUtils.Create("LaneMarking")) { }

    // Instance variables
    public LaneMarkingColor Color => GetProperty<LaneMarkingColor>("color");
    public LaneChange LaneChange => GetProperty<LaneChange>("lane_change ");
    public LaneMarkingType Type => GetProperty<LaneMarkingType>("type ");
    public float Width => GetProperty<float>("width");
}
