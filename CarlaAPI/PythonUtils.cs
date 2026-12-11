using Python.Runtime;
using System.Collections;
using System.Globalization;
using System.Numerics;

namespace CarlaAPI;

public static class PythonUtils
{
    public static PyObject NoneValue => PythonEngine.Eval("None");

    public static PyObject ToPython(object? value)
    {
        using (Py.GIL())
        {
            return ToPythonCore(value);
        }
    }

    public static object? ToManaged(PyObject value)
    {
        using (Py.GIL())
        {
            return ToManagedCore(value);
        }
    }

    public static T? ToManaged<T>(PyObject value)
    {
        using (Py.GIL())
        {
            return (T?)ToManagedCore(value);
        }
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

    #region Internal

    private static PyObject ToPythonCore(object? value)
    {
        if (value is null)
            return NoneValue;

        if (value is PyObject pyObject)
            return pyObject;

        if (value is PythonObject wrapper)
            return wrapper.PythonObj;

        if (value is string str)
            return new PyString(str);

        if (value is bool flag)
            return Runtime.GetModule("builtins")
                .GetAttr("bool")
                .Invoke(new PyInt(flag ? 1 : 0));

        if (value is int integer)
            return new PyInt(integer);

        if (value is long longValue)
            return new PyInt(longValue);

        if (value is double single)
            return new PyFloat(single);

        if (value is double dbl)
            return new PyFloat(dbl);

        if (value is decimal dec)
            return new PyFloat((double)dec);

        if (value is Enum enumValue)
            return new PyInt(Convert.ToInt64(enumValue));

        if (value is System.Runtime.CompilerServices.ITuple tupleValue)
        {
            var tuple = new PyObject[tupleValue.Length];
            for (int i = 0; i < tuple.Length; i++)
                tuple[i] = ToPythonCore(tupleValue[i]);
            return new PyTuple(tuple);
        }

        if (value is IDictionary dictionary)
        {
            var pyDict = new PyDict();

            foreach (DictionaryEntry entry in dictionary)
            {
                var pyKey = ToPythonCore(entry.Key);
                var pyValue = ToPythonCore(entry.Value);

                try
                {
                    pyDict.SetItem(pyKey, pyValue);
                }
                finally
                {
                    DisposeIfOwned(entry.Key, pyKey);
                    DisposeIfOwned(entry.Value, pyValue);
                }
            }

            return pyDict;
        }

        if (value is IEnumerable enumerable)
        {
            return ToPythonList(enumerable);
        }

        // Fallback: wrap managed object.
        return PyObject.FromManagedObject(value);
    }

    private static PyList ToPythonList(IEnumerable values)
    {
        var pyList = new PyList();

        foreach (var item in values)
        {
            var pyItem = ToPythonCore(item);

            try
            {
                pyList.Append(pyItem);
            }
            finally
            {
                DisposeIfOwned(item, pyItem);
            }
        }

        return pyList;
    }

    private static PyObject ToPythonTuple(IEnumerable values)
    {
        using var pyList = ToPythonList(values);
        return new PyTuple(pyList.ToArray());
    }

    private static object? ToManagedCore(PyObject? value)
    {
        if (value is null || value.IsNone())
            return null;

        using var pythonType = value.GetAttr("__class__");
        using var typeNameObject = pythonType.GetAttr("__name__");
        var typeName = typeNameObject.As<string>();

        if (typeName == "bool")
            return value.As<bool>();

        if (typeName == "int")
        {
            try
            {
                return value.As<int>();
            }
            catch (OverflowException)
            {
                try
                {
                    return value.As<long>();
                }
                catch (OverflowException)
                {
                    return BigInteger.Parse(
                        value.ToString() ?? string.Empty,
                        CultureInfo.InvariantCulture);
                }
            }
        }

        if (typeName == "float")
            return value.As<double>();

        if (typeName == "double")
            return value.As<double>();

        if (typeName == "str")
            return value.As<string>();

        if (typeName == "bytes")
            return value.As<byte[]>();

        if (typeName == "dict")
        {
            var result = new Dictionary<object, object?>();

            var keys = ToManaged<IEnumerable>(value.InvokeMethod("keys"))!;

            foreach (PyObject key in keys)
            {
                var managedKey = ToManagedCore(key);
                var managedValue = ToManagedCore(value.GetItem(key));

                if (managedKey is not null)
                    result[managedKey] = managedValue;
            }

            return result;
        }

        if (typeName is "list" or "tuple")
        {
            var result = new List<object?>();
            var values = ToManaged<IEnumerable>(value)!;

            foreach (PyObject item in values)
                result.Add(ToManagedCore(item));

            return result;
        }

        if (typeName is "set" or "frozenset")
        {
            var result = new HashSet<object?>();
            var values = ToManaged<IEnumerable>(value)!;

            foreach (PyObject item in values)
                result.Add(ToManagedCore(item));

            return result;
        }

        if (WrapperFactories.TryGetValue(typeName, out var factory))
        {
            return factory(value);
        }

        // Unknown Python objects
        return value;
    }

    private static readonly Dictionary<string, Func<PyObject, PythonObject>> WrapperFactories = CreateWrapperFactories();

    private static Dictionary<string, Func<PyObject, PythonObject>> CreateWrapperFactories()
    {
        var wrapperNamespace = typeof(World).Namespace;
        var assembly = typeof(World).Assembly;

        return assembly.GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                typeof(PythonObject).IsAssignableFrom(type) &&
                type.Namespace == wrapperNamespace)
            .Select(type => new
            {
                Type = type,
                Constructor = type.GetConstructor([typeof(PyObject)])
            })
            .Where(x => x.Constructor is not null)
            .ToDictionary(
                x => x.Type.Name,
                x => new Func<PyObject, PythonObject>(
                    py => (PythonObject)x.Constructor!.Invoke([py])));
    }

    private static void DisposeIfOwned(object? original, PyObject converted)
    {
        // Do not dispose objects owned by the caller or shared Python None.
        if (original is null ||
            original is PyObject ||
            original is PythonObject)
        {
            return;
        }

        converted.Dispose();
    }

    #endregion
}
