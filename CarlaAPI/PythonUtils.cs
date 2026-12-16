using Python.Runtime;
using System.Collections;
using System.Globalization;
using System.Numerics;

namespace Carla;

public static class PythonUtils
{
    public static PyObject ToPython(object? value)
    {
        using (Py.GIL())
        {
            return ToPythonCore(value);
        }
    }

    public static PyObject[] ToPythonArgs(params object?[] args)
    {
        if (args.Length == 0)
        {
            return [];
        }

        using (Py.GIL())
        {
            var pythonArgs = new PyObject[args.Length];
            for (var i = 0; i < args.Length; i++)
            {
                pythonArgs[i] = ToPythonCore(args[i]);
            }

            return pythonArgs;
        }
    }

    public static T? ToManaged<T>(PyObject value)
    {
        using (Py.GIL())
        {
            return (T?)ToType(ToManagedCore(value), typeof(T));
        }
    }

    #region Internal

    private sealed class Callback(Delegate callback)
    {
        public object? Invoke(params PyObject[] args)
        {
            var parameters = callback.Method.GetParameters();

            if (parameters.Length != args.Length)
                throw new ArgumentException("Invalid callback argument count.");

            var managedArgs = new object?[args.Length];

            for (int i = 0; i < args.Length; i++)
            {
                managedArgs[i] = ToType(
                    ToManagedCore(args[i]),
                    parameters[i].ParameterType);
            }

            return callback.DynamicInvoke(managedArgs);
        }
    }

    private static readonly Dictionary<string, Func<PyObject, PythonObject>> WrapperFactories = CreateWrapperFactories();

    #region To Python

    private static PyObject ToPythonCore(object? value)
    {
        if (value is null)
            return PyObject.None;

        if (value is PyObject pyObject)
            return pyObject;

        if (value is PythonObject wrapper)
            return wrapper.PythonObj;

        if (value is string str)
            return new PyString(str);

        if (value is bool flag)
            return Runtime.GetModule("builtins")!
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
            return ToPythonEnum(enumValue);

        if (value is Delegate cb)
            return ToPythonCallback(cb);

        if (value is System.Runtime.CompilerServices.ITuple tupleValue)
            return ToPythonTuple(tupleValue);

        if (value is IDictionary dictionary)
            return ToPythonDictionary(dictionary);

        if (value is IEnumerable enumerable)
            return ToPythonList(enumerable);

        // Fallback: wrap managed object.
        return PyObject.FromManagedObject(value);
    }

    private static PyObject ToPythonEnum(Enum enumValue)
    {
        var typeName = enumValue.GetType().ToString().Split('.').Last();
        var type = Runtime.GetCarlaType(typeName);
        if (type != null)
            return type.GetAttr(enumValue.ToString());
        else 
            return new PyInt(Convert.ToInt64(enumValue));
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

    private static PyTuple ToPythonTuple(System.Runtime.CompilerServices.ITuple tupleValue)
    {
        var tuple = new PyObject[tupleValue.Length];
        for (int i = 0; i < tuple.Length; i++)
            tuple[i] = ToPythonCore(tupleValue[i]);
        return new PyTuple(tuple);
    }

    private static PyObject ToPythonTuple(IEnumerable values)
    {
        using var pyList = ToPythonList(values);
        return new PyTuple(pyList.ToArray());
    }

    private static PyDict ToPythonDictionary(IDictionary dictionary)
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

    private static PyObject ToPythonCallback(Delegate callback)
    {
        var bridge = new Callback(callback);

        using var callbackObject = PyObject.FromManagedObject(bridge);
        using var globals = new PyDict();

        globals.SetItem("callback", callbackObject);

        using var builtins = Runtime.GetModule("builtins")!;
        using var eval = builtins.GetAttr("eval");

        return eval.Invoke(
            new PyString(
                "(lambda cb: lambda *args: cb.Invoke(*args))(callback)"),
            globals);
    }

    #endregion

    #region To managed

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
            return ToManagedNumber(value);

        if (typeName == "float")
            return value.As<double>();

        if (typeName == "double")
            return value.As<double>();

        if (typeName == "str")
            return value.As<string>();

        if (typeName == "bytes")
            return value.As<byte[]>();

        if (typeName == "dict")
            return ToManagedDictionary(value);

        if (typeName is "list" or "tuple")
            return ToManagedList(value);

        if (typeName is "set" or "frozenset")
            return ToManagedSet(value);

        if (WrapperFactories.TryGetValue(typeName, out var factory))
            return factory(value);

        // Unknown Python objects
        return value;
    }

    private static object ToManagedNumber(PyObject value)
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

    private static Dictionary<object, object?> ToManagedDictionary(PyObject value)
    {
        var result = new Dictionary<object, object?>();

        using var pyDict = new PyDict(value);
        using var keys = pyDict.Keys();

        foreach (PyObject key in keys)
        {
            var managedKey = ToManagedCore(key);

            using var pyValue = pyDict.GetItem(key);
            var managedValue = ToManagedCore(pyValue);

            if (managedKey is not null)
                result[managedKey] = managedValue;
        }

        return result;
    }

    private static List<object?> ToManagedList(PyObject value)
    {
        var result = new List<object?>();
        var iter = value.GetIterator();

        while (iter.MoveNext())
            result.Add(ToManagedCore(iter.Current));

        return result;
    }

    private static HashSet<object?> ToManagedSet(PyObject value)
    {
        var result = new HashSet<object?>();
        var iter = value.GetIterator();

        while (iter.MoveNext())
            result.Add(ToManagedCore(iter.Current));

        return result;
    }

    private static object? ToType(object? value, Type targetType)
    {
        if (value is null)
            return null;

        // Already the requested type.
        if (targetType.IsInstanceOfType(value))
            return value;

        // Nullable<T>
        var underlyingType = Nullable.GetUnderlyingType(targetType);
        if (underlyingType is not null)
            return ToType(value, underlyingType);

        // Dictionary<TKey, TValue>
        if (targetType.IsGenericType &&
            targetType.GetGenericTypeDefinition() is var genericType &&
            (genericType == typeof(Dictionary<,>) ||
             genericType == typeof(IReadOnlyDictionary<,>) ||
             genericType == typeof(IDictionary<,>)))
        {
            var args = targetType.GetGenericArguments();

            var keyType = args[0];
            var valueType = args[1];

            var dictionaryType = typeof(Dictionary<,>)
                .MakeGenericType(keyType, valueType);

            var dictionary = (IDictionary)Activator.CreateInstance(dictionaryType)!;

            foreach (DictionaryEntry entry in (IDictionary)value)
            {
                var key = ToType(entry.Key, keyType);
                var item = ToType(entry.Value, valueType);

                if (key is not null)
                    dictionary.Add(key, item);
            }

            return dictionary;
        }

        // List<T> / IReadOnlyList<T> / IEnumerable<T>
        if (targetType.IsGenericType &&
            targetType.GetGenericTypeDefinition() is var collectionType &&
            (collectionType == typeof(List<>) ||
             collectionType == typeof(IReadOnlyList<>) ||
             collectionType == typeof(IList<>) ||
             collectionType == typeof(IEnumerable<>)))
        {
            var elementType = targetType.GetGenericArguments()[0];

            var listType = typeof(List<>).MakeGenericType(elementType);
            var list = (IList)Activator.CreateInstance(listType)!;

            foreach (var item in (IEnumerable)value)
                list.Add(ToType(item, elementType));

            return list;
        }

        // Basic conversions.
        if (targetType.IsEnum)
            return Enum.ToObject(targetType, value);

        if (value is IConvertible)
            return Convert.ChangeType(value, targetType);

        throw new InvalidCastException(
            $"Cannot convert {value.GetType().FullName} to {targetType.FullName}.");
    }

    #endregion

    private static Dictionary<string, Func<PyObject, PythonObject>> CreateWrapperFactories()
    {
        var coreNamespace = typeof(API.World).Namespace;
        var commandNamespace = typeof(API.Commands.CommandBase).Namespace;
        var assembly = typeof(API.World).Assembly;

        var coreTypes = assembly.GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                typeof(PythonObject).IsAssignableFrom(type) &&
                type.Namespace == coreNamespace);

        var commandTypes = assembly.GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                typeof(PythonObject).IsAssignableFrom(type) &&
                type.Namespace == commandNamespace);

        IEnumerable<Type> types = [.. coreTypes, .. commandTypes];
        return types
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
