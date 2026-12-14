using Python.Runtime;
using System.Collections;

namespace Carla.API;

internal class DvsEventArray : PythonObject, IReadOnlyList<DvsEvent>
{
    public DvsEventArray(PyObject pythonObject) : base(pythonObject) { }
    public DvsEventArray() : base(Create("DVSEventArray")) { }

    public double Fov => GetProperty<double>("fov");
    public int Height => GetProperty<int>("height");
    public int Width => GetProperty<int>("width");
    public byte[] RawData => GetProperty<byte[]>("raw_data") ?? [];

    public int[] ToArray() => Invoke<int[]>("to_array") ?? [];
    public int[] ToArrayPolarity => Invoke<int[]>("to_array_pol") ?? [];
    public int[] ToArrayT => Invoke<int[]>("to_array_t") ?? [];
    public int[] ToArrayX => Invoke<int[]>("to_array_x") ?? [];
    public int[] ToArrayY => Invoke<int[]>("to_array_y") ?? [];
    public Image? ToImage => Invoke<Image>("to_image");

    #region IReadOnlyList

    public int Count => PythonLength();

    public DvsEvent this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new DvsEvent(PythonGetItem(index));
        }
    }

    public IEnumerator<DvsEvent> GetEnumerator() =>
        PythonToList(py => new DvsEvent(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
