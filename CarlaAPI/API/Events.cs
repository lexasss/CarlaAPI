using Python.Runtime;

namespace Carla.API;

public sealed class CollisionEvent : SensorData
{
    public CollisionEvent(PyObject pythonObject) : base(pythonObject) { }
    public CollisionEvent() : base(Create("CollisionEvent")) { }

    public Actor? Actor => GetProperty<Actor>("actor");
    public Actor? OtherActor => GetProperty<Actor>("other_actor");
    public Vector3D? NormalImpulse => GetProperty<Vector3D>("normal_impulse");
}

public sealed class DvsEvent : SensorData
{
    public DvsEvent(PyObject pythonObject) : base(pythonObject) { }
    public DvsEvent() : base(Create("DVSEvent")) { }

    public int X => GetProperty<int>("x");
    public int Y => GetProperty<int>("y");
    public int T => GetProperty<int>("t");
    public int Polarity => GetProperty<int>("pol");
}

public sealed class LaneInvasionEvent : SensorData
{
    public LaneInvasionEvent(PyObject pythonObject) : base(pythonObject) { }
    public LaneInvasionEvent() : base(Create("LaneInvasionEvent")) { }

    public Actor? Actor => GetProperty<Actor>("actor");
    public IReadOnlyList<LaneMarking> CrossedLaneMarkings => 
        GetProperty<IReadOnlyList<LaneMarking>>("crossed_lane_markings") ?? [];
}

public sealed class ObstacleDetectionEvent : SensorData
{
    public ObstacleDetectionEvent(PyObject pythonObject) : base(pythonObject) { }
    public ObstacleDetectionEvent() : base(Create("ObstacleDetectionEvent")) { }

    public Actor? Actor => GetProperty<Actor>("actor");
    public Actor? OtherActor => GetProperty<Actor>("other_actor");
    public double Distance => GetProperty<double>("distance");
}

