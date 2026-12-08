using Python.Runtime;

namespace CarlaAPI;

public sealed class BoundingBox : PythonObject
{
    // Instance variables
    public Vector3D Extent => GetProperty<Vector3D>("extent")!;
    public Location Location => GetProperty<Location>("location")!;
    public Rotation Rotation => GetProperty<Rotation>("rotation")!;

    public BoundingBox(PyObject pythonObject, Location location, Vector3D extent) : base(pythonObject)
    {
        SetProperty("location", location);
        SetProperty("extent", extent);
    }

    // Methods
    public bool Contains(Location worldPoint, Transform transform) =>
        Invoke<bool>("contains", worldPoint, transform);

    // Getter methods
    public List<Location> LocalVertices =>
        Invoke<List<Location>>("get_local_vertices")!;

    public List<Location> GetWorldVertices(Transform transform) =>
        Invoke<List<Location>>("get_world_vertices", transform)!;

    // Dunder methods
    public bool Equals(BoundingBox other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(BoundingBox other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() => Invoke<string>("__str__") ?? $"<BoundingBox: location={Location}, extent={Extent}>";
}
