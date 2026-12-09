using Python.Runtime;

namespace CarlaAPI;

public class Vector3D : PythonObject
{
    public Vector3D(PyObject pythonObject) : base(pythonObject) { }
    public Vector3D(float x = 0f, float y = 0f, float z = 0f) :
        base(PythonUtils.Create("Vector3D",
            new PyFloat(x),
            new PyFloat(y),
            new PyFloat(z)))
    { }

    public double X => GetProperty<double>("x");
    public double Y => GetProperty<double>("y");
    public double Z => GetProperty<double>("z");

    // Methods
    public Vector3D Cross(Vector3D vector) =>
        Invoke<Vector3D>("cross", vector)!;

    public float Distance(Vector3D vector) =>
        Invoke<float>("distance", vector);

    public float Distance2D(Vector3D vector) =>
        Invoke<float>("distance_2d", vector);

    public float DistanceSquared(Vector3D vector) =>
        Invoke<float>("distance_squared", vector);

    public float DistanceSquared2D(Vector3D vector) =>
        Invoke<float>("distance_squared_2d", vector);

    public float Dot(Vector3D vector) =>
        Invoke<float>("dot", vector);

    public float Dot2D(Vector3D vector) =>
        Invoke<float>("dot_2d", vector);

    public float Length =>
        Invoke<float>("length");

    public Vector3D MakeUnitVector =>
        Invoke<Vector3D>("make_unit_vector")!;

    public float SquaredLength =>
        Invoke<float>("squared_length");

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
