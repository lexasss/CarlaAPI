using Python.Runtime;
using System.Collections;

namespace Carla.API;

public sealed class WorldSnapshot : PythonObject, IEnumerable<ActorSnapshot>
{
    public WorldSnapshot(PyObject pythonObject) : base(pythonObject) { }

    public WorldSnapshot() : base(Create("WorldSnapshot")) { }

    // Instance variables

    public int Id => GetProperty<int>("id");

    public int Frame => GetProperty<int>("frame");

    public Timestamp Timestamp => GetProperty<Timestamp>("timestamp")!;


    // Methods

    public ActorSnapshot? Find(int actorId)
        => Invoke<ActorSnapshot?>("find", actorId);

    public bool HasActor(int actorId)
        => Invoke<bool>("has_actor", actorId);


    // Dunder methods

    public bool Equals(WorldSnapshot other)
        => Invoke<bool>("__eq__", other);

    public bool NotEquals(WorldSnapshot other)
        => Invoke<bool>("__ne__", other);

    public override string ToString()
        => $"<WorldSnapshot: Frame={Frame}, Id={Id}>";

    #region IEnumerable

    public int Length => Invoke<int>("__len__");

    public IEnumerator<ActorSnapshot> GetEnumerator() =>
        PythonToList(py => new ActorSnapshot(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
