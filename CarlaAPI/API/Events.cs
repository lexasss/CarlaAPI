using Python.Runtime;
using System.Collections;

namespace Carla.API;

public sealed class CollisionEvent(PyObject pythonObject)
    : SensorData(pythonObject)
{
    public Actor? Actor => GetProperty<Actor>("actor");
    public Actor? OtherActor => GetProperty<Actor>("other_actor");
    public Vector3D? NormalImpulse => GetProperty<Vector3D>("normal_impulse");
}

public sealed class DvsEvent(PyObject pythonObject)
    : SensorData(pythonObject)
{
    public int X => GetProperty<int>("x");
    public int Y => GetProperty<int>("y");
    public int T => GetProperty<int>("t");
    public int Polarity => GetProperty<int>("pol");
}

public sealed class LaneInvasionEvent(PyObject pythonObject)
    : SensorData(pythonObject)
{
    public Actor? Actor => GetProperty<Actor>("actor");
    public IReadOnlyList<LaneMarking> CrossedLaneMarkings => 
        GetProperty<IReadOnlyList<LaneMarking>>("crossed_lane_markings") ?? [];
}

public sealed class ObstacleDetectionEvent(PyObject pythonObject)
    : SensorData(pythonObject)
{
    public Actor? Actor => GetProperty<Actor>("actor");
    public Actor? OtherActor => GetProperty<Actor>("other_actor");
    public double Distance => GetProperty<double>("distance");
}

public sealed class CAMEvent(PyObject pythonObject)
    : SensorData(pythonObject), IReadOnlyList<CAMData>
{
    public int GetMessageCount() => Invoke<int>("get_message_count");

    #region IReadOnlyList

    public int Count => Invoke<int>("get_message_count");
    public CAMData this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new CAMData(PythonGetItem(index));
        }
    }

    public IEnumerator<CAMData> GetEnumerator() =>
        PythonToList(py => new CAMData(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() =>
        GetEnumerator();

    #endregion
}

public sealed class CustomV2XEvent(PyObject pythonObject)
    : SensorData(pythonObject), IReadOnlyList<CustomV2XData>
{
    public int GetMessageCount() => Invoke<int>("get_message_count");

    #region IReadOnlyList

    public int Count => Invoke<int>("get_message_count");

    public CustomV2XData this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new CustomV2XData(PythonGetItem(index));
        }
    }

    public IEnumerator<CustomV2XData> GetEnumerator() =>
        PythonToList(py => new CustomV2XData(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() =>
        GetEnumerator();

    #endregion
}