using Python.Runtime;

namespace Carla.API;

public sealed class Location : Vector3D
{
    public Location(PyObject pythonObject) : base(pythonObject) { }
    public Location(double x = 0f, double y = 0f, double z = 0f) : 
        base(Create("Location", x, y, z)) { }

    public double Distance(Location location) =>
        Invoke<double>("distance", location);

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
    public Rotation(double pitch = 0f, double yaw = 0f, double roll = 0f) :
        base(Create("Rotation", pitch, yaw, roll)) { }

    public double Pitch => GetProperty<double>("pitch");
    public double Yaw => GetProperty<double>("yaw");
    public double Roll => GetProperty<double>("roll");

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
        base(Create("Transform", location, rotation)) { }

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

    public double[][] Matrix =>
        Invoke<double[][]>("get_matrix")!;

    public double[][] InverseMatrix =>
        Invoke<double[][]>("get_inverse_matrix")!;

    public bool Equals(Transform other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(Transform other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() => $"<Transform: Location={Location}; Rotation={Rotation}>";
}
