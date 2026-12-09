using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

public static class PythonUtils
{
    public static PyObject NoneValue => PythonEngine.Eval("None");

    public static PyObject Create(string className, params PyObject[] args)
    {
        if (!Runtime.IsInitialized)
            throw new InvalidOperationException("The Python runtime or Carla module is not initialized.");

        using (Py.GIL())
        {
            var constructor = Runtime.Carla.GetAttr(className);
            return constructor.Invoke(args);
        }
    }

    public static T? CreateStatic<T>(string memberName) where T : PythonObject
    {
        using (Py.GIL())
        {
            using var cls = Runtime.Carla.GetAttr(nameof(T));
            using var memeber = cls.GetAttr(memberName);
            return Convert<T>(memeber);
        }
    }

    public static PyObject ToPython(object? value)
    {
        if (value is null)
        {
            return NoneValue;
        }

        if (value is PyObject pyObject)
        {
            return pyObject;
        }

        if (value is PythonObject wrapper)
        {
            return wrapper.PythonObj;
        }

        if (value is string str)
        {
            return new PyString(str);
        }

        if (value is bool flag)
        {
            return new PyInt(flag ? 1 : 0);
        }

        if (value is int integer)
        {
            return new PyInt(integer);
        }

        if (value is long longValue)
        {
            return new PyInt(longValue);
        }

        if (value is float single)
        {
            return new PyFloat(single);
        }

        if (value is double dbl)
        {
            return new PyFloat(dbl);
        }

        if (value is decimal dec)
        {
            return new PyFloat((double)dec);
        }

        if (value is Enum enumValue)
        {
            return new PyInt(System.Convert.ToInt64(enumValue));
        }

        if (value is IEnumerable enumerable && value is not string)
        {
            var pyList = new PyList();
            foreach (var item in enumerable)
            {
                pyList.Append(ToPython(item));
            }

            return pyList;
        }

        return PyObject.FromManagedObject(value);
    }

    public static PyObject[] ToPythonArgs(params object?[] args)
    {
        if (args.Length == 0)
        {
            return [];
        }

        var pythonArgs = new PyObject[args.Length];
        for (var i = 0; i < args.Length; i++)
        {
            pythonArgs[i] = ToPython(args[i]);
        }

        return pythonArgs;
    }

    public static PyObject ToPyBool(bool value)
    {
        using (Py.GIL())
        {
            return Runtime.Builtins
                .GetAttr("bool")
                .Invoke([new PyInt(value ? 1 : 0)]);
        }
    }

    public static object? ToManaged(PyObject? pythonObject)
    {
        if (pythonObject is null || pythonObject.IsNone())
        {
            return null;
        }

        try
        {
            return pythonObject.AsManagedObject(typeof(object));
        }
        catch
        {
            return pythonObject.ToString();
        }
    }

    public static T? Convert<T>(PyObject? pythonObject)
    {
        if (pythonObject is null || pythonObject.IsNone())
        {
            return default;
        }

        if (typeof(T) == typeof(PyObject))
        {
            return (T)(object)pythonObject;
        }

        if (typeof(T) == typeof(string))
        {
            return (T)(object)(pythonObject.ToString() ?? "");
        }

        var managed = ToManaged(pythonObject);
        if (managed is null)
        {
            return default;
        }

        if (typeof(T) == typeof(int) && managed is IConvertible convertibleInt)
        {
            return (T)(object)System.Convert.ToInt32(convertibleInt);
        }

        if (typeof(T) == typeof(long) && managed is IConvertible convertibleLong)
        {
            return (T)(object)System.Convert.ToInt64(convertibleLong);
        }

        if (typeof(T) == typeof(float) && managed is IConvertible convertibleFloat)
        {
            return (T)(object)System.Convert.ToSingle(convertibleFloat);
        }

        if (typeof(T) == typeof(double) && managed is IConvertible convertibleDouble)
        {
            return (T)(object)System.Convert.ToDouble(convertibleDouble);
        }

        if (typeof(T) == typeof(bool) && managed is IConvertible convertibleBool)
        {
            return (T)(object)System.Convert.ToBoolean(convertibleBool);
        }

        if (typeof(T) == typeof(Location) && managed is PyObject)
        {
            return (T)(object)new Location(pythonObject);
        }

        if (typeof(T) == typeof(Rotation) && managed is PyObject)
        {
            return (T)(object)new Rotation(pythonObject);
        }

        if (typeof(T) == typeof(Transform) && managed is PyObject)
        {
            return (T)(object)new Transform(pythonObject);
        }

        if (typeof(T) == typeof(Actor) && managed is PyObject)
        {
            return (T)(object)new Actor(pythonObject);
        }

        if (typeof(T) == typeof(ActorAttribute) && managed is PyObject)
        {
            return (T)(object)new ActorAttribute(pythonObject);
        }

        if (typeof(T) == typeof(ActorBlueprint) && managed is PyObject)
        {
            return (T)(object)new ActorBlueprint(pythonObject);
        }

        if (typeof(T) == typeof(ActorList) && managed is PyObject)
        {
            return (T)(object)new ActorList(pythonObject);
        }

        if (typeof(T) == typeof(ActorSnapshot) && managed is PyObject)
        {
            return (T)(object)new ActorSnapshot(pythonObject);
        }

        if (typeof(T) == typeof(BlueprintLibrary) && managed is PyObject)
        {
            return (T)(object)new BlueprintLibrary(pythonObject);
        }

        /*
        if (typeof(T) == typeof(BoundingBox) && managed is PyObject)
        {
            return (T)(object)new BoundingBox(pythonObject);
        }*/

        if (typeof(T) == typeof(World) && managed is PyObject)
        {
            return (T)(object)new World(pythonObject);
        }

        if (typeof(T) == typeof(Map) && managed is PyObject)
        {
            return (T)(object)new Map(pythonObject);
        }

        if (managed is T typed)
        {
            return typed;
        }

        return default;
    }
}
