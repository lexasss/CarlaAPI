using Python.Runtime;

namespace Carla;

public static class Runtime
{
    public static bool IsInitialized => _initialized;

    public static PyObject Carla => _carlaModule ?? throw new InvalidOperationException("The Carla module is not initialized.");
    public static string PythonVersion { get; private set; } = string.Empty;
    public static string CarlaVersion { get; private set; } = string.Empty;
    public static string CarlaPythonVersion { get; private set; } = string.Empty;

    public static void Initialize(string? pythonDllPath = null, string? eggPath = null)
    {
        if (_initialized)
            return;

        if (!Path.Exists(pythonDllPath))
            pythonDllPath = Environment.GetEnvironmentVariable("CARLA_PYTHON_DLL", EnvironmentVariableTarget.User);
        if (!Path.Exists(eggPath))
            eggPath = Environment.GetEnvironmentVariable("CARLA_EGG", EnvironmentVariableTarget.User);

        if (pythonDllPath is null)
            throw new InvalidOperationException(
                "No python DLL specified. Set CARLA_PYTHON_DLL user environment variable or pass it as a parameter.");

        if (eggPath is null)
            throw new InvalidOperationException(
                "No egg path specified. Set CARLA_EGG user environment variable or pass it as a parameter.");

        var eggName = Path.GetFileNameWithoutExtension(eggPath);
        var p = eggName.Split('-');
        if (p.Length >= 3)
        {
            CarlaVersion = p[1];
            CarlaPythonVersion = p[2][2..];

            EnsureAPIMatch();
        }

        if (!PythonEngine.IsInitialized)
        {
            Python.Runtime.Runtime.PythonDLL = pythonDllPath;
            PythonEngine.Initialize();
            PythonEngine.BeginAllowThreads();
        }

        using (Py.GIL())
        {
            dynamic sys = Py.Import("sys");
            sys.path.append(eggPath);

            PythonVersion = ((PyObject)sys)
                .GetAttr("version")
                .As<string>()
                .Split(' ')[0];

            _carlaModule = Py.Import("carla");
        }

        _initialized = true;
    }

    public static PyObject? GetModule(string moduleName)
    {
        if (_modules.TryGetValue(moduleName, out var module))
            return module;

        using (Py.GIL())
        {
            var importedModule = Py.Import(moduleName);
            if (importedModule != null)
                _modules.Add(moduleName, importedModule);

            return importedModule;
        }
    }

    public static PyObject? GetCarlaType(string typeName)
    {
        if (_carlaTypes.TryGetValue(typeName, out var type))
            return type;

        using (Py.GIL())
        {
            var importedType = _carlaModule?.GetAttr(typeName);
            if (importedType != null)
                _carlaTypes.Add(typeName, importedType);

            return importedType;
        }
    }

    #region Internal

    private static bool _initialized;

    private static PyObject? _carlaModule;

    private static Dictionary<string, PyObject> _modules = [];
    private static Dictionary<string, PyObject> _carlaTypes= [];

    private static void EnsureAPIMatch()
    {
        int loadedVersion = int.Parse(CarlaVersion.Split('.').Last());
        int expectedVersion = 13;
#if CARLA_VERSION_16_OR_GREATER
        expectedVersion = 16;
#elif CARLA_VERSION_15_OR_GREATER
        expectedVersion = 15;
#elif CARLA_VERSION_14_OR_GREATER
        expectedVersion = 14;
#endif
        if (loadedVersion < expectedVersion)
            throw new Exception($"Version mismatch: expected 0.9.{expectedVersion} or higher, but loaded {CarlaVersion}");
    }

    #endregion
}
