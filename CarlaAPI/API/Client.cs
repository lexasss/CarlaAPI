namespace Carla.API;

public sealed class Client : PythonObject
{
    public static Client? Instance => _ref;

    public Client(string host, int port, int workerThreads = 0) : 
        base(Create("Client", host, port, workerThreads))
    {
        if (_ref != null)
            throw new Exception("CARLA client already exists");
        _ref = this;
    }

    public override void Dispose()
    {
        _ref = null;
        base.Dispose();
    }

    // Getter methods
    public IReadOnlyList<string> Maps => 
        Invoke<IReadOnlyList<string >>("get_available_maps") ?? [];
    public string ClientVersion => 
        Invoke<string>("get_client_version") ?? string.Empty;
    public string ServerVersion => 
        Invoke<string>("get_server_version") ?? string.Empty;
    public World World => 
        Invoke<World>("get_world")!;

    // missed:
    // get_required_files

    // Methods

    public void LoadWorld(string name, bool resetSettings = true, MapLayer mapLayers = MapLayer.All) => 
        Invoke("load_world", name, resetSettings, mapLayers);
    public void ReloadWorld(bool resetSettings = true) => 
        Invoke("reload_world", resetSettings);
    public TrafficManager GetTrafficManager(int clientConnection = 8000) => 
        Invoke<TrafficManager>("get_trafficmanager", clientConnection)!;
    public void SetTimeout(double seconds) => 
        Invoke("set_timeout", seconds);

    public void ApplyBatch(IReadOnlyList<Commands.CommandBase> commands) =>
        Invoke("apply_batch", commands);
    public IReadOnlyList<Commands.Response> ApplyBatchSync(IReadOnlyList<Commands.CommandBase> commands, bool dueTickCue = false) =>
        Invoke<IReadOnlyList<Commands.Response>>("apply_batch_sync", commands, dueTickCue) ?? [];

    // missed:
    //
    // apply_batch
    // apply_batch_sync
    // generate_opendrive_world
    // replay_file
    // request_file
    // show_recorder_actors_blocked
    // show_recorder_collisions
    // show_recorder_file_info
    // start_recorder
    // stop_recorder
    // stop_replayer
    // set_files_base_folder
    // set_replayer_ignore_hero
    // set_replayer_time_factor
    static Client? _ref;
}