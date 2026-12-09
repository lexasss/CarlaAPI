using Python.Runtime;

namespace CarlaAPI;

public sealed class GeoLocation : PythonObject
{
    public GeoLocation(PyObject pythonObject) : base(pythonObject) { }
    public GeoLocation(float latitude = 0f, float longitude = 0f, float altitude = 0f) :
        base(PythonUtils.Create("GeoLocation",
            new PyFloat(latitude),
            new PyFloat(longitude),
            new PyFloat(altitude)))
    { }

    public float Latitude => GetProperty<float>("latitude");
    public float Longitude => GetProperty<float>("longitude");
    public float Altitude => GetProperty<float>("altitude");

    public bool Equals(GeoLocation other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(GeoLocation other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<GeoLocation: {Latitude}, {Longitude}, {Altitude}>";
}