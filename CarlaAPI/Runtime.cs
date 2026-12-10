using Python.Runtime;

namespace CarlaAPI;

public static class Runtime
{
    public static bool IsInitialized => _initialized;

    public static PyObject Carla => _carlaModule ?? throw new InvalidOperationException("The Carla module is not initialized.");
    public static PyObject Builtins => _builtinsModule ?? throw new InvalidOperationException("The Builtins module is not initialized.");
    public static PyObject Copy => _copy ?? throw new InvalidOperationException("The Copy module is not initialized.");

    public static void Initialize(string? pythonDll = null, string? eggPath = null)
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

            _carlaModule = Py.Import("carla");
            _builtinsModule = Py.Import("builtins");
            _copy = Py.Import("copy");
            /*
            var items = _carlaModule.Dir();
            for (int i = 0; i < items.Length(); i++)
            {
                var item = items[i];
                Console.WriteLine(item.ToString());
            }*/
        }

        _initialized = true;
    }

    public static PyObject Import(string moduleName)
    {
        using (Py.GIL())
        {
            return Py.Import(moduleName);
        }
    }

    #region Internal

    private static bool _initialized;

    private static PyObject? _carlaModule;
    private static PyObject? _builtinsModule;
    private static PyObject? _copy;

    #endregion
}
