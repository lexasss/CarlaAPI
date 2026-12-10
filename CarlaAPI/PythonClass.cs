using Python.Runtime;

namespace CarlaAPI;

public sealed class PythonClass(PyObject pythonClass) : IDisposable
{
    public PyObject PythonClassObject { get; } = pythonClass;

    public object? GetStaticProperty(string name) => GetStaticProperty(PythonClassObject, name);
    public T? GetStaticProperty<T>(string name) => GetStaticProperty<T>(PythonClassObject, name);
    public T? InvokeStatic<T>(string methodName, params object?[] args) => InvokeStatic<T>(PythonClassObject, methodName, args);
    public void InvokeStatic(string methodName, params object?[] args) => InvokeStatic(PythonClassObject, methodName, args);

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
            return PythonUtils.ToManaged<T>(value);
        }
    }

    public static T? InvokeStatic<T>(PyObject pythonClass, string methodName, params object?[] args)
    {
        using (Py.GIL())
        {
            using var result = pythonClass.InvokeMethod(methodName, PythonUtils.ToPython(args));
            return PythonUtils.ToManaged<T>(result);
        }
    }

    public static void InvokeStatic(PyObject pythonClass, string methodName, params object?[] args)
    {
        using (Py.GIL())
        {
            using var result = pythonClass.InvokeMethod(methodName, PythonUtils.ToPython(args));
        }
    }
}
