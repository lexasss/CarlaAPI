using Python.Runtime;

namespace CarlaAPI;

public sealed class ActorSnapshot(PyObject pythonObject) : PythonObject(pythonObject)
{
    public int Id => GetProperty<int>("id");
    public Vector3D Acceleration => Invoke<Vector3D>("get_acceleration")!;
    public Vector3D AngularVelocity => Invoke<Vector3D>("get_angular_velocity")!;
    public Transform Transform => Invoke<Transform>("get_transform")!;
    public Vector3D Velocity => Invoke<Vector3D>("get_velocity")!;
}
