using Python.Runtime;

namespace Carla.API;

public sealed class GearPhysicsControl : PythonObject
{
    public GearPhysicsControl(PyObject pythonObject) : base(pythonObject) { }
    public GearPhysicsControl(double ratio = 1f, double downRatio = 0.5f, double upRatio = 0.65f) :
            base(Create("GearPhysicsControl", ratio, downRatio, upRatio)) { }

    public double Ratio => GetProperty<double>("ratio");
    public double DownRatio => GetProperty<double>("downRatio");
    public double UpRatio => GetProperty<double>("upRatio");

    public bool Equals(GearPhysicsControl other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(GearPhysicsControl other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<GearPhysicsControl: {Ratio}, {DownRatio}, {UpRatio}>";
}