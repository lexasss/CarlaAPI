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
        PythonObj.Dispose();
        GC.SuppressFinalize(this);
    }

    public override string? ToString() => PythonObj.ToString();
}