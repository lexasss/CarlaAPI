using Python.Runtime;
using System.Collections;

namespace Carla.API;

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

    public int Count => PythonLength();

    public Color this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new Color(PythonGetItem(index));
        }
    }

    public IEnumerator<Color> GetEnumerator() =>
        PythonToList(py => new Color(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}

