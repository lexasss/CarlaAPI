using Python.Runtime;

namespace CarlaAPI;

public sealed class PythonClass(PyObject pythonClass) : IDisposable
{
    public PyObject PythonClassObject { get; } = pythonClass;

    public T? GetStaticProperty<T>(string name)
    {
        using (Py.GIL())
        {
            using var value = PythonClassObject.GetAttr(name);
            return PythonUtils.Convert<T>(value);
        }
    }

    public void Dispose()
    {
        PythonClassObject.Dispose();
        GC.SuppressFinalize(this);
    }

    public static object? GetStaticProperty(PyObject pythonClass, string name)
    {
        using (Py.GIL())
        {
            using var value = pythonClass.GetAttr(name);
            return PythonUtils.ToManaged(value);
        }
    }

    public static T? GetStaticProperty<T>(PyObject pythonClass, string name)
    {
        using (Py.GIL())
        {
            using var value = pythonClass.GetAttr(name);
            return PythonUtils.Convert<T>(value);
        }
    }

    public static T? InvokeStatic<T>(string methodName, params object?[] args)
    {
        throw new NotImplementedException();
    }

    public static void InvokeStatic(string methodName, params object?[] args)
    {
        throw new NotImplementedException();
    }
}
