using Python.Runtime;

namespace CarlaAPI;

public sealed class Client(string host, int port) : PythonObject(CreateClient(host, port))
{
    private static PyObject CreateClient(string host, int port)
    {
        if (!Runtime.IsInitialized)
            throw new InvalidOperationException("The Python runtime or Carla module is not initialized.");

        using (Py.GIL())
        {
            var clientClass = Runtime.Module.GetAttr("Client");
            return clientClass.Invoke(
            [
                new PyString(host),
                new PyInt(port)
            ]);
        }
    }

    public World GetWorld() => Invoke<World>("get_world")!;

    public string GetTownName() => Invoke<string>("get_town_name") ?? string.Empty;

    public void SetTimeout(float seconds) => Invoke("set_timeout", seconds);

    public bool TownMapExists(string mapName) => Invoke<bool>("town_map_exists", mapName);

    public void LoadTown(string mapName) => Invoke("load_town", mapName);

    public void ReloadWorld() => Invoke("reload_world");

    public void Disconnect() => Invoke("disconnect");
}