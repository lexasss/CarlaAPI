using Python.Runtime;

namespace Carla;

public sealed class PythonClass(PyObject pythonClass) : IDisposable
{
    public PyObject PythonClassObject { get; } = pythonClass;

    public T? GetStaticProperty<T>(string name) => GetStaticProperty<T>(PythonClassObject, name);
    public void SetStaticProperty<T>(string name, T value) => SetStaticProperty<T>(PythonClassObject, name, value);
    public T? InvokeStatic<T>(string methodName, params object?[] args) => InvokeStatic<T>(PythonClassObject, methodName, args);
    public void InvokeStatic(string methodName, params object?[] args) => InvokeStatic(PythonClassObject, methodName, args);

    public void Dispose()
    {
        PythonClassObject.Dispose();
        GC.SuppressFinalize(this);
    }

    public static T? GetStaticProperty<T>(PyObject pythonClass, string name)
    {
        using (Py.GIL())
        {
            using var value = pythonClass.GetAttr(name);
            return PythonUtils.ToManaged<T>(value);
        }
    }

    public static void SetStaticProperty<T>(PyObject pythonClass, string name, T value)
    {
        using (Py.GIL())
        {
            pythonClass.SetAttr(name, PythonUtils.ToPython(value));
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
