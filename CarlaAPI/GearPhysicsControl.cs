using Python.Runtime;

namespace CarlaAPI;

public sealed class GearPhysicsControl : PythonObject
{
    public GearPhysicsControl(PyObject pythonObject) : base(pythonObject) { }
    public GearPhysicsControl(float ratio = 1f, float downRatio = 0.5f, float upRatio = 0.65f) :
        base(PythonUtils.Create("GearPhysicsControl",
            new PyFloat(ratio),
            new PyFloat(downRatio),
            new PyFloat(upRatio)))
    { }

    public float Ratio => GetProperty<float>("ratio");
    public float DownRatio => GetProperty<float>("downRatio");
    public float UpRatio => GetProperty<float>("upRatio");

    public bool Equals(GearPhysicsControl other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(GearPhysicsControl other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<GearPhysicsControl: {Ratio}, {DownRatio}, {UpRatio}>";
}