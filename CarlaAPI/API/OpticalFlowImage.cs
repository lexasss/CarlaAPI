using Python.Runtime;
using System.Collections;

namespace Carla.API;

public sealed class OpticalFlowPixel : PythonObject
{
    public OpticalFlowPixel(PyObject pythonObject) : base(pythonObject) { }
    public OpticalFlowPixel(double x = 0, double y = 0) :
        base(Create("OpticalFlowPixel", x, y)) { }

    public double X => GetProperty<double>("x");
    public double Y => GetProperty<double>("y");
    public bool Equals(OpticalFlowPixel other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(OpticalFlowPixel other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<OpticalFlowPixel: {X}, {Y}>";
}

public sealed class OpticalFlowImage : SensorData, IReadOnlyList<OpticalFlowPixel>
{
    public OpticalFlowImage(PyObject pythonObject) : base(pythonObject) { }
    public OpticalFlowImage() : base(Create("OpticalFlowImage")) { }

    // Instance variables
    public double Fov => GetProperty<double>("fov");
    public int Height => GetProperty<int>("height");
    public int Width => GetProperty<int>("width");
    public byte[] RawData => GetProperty<byte[]>("raw_data") ?? [];

    // Methods
    public Image GetColorCodedFlow() =>
        Invoke<Image>("get_color_coded_flow")!;

    // Dunder methods
    public string ToStringValue =>
        Invoke<string>("__str__") ?? $"<OpticalFlowImage: {Width}x{Height}>";

    #region IReadOnlyList

    public int Count => PythonLength();

    public OpticalFlowPixel this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new OpticalFlowPixel(PythonGetItem(index));
        }
    }

    public IEnumerator<OpticalFlowPixel> GetEnumerator() =>
        PythonToList(py => new OpticalFlowPixel(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
