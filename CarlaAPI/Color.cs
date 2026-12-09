using Python.Runtime;

namespace CarlaAPI;

public sealed class Color : PythonObject
{
    public Color(PyObject pythonObject) : base(pythonObject) { }
    public Color(int r = 0, int g = 0, int b = 0, int a = 255) : 
        base(PythonUtils.Create("Color",
            new PyInt(r),
            new PyInt(g),
            new PyInt(b),
            new PyInt(a))) { }

    public int R => GetProperty<int>("r");
    public int G => GetProperty<int>("g");
    public int B => GetProperty<int>("b");
    public int A => GetProperty<int>("a");

    public bool Equals(Color other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(Color other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Color: {R}, {G}, {B}, {A}>";
}

public sealed class FloatColor : PythonObject
{
    public FloatColor(PyObject pythonObject) : base(pythonObject) { }
    public FloatColor(float r = 0, float g = 0, float b = 0, float a = 1f) :
        base(PythonUtils.Create("FloatColor",
            new PyFloat(r),
            new PyFloat(g),
            new PyFloat(b),
            new PyFloat(a)))
    { }

    public float R => GetProperty<float>("r");
    public float G => GetProperty<float>("g");
    public float B => GetProperty<float>("b");
    public float A => GetProperty<float>("a");

    public bool Equals(FloatColor other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(FloatColor other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<FloatColor: {R:F3}, {G:F3}, {B:F3}, {A:F3}>";
}
