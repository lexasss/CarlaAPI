using Python.Runtime;

namespace CarlaAPI;

public sealed class ActorSnapshot : PythonObject
{
    public ActorSnapshot(PyObject pythonObject) : base(pythonObject) { }
    public ActorSnapshot() : base(PythonUtils.Create("ActorSnapshot")) { }

    public int Id => GetProperty<int>("id");

    public Vector3D Acceleration => 
        Invoke<Vector3D>("get_acceleration")!;
    public Vector3D AngularVelocity => 
        Invoke<Vector3D>("get_angular_velocity")!;
    public Transform Transform => 
        Invoke<Transform>("get_transform")!;
    public Vector3D Velocity => 
        Invoke<Vector3D>("get_velocity")!;
}
