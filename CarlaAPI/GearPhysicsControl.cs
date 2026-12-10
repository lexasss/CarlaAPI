using Python.Runtime;

namespace CarlaAPI;

public sealed class GearPhysicsControl : PythonObject
{
    public GearPhysicsControl(PyObject pythonObject) : base(pythonObject) { }
    public GearPhysicsControl(float ratio = 1f, float downRatio = 0.5f, float upRatio = 0.65f) :
            base(Create("GearPhysicsControl", ratio, downRatio, upRatio)) { }

    public float Ratio => GetProperty<float>("ratio");
    public float DownRatio => GetProperty<float>("downRatio");
    public float UpRatio => GetProperty<float>("upRatio");

    public bool Equals(GearPhysicsControl other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(GearPhysicsControl other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<GearPhysicsControl: {Ratio}, {DownRatio}, {UpRatio}>";
}