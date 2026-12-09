using Python.Runtime;

namespace CarlaAPI;

public sealed class Vector2D : PythonObject
{
    public Vector2D(PyObject pythonObject) : base(pythonObject) { }
    public Vector2D(float x = 0f, float y = 0f) :
        base(PythonUtils.Create("Vector2D",
            new PyFloat(x),
            new PyFloat(y)))
    { }

    public float X => GetProperty<float>("x");
    public float Y => GetProperty<float>("y");

    public float Length => Invoke<float>("length");

    public float SquaredLength => Invoke<float>("squared_length");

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