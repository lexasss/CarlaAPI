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