using Python.Runtime;

namespace CarlaAPI;

public sealed class Location : Vector3D
{
    public Location(PyObject pythonObject) : base(pythonObject) { }
    public Location(float x = 0f, float y = 0f, float z = 0f) : base(x, y, z) { }

    public float Distance(Location location) =>
        Invoke<float>("distance", location);

    public new Location Abs =>
        Invoke<Location>("__abs__")!;
    public bool Equals(Location other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(Location other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Location: {X}, {Y}, {Z}>";
}

public sealed class Rotation : PythonObject
{
    public Rotation(PyObject pythonObject) : base(pythonObject) { }
    public Rotation(float pitch = 0f, float yaw = 0f, float roll = 0f) :
        base(PythonUtils.Create("Rotation",
            new PyFloat(pitch),
            new PyFloat(yaw),
            new PyFloat(roll)))
    { }

    public float Pitch => GetProperty<float>("pitch");
    public float Yaw => GetProperty<float>("yaw");
    public float Roll => GetProperty<float>("roll");

    public Vector3D ForwardVector => Invoke<Vector3D>("get_forward_vector")!;
    public Vector3D RightVector => Invoke<Vector3D>("get_right_vector")!;
    public Vector3D UpVector => Invoke<Vector3D>("get_up_vector")!;

    public bool Equals(Rotation other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(Rotation other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Rotation: Pitch={Pitch}, Yaw={Yaw}, Roll={Roll}>";
}

public sealed class Transform : PythonObject
{
    public Transform(PyObject pythonObject) : base(pythonObject) { }
    public Transform(Location location, Rotation rotation) : 
        base(PythonUtils.Create("Transform",
            location.PythonObj,
            rotation.PythonObj))
    { }

    public Location Location => GetProperty<Location>("location")!;
    public Rotation Rotation => GetProperty<Rotation>("rotation")!;

    public Location TransformPoint(Location point) =>
        Invoke<Location>("transform", point)!;

    public Vector3D ForwardVector =>
        Invoke<Vector3D>("get_forward_vector")!;

    public Vector3D RightVector =>
        Invoke<Vector3D>("get_right_vector")!;

    public Vector3D UpVector =>
        Invoke<Vector3D>("get_up_vector")!;

    public float[][] Matrix =>
        Invoke<float[][]>("get_matrix")!;

    public float[][] InverseMatrix =>
        Invoke<float[][]>("get_inverse_matrix")!;

    public bool Equals(Transform other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(Transform other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() => $"<Transform: Location={Location}; Rotation={Rotation}>";
}
