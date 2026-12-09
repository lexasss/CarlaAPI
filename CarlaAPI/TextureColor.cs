using Python.Runtime;

namespace CarlaAPI;

public sealed class TextureColor : PythonObject
{
    public TextureColor(PyObject pythonObject) : base(pythonObject) { }
    public TextureColor(int width, int height) :
        base(PythonUtils.Create("TextureColor",
            new PyInt(width),
            new PyInt(height)))
    { }

    public int Width => GetProperty<int>("width");
    public int Height => GetProperty<int>("height");

    public Color Get(int x, int y) =>
        Invoke<Color>("get", x, y)!;

    public void Set(int x, int y, Color value) =>
        Invoke("set", x, y, value);

    public void SetDimensions(int width, int height) =>
        Invoke("set_dimensions", width, height);
}

public sealed class TextureFloatColor : PythonObject
{
    public TextureFloatColor(PyObject pythonObject) : base(pythonObject) { }
    public TextureFloatColor(int width, int height) :
        base(PythonUtils.Create("TextureFloatColor",
            new PyInt(width),
            new PyInt(height)))
    { }

    public int Width => GetProperty<int>("width");
    public int Height => GetProperty<int>("height");

    public FloatColor Get(int x, int y) =>
        Invoke<FloatColor>("get", x, y)!;

    public void Set(int x, int y, FloatColor value) =>
        Invoke("set", x, y, value);

    public void SetDimensions(int width, int height) =>
        Invoke("set_dimensions", width, height);
}