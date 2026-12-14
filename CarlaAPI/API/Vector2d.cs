using Python.Runtime;

namespace Carla.API;

public sealed class Vector2D : PythonObject
{
    public Vector2D(PyObject pythonObject) : base(pythonObject) { }
    public Vector2D(double x = 0f, double y = 0f) :
        base(Create("Vector2D", x, y)) { }

    public double X => GetProperty<double>("x");
    public double Y => GetProperty<double>("y");

    public double Length => Invoke<double>("length");

    public double SquaredLength => Invoke<double>("squared_length");

    public Vector3D MakeUnitVector =>
        Invoke<Vector3D>("make_unit_vector")!;

    public Vector2D Add(Vector2D other) =>
        Invoke<Vector2D>("__add__", other)!;

    public Vector2D Subtract(Vector2D other) =>
        Invoke<Vector2D>("__sub__", other)!;

    public Vector2D Multiply(Vector2D other) =>
        Invoke<Vector2D>("__mul__", other)!;

    public Vector2D Divide(Vector2D other) =>
        Invoke<Vector2D>("__truediv__", other)!;

    public bool Equals(Vector2D other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(Vector2D other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Vector2D: {X}, {Y}>";
}