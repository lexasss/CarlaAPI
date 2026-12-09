using Python.Runtime;

namespace CarlaAPI;

public sealed class CollisionEvent : SensorData
{
    public CollisionEvent(PyObject pythonObject) : base(pythonObject) { }
    public CollisionEvent() : base(PythonUtils.Create("CollisionEvent")) { }

    public Actor? Actor => GetProperty<Actor>("actor");
    public Actor? OtherActor => GetProperty<Actor>("other_actor");
    public Vector3D? NormalImpulse => GetProperty<Vector3D>("normal_impulse");
}

public sealed class LaneInvasionEvent : SensorData
{
    public LaneInvasionEvent(PyObject pythonObject) : base(pythonObject) { }
    public LaneInvasionEvent() : base(PythonUtils.Create("LaneInvasionEvent")) { }

    public Actor? Actor => GetProperty<Actor>("actor");
    public List<LaneMarking> CrossedLaneMarkings => GetProperty<List<LaneMarking>>("crossed_lane_markings") ?? [];
}

public sealed class ObstacleDetectionEvent : SensorData
{
    public ObstacleDetectionEvent(PyObject pythonObject) : base(pythonObject) { }
    public ObstacleDetectionEvent() : base(PythonUtils.Create("ObstacleDetectionEvent")) { }

    public Actor? Actor => GetProperty<Actor>("actor");
    public Actor? OtherActor => GetProperty<Actor>("other_actor");
    public float Distance => GetProperty<float>("distance");
}

