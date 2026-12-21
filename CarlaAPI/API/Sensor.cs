using Python.Runtime;

namespace Carla.API;

public class Sensor : Actor
{
    public Sensor(PyObject pythonObject) : base(pythonObject) { }
    public Sensor() : base(Create("Sensor")) { }

    public bool IsListening => GetProperty<bool>("is_listening");

    public void Listen(Action<SensorData> callback) =>
        Invoke("listen", callback);

    public void Stop() =>
        Invoke("stop");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Sensor: {Id}>";

#if CARLA_VERSION_14_OR_GREATER
    public bool IsListeningGBuffer(GBufferTextureID gbufferId) =>
        Invoke<bool>("is_listening_gbuffer", gbufferId);
    public void ListenToGBuffer(
        GBufferTextureID gbufferId,
        Action<API.SensorData> callback) =>
        Invoke("listen_to_gbuffer", gbufferId, callback);
    public void StopGBuffer(GBufferTextureID gbufferId) =>
        Invoke("stop_gbuffer", gbufferId);
#endif

#if CARLA_VERSION_16_OR_GREATER
    public void DisableForROS() =>
        Invoke("disable_for_ros");
    public void EnableForROS() =>
        Invoke("enable_for_ros");
    public bool IsEnabledForROS() =>
        Invoke("is_enabled_for_ros");

    public void Send(string message) =>
        Invoke("send", message);
#endif
}

public class ServerSideSensor : Sensor
{
    public ServerSideSensor(PyObject pythonObject) : base(pythonObject) { }
    public ServerSideSensor() : base(Create("ServerSideSensor")) { }
}

public class ClientSideSensor : Sensor
{
    public ClientSideSensor(PyObject pythonObject) : base(pythonObject) { }
    public ClientSideSensor() : base(Create("ClientSideSensor")) { }
}