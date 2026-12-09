using Python.Runtime;

namespace CarlaAPI;

public sealed class Timestamp : PythonObject
{
    public Timestamp(PyObject pythonObject) : base(pythonObject) { }
    public Timestamp(int frame, float elapsedSeconds, float deltaSeconds, float platformTimestamp) :
        base(PythonUtils.Create("Timestamp",
            new PyInt(frame),
            new PyFloat(elapsedSeconds),
            new PyFloat(deltaSeconds),
            new PyFloat(platformTimestamp)))
    { }

    public int Frame => GetProperty<int>("frame");
    public float ElapsedSeconds => GetProperty<float>("elapsed_seconds");
    public float DeltaSeconds => GetProperty<float>("delta_seconds");
    public float PlatformTimestamp => GetProperty<float>("platform_timestamp");

    public bool Equals(Timestamp other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(Timestamp other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Timestamp: {Frame} ({ElapsedSeconds:F3} seconds)>";
}