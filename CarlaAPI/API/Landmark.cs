using Python.Runtime;

namespace Carla.API;
 
public enum LandmarkOrientation
{
    Positive,
    Negative,
    Both,
}

public enum LandmarkType
{
    Danger = 101,
    LanesMerging = 121,
    CautionPedestrian = 133,
    CautionBicycle = 138,
    LevelCrossing = 150,
    StopSign = 206,
    YieldSign = 205,
    MandatoryTurnDirection = 209,
    MandatoryLeftRightDirection = 211,
    TwoChoiceTurnDirection = 214,
    Roundabout = 215,
    PassRightLeft = 222,
    AccessForbidden = 250,
    AccessForbiddenMotorvehicles = 251,
    AccessForbiddenTrucks = 253,
    AccessForbiddenBicycle = 254,
    AccessForbiddenWeight = 263,
    AccessForbiddenWidth = 264,
    AccessForbiddenHeight = 265,
    AccessForbiddenWrongDirection = 267,
    ForbiddenUTurn = 272,
    MaximumSpeed = 274,
    ForbiddenOvertakingMotorvehicles = 276,
    ForbiddenOvertakingTrucks = 277,
    AbsoluteNoStop = 283,
    RestrictedStop = 286,
    HasWayNextIntersection = 301,
    PriorityWay = 306,
    PriorityWayEnd = 307,
    CityBegin = 310,
    CityEnd = 311,
    Highway = 330,
    DeadEnd = 357,
    RecomendedSpeed = 380,
    RecomendedSpeedEnd = 381,
}

public sealed class Landmark : PythonObject
{
    public Landmark(PyObject pythonObject) : base(pythonObject) { }
    public Landmark() : base(Create("Landmark")) { }

    // Instance variables
    public int RoadId => GetProperty<int>("road_id");
    public double Distance => GetProperty<double>("distance");
    public double S => GetProperty<double>("s");
    public double T => GetProperty<double>("t");

    public string Id => GetProperty<string>("id") ?? string.Empty;
    public string Name => GetProperty<string>("name") ?? string.Empty;

    public bool IsDynamic => GetProperty<bool>("is_dynamic");
    public LandmarkOrientation Orientation => GetProperty<LandmarkOrientation>("orientation");

    public double ZOffset => GetProperty<double>("z_offset");

    public string Country => GetProperty<string>("country") ?? string.Empty;
    public string Type => GetProperty<string>("type") ?? string.Empty;
    public string SubType => GetProperty<string>("sub_type") ?? string.Empty;

    public double Value => GetProperty<double>("value");
    public string Unit => GetProperty<string>("unit") ?? string.Empty;

    public double Height => GetProperty<double>("height");
    public double Width => GetProperty<double>("width");
    public string Text => GetProperty<string>("text") ?? string.Empty;

    public double HOffset => GetProperty<double>("h_offset");
    public double Pitch => GetProperty<double>("pitch");
    public double Roll => GetProperty<double>("roll");

    public Waypoint? Waypoint => GetProperty<Waypoint?>("waypoint");
    public Transform? Transform => GetProperty<Transform>("transform");

    // Getter methods
    public IReadOnlyList<(int FromLane, int ToLane)> LaneValidities =>
        Invoke<IReadOnlyList<(int FromLane, int ToLane)>>("get_lane_validities") ?? [];
}