using Python.Runtime;

namespace CarlaAPI;

public enum CityObjectLabel
{
    None,
    Buildings,
    Fences,
    Other,
    Pedestrians,
    Poles,
    RoadLines,
    Roads,
    Sidewalks,
    TrafficSigns,
    Vegetation,
    Vehicles,
    Walls,
    Sky,
    Ground,
    Bridge,
    RailTrack,
    GuardRail,
    TrafficLight,
    Static,
    Dynamic,
    Water,
    Terrain,
    Any
}

public sealed class EnvironmentObject : PythonObject
{
    public EnvironmentObject(PyObject pythonObject) : base(pythonObject) { }
    public EnvironmentObject() : base(PythonUtils.Create("EnvironmentObject")) { }

    // Instance variables
    public Transform Transform => GetProperty<Transform>("transform")!;
    public BoundingBox BoundingBox => GetProperty<BoundingBox>("bounding_box")!;
    public int Id => GetProperty<int>("id");
    public string Name => GetProperty<string>("name") ?? string.Empty;
    public CityObjectLabel Type => GetProperty<CityObjectLabel>("type");

    // Dunder methods
    public string ToStringValue =>
        Invoke<string>("__str__") ?? $"<EnvironmentObject: {Name} ({Id})>";
}