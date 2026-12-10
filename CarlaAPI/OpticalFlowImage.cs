using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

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

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public OpticalFlowPixel this[int index]
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var item = list[index] ?? throw new ArgumentOutOfRangeException(nameof(index));
            if (item is OpticalFlowPixel pixel)
            {
                return pixel;
            }

            return new OpticalFlowPixel();
        }

        set
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            list[index] = value;
        }
    }

    public IEnumerator<OpticalFlowPixel> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is OpticalFlowPixel pilex)
            {
                yield return pilex;
                continue;
            }

            yield return new OpticalFlowPixel();
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
