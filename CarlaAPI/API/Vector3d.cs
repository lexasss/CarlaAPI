using Python.Runtime;

namespace Carla.API;

public class Vector3D : PythonObject
{
    public Vector3D(PyObject pythonObject) : base(pythonObject) { }
    public Vector3D(double x = 0f, double y = 0f, double z = 0f) :
        base(Create("Vector3D", x, y, z)) { }

    public double X => GetProperty<double>("x");
    public double Y => GetProperty<double>("y");
    public double Z => GetProperty<double>("z");

    // Methods
    public Vector3D Cross(Vector3D vector) =>
        Invoke<Vector3D>("cross", vector)!;

    public double Distance(Vector3D vector) =>
        Invoke<double>("distance", vector);

    public double Distance2D(Vector3D vector) =>
        Invoke<double>("distance_2d", vector);

    public double DistanceSquared(Vector3D vector) =>
        Invoke<double>("distance_squared", vector);

    public double DistanceSquared2D(Vector3D vector) =>
        Invoke<double>("distance_squared_2d", vector);

    public double Dot(Vector3D vector) =>
        Invoke<double>("dot", vector);

    public double Dot2D(Vector3D vector) =>
        Invoke<double>("dot_2d", vector);

    public double Length =>
        Invoke<double>("length");

    public Vector3D MakeUnitVector =>
        Invoke<Vector3D>("make_unit_vector")!;

    public double SquaredLength =>
        Invoke<double>("squared_length");

    // Dunder methods
    public Vector3D Abs =>
        Invoke<Vector3D>("__abs__")!;

    public Vector3D Add(Vector3D other) =>
        Invoke<Vector3D>("__add__", other)!;

    public bool Equals(Vector3D other) =>
        Invoke<bool>("__eq__", other);

    public Vector3D Multiply(Vector3D other) =>
        Invoke<Vector3D>("__mul__", other)!;

    public bool NotEquals(Vector3D other) =>
        Invoke<bool>("__ne__", other);

    public Vector3D Subtract(Vector3D other) =>
        Invoke<Vector3D>("__sub__", other)!;

    public Vector3D Divide(Vector3D other) =>
        Invoke<Vector3D>("__truediv__", other)!;

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Vector3D: {X}, {Y}, {Z}>";
}
