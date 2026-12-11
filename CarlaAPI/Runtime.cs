using Python.Runtime;

namespace CarlaAPI;

public static class Runtime
{
    public static bool IsInitialized => _initialized;

    public static PyObject Carla => _carlaModule ?? throw new InvalidOperationException("The Carla module is not initialized.");

    public static void Initialize(string? pythonDll = null, string? eggPath = null)
    {
        if (_initialized)
            return;

        if (!Path.Exists(pythonDll))
            pythonDll = Environment.GetEnvironmentVariable("CARLA_PYTHON_DLL", EnvironmentVariableTarget.User);
        if (!Path.Exists(eggPath))
            eggPath = Environment.GetEnvironmentVariable("CARLA_EGG", EnvironmentVariableTarget.User);

        if (pythonDll is null)
            throw new InvalidOperationException(
                "No python DLL specified. Set CARLA_PYTHON_DLL user environment variable or pass it as a parameter.");

        if (eggPath is null)
            throw new InvalidOperationException(
                "No egg path specified. Set CARLA_EGG user environment variable or pass it as a parameter.");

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

    public static PyObject GetModule(string moduleName)
    {
        if (_modules.TryGetValue(moduleName, out var module))
            return module;

        using (Py.GIL())
        {
            var importedModule = Py.Import(moduleName);
            if (importedModule != null)
            {
                _modules.Add(moduleName, importedModule);
                return importedModule;
            }
        }

        throw new Exception($"Cannot find module '{moduleName}'");
    }

    #region Internal

    private static bool _initialized;

    private static PyObject? _carlaModule;

    public static Dictionary<string, PyObject> _modules = [];

    #endregion
}
