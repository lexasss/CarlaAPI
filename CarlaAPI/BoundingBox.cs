using Python.Runtime;

namespace CarlaAPI;

public sealed class BoundingBox : PythonObject
{
    public BoundingBox(PyObject pythonObject) : base(pythonObject) { }
    public BoundingBox(Location location, Vector3D extent) : 
        base(PythonUtils.Create("BoundingBox", 
            location.PythonObj, 
            extent.PythonObj)) { }

    // Instance variables
    public Vector3D Extent => GetProperty<Vector3D>("extent")!;
    public Location Location => GetProperty<Location>("location")!;
    public Rotation Rotation => GetProperty<Rotation>("rotation")!;

    // Methods
    public bool Contains(Location worldPoint, Transform transform) =>
        Invoke<bool>("contains", worldPoint, transform);

    // Getter methods
    public List<Location> LocalVertices =>
        Invoke<List<Location>>("get_local_vertices") ?? [];

    public List<Location> GetWorldVertices(Transform transform) =>
        Invoke<List<Location>>("get_world_vertices", transform) ?? [];

    // Dunder methods
    public bool Equals(BoundingBox other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(BoundingBox other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() => 
        Invoke<string>("__str__") ?? $"<BoundingBox: location={Location}, extent={Extent}>";
}
