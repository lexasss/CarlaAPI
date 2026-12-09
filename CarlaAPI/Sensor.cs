using Python.Runtime;

namespace CarlaAPI;

public class Sensor : Actor
{
    public Sensor(PyObject pythonObject) : base(pythonObject) { }
    public Sensor() : base(PythonUtils.Create("Sensor")) { }

    public bool IsListening => GetProperty<bool>("is_listening");

    public void Listen(Action<SensorData> callback) =>
        Invoke("listen", callback);

    public void Stop() =>
        Invoke("stop");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Sensor: {Id}>";
}