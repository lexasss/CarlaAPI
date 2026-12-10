using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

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

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public DvsEvent this[int index]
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
            if (item is DvsEvent evt)
            {
                return evt;
            }

            return new DvsEvent();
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

    public IEnumerator<DvsEvent> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is DvsEvent evt)
            {
                yield return evt;
                continue;
            }

            yield return new DvsEvent();
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
