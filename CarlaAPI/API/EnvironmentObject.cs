using Python.Runtime;

namespace Carla.API;

public enum CityObjectLabel : byte
{
    None = 0,
    Roads = 1,
    Sidewalks = 2,
    Buildings = 3,
    Walls = 4,
    Fences = 5,
    Poles = 6,
    TrafficLight = 7,
    TrafficSigns = 8,
    Vegetation = 9,
    Terrain = 10,
    Sky = 11,
    Pedestrians = 12,
    Rider = 13,
    Car = 14,
    Truck = 15,
    Bus = 16,
    Train = 17,
    Motorcycle = 18,
    Bicycle = 19,
    Static = 20,
    Dynamic = 21,
    Other = 22,
    Water = 23,
    RoadLines = 24,
    Ground = 25,
    Bridge = 26,
    RailTrack = 27,
	GuardRail = 28,
    Rock = 29,
    Any = 0xFF
}

public sealed class EnvironmentObject : PythonObject
{
    public EnvironmentObject(PyObject pythonObject) : base(pythonObject) { }
    public EnvironmentObject() : base(Create("EnvironmentObject")) { }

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