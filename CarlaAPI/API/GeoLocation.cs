using Python.Runtime;

namespace Carla.API;

public sealed class GeoLocation : PythonObject
{
    public GeoLocation(PyObject pythonObject) : base(pythonObject) { }
    public GeoLocation(double latitude = 0f, double longitude = 0f, double altitude = 0f) :
        base(Create("GeoLocation", latitude, longitude, altitude)) { }

    public double Latitude => GetProperty<double>("latitude");
    public double Longitude => GetProperty<double>("longitude");
    public double Altitude => GetProperty<double>("altitude");

    public bool Equals(GeoLocation other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(GeoLocation other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<GeoLocation: {Latitude}, {Longitude}, {Altitude}>";
}