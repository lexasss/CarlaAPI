using Python.Runtime;

namespace Carla.API;

public sealed class Color : PythonObject
{
    public Color(PyObject pythonObject) : base(pythonObject) { }
    public Color(int r = 0, int g = 0, int b = 0, int a = 255) : 
        base(Create("Color", r, g, b, a)) { }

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
    public FloatColor(double r = 0, double g = 0, double b = 0, double a = 1f) :
        base(Create("FloatColor", r, g, b, a)) { }

    public double R => GetProperty<double>("r");
    public double G => GetProperty<double>("g");
    public double B => GetProperty<double>("b");
    public double A => GetProperty<double>("a");

    public bool Equals(FloatColor other) => Invoke<bool>("__eq__", other);
    public bool NotEquals(FloatColor other) => Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<FloatColor: {R:F3}, {G:F3}, {B:F3}, {A:F3}>";
}
