using System.Collections;
using System.Collections.ObjectModel;
using Python.Runtime;

namespace Carla;

public static class CarlaPythonBridge
{
    public static string CARLA_PYTHON_DLL { get; set; } = @"C:\Users\olequ\.pyenv\pyenv-win\versions\3.11.9\python311.dll";
    public static string CARLA_API_PATH { get; set; } = @"C:\CARLA_0.9.13\PythonAPI\carla\dist\carla-0.9.13-py3.7-win-amd64.egg";

    private static readonly Lock SyncRoot = new();
    private static bool _initialized;
    private static PyObject? _carlaModule;

    public static PyObject Module
    {
        get
        {
            EnsureInitialized();
            return _carlaModule ?? throw new InvalidOperationException("The Carla Python module is not initialized.");
        }
    }

    public static void EnsureInitialized()
    {
        lock (SyncRoot)
        {
            if (_initialized)
                return;

            var pythonDll = Environment.GetEnvironmentVariable("CARLA_PYTHON_DLL") ?? CARLA_PYTHON_DLL;
            var eggPath = Environment.GetEnvironmentVariable("CARLA_EGG") ?? CARLA_API_PATH;
            if (pythonDll is null || eggPath is null)
                throw new InvalidOperationException(
                    "Set CARLA_PYTHON_DLL and CARLA_EGG or call CarlaRuntime.Initialize(...).");

            if (!PythonEngine.IsInitialized)
            {
                Runtime.PythonDLL = pythonDll;
                PythonEngine.Initialize();
                PythonEngine.BeginAllowThreads();
            }

            using (Py.GIL())
            {
                dynamic sys = Py.Import("sys");
                sys.path.append(eggPath);

                _carlaModule = Py.Import("carla");
            }

            _initialized = true;
        }
    }

    public static PyObject Import(string moduleName)
    {
        EnsureInitialized();

        using (Py.GIL())
        {
            return Py.Import(moduleName);
        }
    }

    public static string? GetVersion()
    {
        EnsureInitialized();

        using (Py.GIL())
        {
            var version = _carlaModule!.GetAttr("__version__");
            return version.ToString();
        }
    }
}

public static class CarlaPythonUtils
{
    public static PyObject NoneValue => PythonEngine.Eval("None");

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

        if (value is CarlaPythonObject wrapper)
        {
            return wrapper.PythonObject;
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

        if (typeof(T) == typeof(CarlaLocation) && managed is PyObject)
        {
            return (T)(object)new CarlaLocation(pythonObject);
        }

        if (typeof(T) == typeof(CarlaRotation) && managed is PyObject)
        {
            return (T)(object)new CarlaRotation(pythonObject);
        }

        if (typeof(T) == typeof(CarlaTransform) && managed is PyObject)
        {
            return (T)(object)new CarlaTransform(pythonObject);
        }

        if (typeof(T) == typeof(CarlaActor) && managed is PyObject)
        {
            return (T)(object)new CarlaActor(pythonObject);
        }

        if (typeof(T) == typeof(CarlaWorld) && managed is PyObject)
        {
            return (T)(object)new CarlaWorld(pythonObject);
        }

        if (typeof(T) == typeof(CarlaMap) && managed is PyObject)
        {
            return (T)(object)new CarlaMap(pythonObject);
        }

        if (typeof(T) == typeof(CarlaActorList) && managed is PyObject)
        {
            return (T)(object)new CarlaActorList(pythonObject);
        }

        if (managed is T typed)
        {
            return typed;
        }

        return default;
    }
}

public abstract class CarlaPythonObject(PyObject pythonObject) : IDisposable
{
    public PyObject PythonObject { get; } = pythonObject ?? throw new ArgumentNullException(nameof(pythonObject));

    public object? GetProperty(string name)
    {
        using (Py.GIL())
        {
            var value = PythonObject.GetAttr(name);
            return CarlaPythonUtils.ToManaged(value);
        }
    }

    public T? GetProperty<T>(string name)
    {
        using (Py.GIL())
        {
            var value = PythonObject.GetAttr(name);
            return CarlaPythonUtils.Convert<T>(value);
        }
    }

    public void SetProperty(string name, object? value)
    {
        using (Py.GIL())
        {
            PythonObject.SetAttr(name, CarlaPythonUtils.ToPython(value));
        }
    }

    public object? Invoke(string methodName, params object?[] args)
    {
        using (Py.GIL())
        {
            var pyArgs = CarlaPythonUtils.ToPythonArgs(args);
            var result = PythonObject.InvokeMethod(methodName, pyArgs);
            return CarlaPythonUtils.ToManaged(result);
        }
    }

    public T? Invoke<T>(string methodName, params object?[] args)
    {
        using (Py.GIL())
        {
            var pyArgs = CarlaPythonUtils.ToPythonArgs(args);
            var result = PythonObject.InvokeMethod(methodName, pyArgs);
            return CarlaPythonUtils.Convert<T>(result);
        }
    }

    public void Dispose()
    {
        PythonObject.Dispose();
        GC.SuppressFinalize(this);
    }

    public override string? ToString() => PythonObject.ToString();
}

public sealed class CarlaLocation(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public double X => GetProperty<double>("x");
    public double Y => GetProperty<double>("y");
    public double Z => GetProperty<double>("z");

    public override string ToString() => $"({X}, {Y}, {Z})";
}

public sealed class CarlaRotation(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public float Pitch => GetProperty<float>("pitch");
    public float Yaw => GetProperty<float>("yaw");
    public float Roll => GetProperty<float>("roll");

    public override string ToString() => $"(pitch={Pitch}, yaw={Yaw}, roll={Roll})";
}

public sealed class CarlaTransform(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public CarlaLocation Location => GetProperty<CarlaLocation>("location")!;
    public CarlaRotation Rotation => GetProperty<CarlaRotation>("rotation")!;

    public override string ToString() => $"Location={Location}; Rotation={Rotation}";
}

public sealed class CarlaActor(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public int Id => GetProperty<int>("id");
    public string TypeId => GetProperty<string>("type_id")!;
    public bool IsAlive => GetProperty<bool>("is_alive");
    public string SemanticTags => GetProperty<string>("semantic_tags")!;

    public CarlaTransform GetTransform() => Invoke<CarlaTransform>("get_transform")!;

    public void SetTransform(CarlaTransform transform) => Invoke("set_transform", transform);

    public void Destroy() => Invoke("destroy");

    public override string ToString() => $"Actor({Id}: {TypeId})";
}

public sealed class CarlaActorList(PyObject pythonObject) : CarlaPythonObject(pythonObject), IReadOnlyList<CarlaActor>
{
    public int Count
    {
        get
        {
            var managed = CarlaPythonUtils.ToManaged(PythonObject);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public CarlaActor this[int index]
    {
        get
        {
            var managed = CarlaPythonUtils.ToManaged(PythonObject);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The Carla actor list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var item = list[index] ?? throw new ArgumentOutOfRangeException(nameof(index));
            if (item is CarlaActor actor)
            {
                return actor;
            }

            if (item is PyObject pyObject)
            {
                return new CarlaActor(pyObject);
            }

            return new CarlaActor(PyObject.FromManagedObject(item));
        }
    }

    public IEnumerator<CarlaActor> GetEnumerator()
    {
        var managed = CarlaPythonUtils.ToManaged(PythonObject);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is CarlaActor actor)
            {
                yield return actor;
                continue;
            }

            if (item is PyObject pyObject)
            {
                yield return new CarlaActor(pyObject);
                continue;
            }

            if (item is not null)
            {
                yield return new CarlaActor(PyObject.FromManagedObject(item));
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed class CarlaMap(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public string Name => GetProperty<string>("name")!;

    public IReadOnlyList<CarlaTransform> GetSpawnPoints()
    {
        using (Py.GIL())
        {
            var result = new List<CarlaTransform>();
            var raw = PythonObject.InvokeMethod("get_spawn_points");
            var managed = CarlaPythonUtils.ToManaged(raw);
            if (managed is IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                {
                    if (item is PyObject pyObject)
                    {
                        result.Add(new CarlaTransform(pyObject));
                    }
                }
            }

            return new ReadOnlyCollection<CarlaTransform>(result);
        }
    }

    public IReadOnlyList<CarlaTransform> GetRecommendedSpawnPoints() => GetSpawnPoints();
}

public sealed class CarlaWorld(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public CarlaActorList GetActors() => Invoke<CarlaActorList>("get_actors")!;

    public CarlaActor? GetActor(int actorId)
    {
        var raw = Invoke<PyObject>("get_actor", actorId);
        if (raw is null || raw.IsNone())
        {
            return null;
        }

        return new CarlaActor(raw);
    }

    public CarlaMap GetMap() => Invoke<CarlaMap>("get_map")!;

    public string GetName() => Invoke<string>("get_name")!;

    public void Tick() => Invoke("tick");

    public bool ContainsActor(int actorId) => Invoke<bool>("contains_actor", actorId);

    public void SpawnActor(CarlaBlueprint blueprint, CarlaTransform transform) => Invoke("spawn_actor", blueprint, transform);
}

public sealed class CarlaBlueprint(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public string Id => GetProperty<string>("id")!;
    public string Tag => GetProperty<string>("tag")!;
}

public sealed class CarlaBlueprintLibrary(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public CarlaBlueprint? Find(string id) => Invoke<CarlaBlueprint>("find", id);
}

public sealed class CarlaClient : CarlaPythonObject
{
    public CarlaClient(PyObject pythonObject) : base(pythonObject)
    {
    }

    public CarlaClient(string host, int port) : base(CreateClient(host, port))
    {
    }

    private static PyObject CreateClient(string host, int port)
    {
        CarlaPythonBridge.EnsureInitialized();

        using (Py.GIL())
        {
            var clientClass = CarlaPythonBridge.Module.GetAttr("Client");
            return clientClass.Invoke(
            [
                new PyString(host),
                new PyInt(port)
            ]);
        }
    }

    public CarlaWorld GetWorld() => Invoke<CarlaWorld>("get_world")!;

    public string GetTownName() => Invoke<string>("get_town_name") ?? string.Empty;

    public void SetTimeout(float seconds) => Invoke("set_timeout", seconds);

    public bool TownMapExists(string mapName) => Invoke<bool>("town_map_exists", mapName);

    public void LoadTown(string mapName) => Invoke("load_town", mapName);

    public void ReloadWorld() => Invoke("reload_world");

    public void Disconnect() => Invoke("disconnect");
}

public sealed class CarlaSnapshot(PyObject pythonObject) : CarlaPythonObject(pythonObject)
{
    public int Frame => GetProperty<int>("frame");
}

public static class CarlaApi
{
    public static CarlaClient Connect(string host = "localhost", int port = 2000) => new(host, port);

    public static CarlaWorld GetWorld(string host = "localhost", int port = 2000)
    {
        using var client = new CarlaClient(host, port);
        return client.GetWorld();
    }

    public static string? GetVersion() => CarlaPythonBridge.GetVersion();
}
