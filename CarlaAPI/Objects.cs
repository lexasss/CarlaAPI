using Python.Runtime;
using System.Collections;
using System.Collections.ObjectModel;

namespace CarlaAPI;

public enum VehicleDoor : byte
{
    FrontLeft = 0,
    FrontRight = 1,
    BackLeft = 2,
    BackRight = 3,
    All = 4
}

public sealed class Location(PyObject pythonObject) : PythonObject(pythonObject)
{
    public double X => GetProperty<double>("x");
    public double Y => GetProperty<double>("y");
    public double Z => GetProperty<double>("z");

    public override string ToString() => $"({X}, {Y}, {Z})";
}

public sealed class Vector3D(PyObject pythonObject) : PythonObject(pythonObject)
{
    public double X => GetProperty<double>("x");
    public double Y => GetProperty<double>("y");
    public double Z => GetProperty<double>("z");

    public override string ToString() => $"({X}, {Y}, {Z})";
}

public sealed class Rotation(PyObject pythonObject) : PythonObject(pythonObject)
{
    public float Pitch => GetProperty<float>("pitch");
    public float Yaw => GetProperty<float>("yaw");
    public float Roll => GetProperty<float>("roll");

    public override string ToString() => $"(pitch={Pitch}, yaw={Yaw}, roll={Roll})";
}

public sealed class Transform(PyObject pythonObject) : PythonObject(pythonObject)
{
    public Location Location => GetProperty<Location>("location")!;
    public Rotation Rotation => GetProperty<Rotation>("rotation")!;

    public override string ToString() => $"Location={Location}; Rotation={Rotation}";
}

public sealed class Color : PythonObject
{
    public int R => GetProperty<int>("r");
    public int G => GetProperty<int>("g");
    public int B => GetProperty<int>("b");
    public int A => GetProperty<int>("a");

    public override string ToString() => $"({R}, {G}, {B}, {A})";

    public Color(PyObject pythonObject, int r = 0, int g = 0, int b = 0, int a = 255) : base(pythonObject)
    {
        SetProperty("r", r);
        SetProperty("g", g);
        SetProperty("b", b);
        SetProperty("a", a);
    }
}

public sealed class Map(PyObject pythonObject) : PythonObject(pythonObject)
{
    public string Name => GetProperty<string>("name")!;

    public IReadOnlyList<Transform> GetSpawnPoints()
    {
        using (Py.GIL())
        {
            var result = new List<Transform>();
            var raw = PythonObj.InvokeMethod("get_spawn_points");
            var managed = PythonUtils.ToManaged(raw);
            if (managed is IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                {
                    if (item is PyObject pyObject)
                    {
                        result.Add(new Transform(pyObject));
                    }
                }
            }

            return new ReadOnlyCollection<Transform>(result);
        }
    }

    public IReadOnlyList<Transform> GetRecommendedSpawnPoints() => GetSpawnPoints();
}

public sealed class World(PyObject pythonObject) : PythonObject(pythonObject)
{
    public ActorList GetActors() => Invoke<ActorList>("get_actors")!;

    public Actor? GetActor(int actorId)
    {
        var raw = Invoke<PyObject>("get_actor", actorId);
        if (raw is null || raw.IsNone())
        {
            return null;
        }

        return new Actor(raw);
    }

    public Map GetMap() => Invoke<Map>("get_map")!;

    public string GetName() => Invoke<string>("get_name")!;

    public void Tick() => Invoke("tick");

    public bool ContainsActor(int actorId) => Invoke<bool>("contains_actor", actorId);

    public void SpawnActor(ActorBlueprint blueprint, Transform transform) => Invoke("spawn_actor", blueprint, transform);
}

public enum AttachmentType
{
    Rigid,
    SpringArm,
}
