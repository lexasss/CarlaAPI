using Python.Runtime;

namespace Carla.API;

public sealed class DebugHelper : PythonObject
{
    public DebugHelper(PyObject pythonObject) : base(pythonObject) { }
    public DebugHelper() : base(Create("DebugHelper")) { }

    public void DrawArrow(
        Location begin,
        Location end,
        double thickness = 0.1f,
        double arrowSize = 0.1f,
        Color? color = null,
        double lifeTime = -1.0f) =>
        Invoke("draw_arrow", begin, end, thickness, arrowSize, color, lifeTime);

    public void DrawBox(
        BoundingBox box,
        Rotation rotation,
        double thickness = 0.1f,
        Color? color = null,
        double lifeTime = -1.0f) =>
        Invoke("draw_box", box, rotation, thickness, color, lifeTime);

    public void DrawLine(
        Location begin,
        Location end,
        double thickness = 0.1f,
        Color? color = null,
        double lifeTime = -1.0f) =>
        Invoke("draw_line", begin, end, thickness, color, lifeTime);

    public void DrawPoint(
        Location location,
        double size = 0.1f,
        Color? color = null,
        double lifeTime = -1.0f) =>
        Invoke("draw_point", location, size, color, lifeTime);

    public void DrawString(
        Location location,
        string text,
        bool drawShadow = false,
        Color? color = null,
        double lifeTime = -1.0f) =>
        Invoke("draw_string", location, text, drawShadow, color, lifeTime);
}