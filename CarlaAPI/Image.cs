using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

public enum ColorConverter
{
    CityScapesPalette,
    Depth,
    LogarithmicDepth,
    Raw
}

public sealed class Image : SensorData, IReadOnlyList<Color>
{
    public Image(PyObject pythonObject) : base(pythonObject) { }
    public Image() : base(Create("Image")) { }
    
    // Instance variables
    public double Fov => GetProperty<double>("fov");
    public int Height => GetProperty<int>("height");
    public int Width => GetProperty<int>("width");
    public byte[] RawData => GetProperty<byte[]>("raw_data") ?? [];

    // Methods
    public void Convert(ColorConverter colorConverter) =>
        Invoke("convert", colorConverter);

    public void SaveToDisk(string path, ColorConverter colorConverter = ColorConverter.Raw) =>
        Invoke("save_to_disk", path, colorConverter);

    // Dunder methods
    public string ToStringValue =>
        Invoke<string>("__str__") ?? $"<Image: {Width}x{Height}>";

    #region IReadOnlyList

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public Color this[int index]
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
            if (item is Color color)
            {
                return color;
            }

            return new Color();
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

    public IEnumerator<Color> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is Color color)
            {
                yield return color;
                continue;
            }

            yield return new Color();
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}

