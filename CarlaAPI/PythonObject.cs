using Python.Runtime;

namespace CarlaAPI;

public abstract class PythonObject(PyObject pythonObject) : IDisposable
{
    public PyObject PythonObj { get; } = pythonObject ?? throw new ArgumentNullException(nameof(pythonObject));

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
            return PythonUtils.Convert<T>(value);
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
            return PythonUtils.Convert<T>(result);
        }
    }

    public void Dispose()
    {
        PythonObj.Dispose();
        GC.SuppressFinalize(this);
    }

    public override string? ToString() => PythonObj.ToString();
}