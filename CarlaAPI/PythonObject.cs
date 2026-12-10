using Python.Runtime;

namespace CarlaAPI;

public abstract class PythonObject(PyObject pythonObject) : IDisposable
{
    public PyObject PythonObj { get; } = pythonObject ?? throw new ArgumentNullException(nameof(pythonObject));

    public static PyObject Create(string className, params object?[] args)
    {
        using (Py.GIL())
        {
            var constructor = Runtime.Carla.GetAttr(className);
            var pargs = PythonUtils.ToPythonArgs(args);
            return constructor.Invoke(pargs);
        }
    }

    public static T? CreateStatic<T>(string memberName) where T : PythonObject
    {
        using (Py.GIL())
        {
            using var cls = Runtime.Carla.GetAttr(nameof(T));
            using var memeber = cls.GetAttr(memberName);
            return PythonUtils.ToManaged<T>(memeber);
        }
    }

    public object? GetProperty(string name)
    {
        using (Py.GIL())
        {
            var value = PythonObj.GetAttr(name);
            return PythonUtils.ToManaged(value);
        }
    }

    public T? GetProperty<T>(string name)
    {
        using (Py.GIL())
        {
            var value = PythonObj.GetAttr(name);
            return PythonUtils.ToManaged<T>(value);
        }
    }

    public void SetProperty(string name, object? value)
    {
        using (Py.GIL())
        {
            PythonObj.SetAttr(name, PythonUtils.ToPython(value));
        }
    }

    public object? Invoke(string methodName, params object?[] args)
    {
        using (Py.GIL())
        {
            var pyArgs = PythonUtils.ToPythonArgs(args);
            var result = PythonObj.InvokeMethod(methodName, pyArgs);
            return PythonUtils.ToManaged(result);
        }
    }

    public T? Invoke<T>(string methodName, params object?[] args)
    {
        using (Py.GIL())
        {
            var pyArgs = PythonUtils.ToPythonArgs(args);
            var result = PythonObj.InvokeMethod(methodName, pyArgs);
            return PythonUtils.ToManaged<T>(result);
        }
    }

    public void Dispose()
    {
        if (PythonObj.Refcount == 0)
        {
            PythonObj.Dispose();
            GC.SuppressFinalize(this);
        }
    }

    public override string? ToString() => PythonObj.ToString();

    #region Internal

    protected int PythonLength()
    {
        using (Py.GIL())
        {
            return checked((int)PythonObj.Length());
        }
    }

    protected PyObject PythonGetItem(int index)
    {
        using (Py.GIL())
        {
            return PythonObj.GetItem(index);
        }
    }

    protected void PythonSetItem(int index, object value)
    {
        using (Py.GIL())
        {
            var v = PythonUtils.ToPython(value);
            PythonObj.SetItem(index, v);
        }
    }

    protected List<T> PythonToList<T>(Func<PyObject, T> converter)
    {
        var result = new List<T>();

        using (Py.GIL())
        {
            using var iterator = PythonObj.GetIterator();

            while (iterator.MoveNext())
            {
                result.Add(converter(iterator.Current));
            }
        }

        return result;
    }

    #endregion
}