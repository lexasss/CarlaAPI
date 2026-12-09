using Python.Runtime;

namespace CarlaAPI;

public static class Runtime
{
    public static bool IsInitialized => _initialized;

    public static PyObject Carla
    {
        get
        {
            if (!PythonEngine.IsInitialized)
                throw new InvalidOperationException("The Python module is not initialized.");

            return _carlaModule ?? throw new InvalidOperationException("The Carla module is not initialized.");
        }
    }

    public static PyObject Builtins
    {
        get
        {
            if (!PythonEngine.IsInitialized)
                throw new InvalidOperationException("The Python module is not initialized.");

            return _builtinsModule ?? throw new InvalidOperationException("The Builtins module is not initialized.");
        }
    }

    public static void Initialize(string? pythonDll = null, string? eggPath = null)
    {
        lock (SyncRoot)
        {
            if (_initialized)
                return;

            pythonDll ??= Environment.GetEnvironmentVariable("CARLA_PYTHON_DLL");
            if (pythonDll is null)
                throw new InvalidOperationException(
                    "No python DLL specified. Set the CARLA_PYTHON_DLL environment variable or pass it as a parameter.");

            eggPath ??= Environment.GetEnvironmentVariable("CARLA_EGG");
            if (eggPath is null)
                throw new InvalidOperationException(
                    "No egg path specified. Set the CARLA_EGG environment variable or pass it as a parameter.");

            if (!PythonEngine.IsInitialized)
            {
                Python.Runtime.Runtime.PythonDLL = pythonDll;
                PythonEngine.Initialize();
                PythonEngine.BeginAllowThreads();
            }

            using (Py.GIL())
            {
                dynamic sys = Py.Import("sys");
                sys.path.append(eggPath);

                //Py.Import("sys").GetAttr("path").GetAttr("append").Invoke(new PyString(eggPath));

                _builtinsModule = Py.Import("builtins");
                _carlaModule = Py.Import("carla");
            }
            _initialized = true;
        }
    }

    public static PyObject Import(string moduleName)
    {
        if (!PythonEngine.IsInitialized)
            throw new InvalidOperationException("The Python module is not initialized.");

        using (Py.GIL())
        {
            return Py.Import(moduleName);
        }
    }

    public static string? GetVersion()
    {
        if (!PythonEngine.IsInitialized)
            throw new InvalidOperationException("The Python module is not initialized.");

        using (Py.GIL())
        {
            var version = _carlaModule!.GetAttr("__version__");
            return version.ToString();
        }
    }

    #region Internal

    private static readonly Lock SyncRoot = new();
    private static bool _initialized;
    private static PyObject? _carlaModule;
    private static PyObject? _builtinsModule;

    #endregion
}
