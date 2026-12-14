using Python.Runtime;

namespace Carla.API;

public sealed class Timestamp : PythonObject
{
    public Timestamp(PyObject pythonObject) : base(pythonObject) { }
    public Timestamp(int frame, double elapsedSeconds, double deltaSeconds, double platformTimestamp) :
        base(Create("Timestamp", frame, elapsedSeconds, deltaSeconds, platformTimestamp)) { }

    public int Frame => GetProperty<int>("frame");
    public double ElapsedSeconds => GetProperty<double>("elapsed_seconds");
    public double DeltaSeconds => GetProperty<double>("delta_seconds");
    public double PlatformTimestamp => GetProperty<double>("platform_timestamp");

    public bool Equals(Timestamp other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(Timestamp other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Timestamp: {Frame} ({ElapsedSeconds:F3} seconds)>";
}