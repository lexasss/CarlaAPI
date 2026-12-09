using Python.Runtime;

namespace CarlaAPI;

public abstract class SensorData : PythonObject
{
    public SensorData(PyObject pythonObject) : base(pythonObject) { }

    // Instance variables
    public int Frame => GetProperty<int>("frame");
    public double Timestamp => GetProperty<double>("timestamp");
    public Transform? Transform => GetProperty<Transform>("transform");
}