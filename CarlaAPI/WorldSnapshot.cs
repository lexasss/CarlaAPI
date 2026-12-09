using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

public sealed class WorldSnapshot : PythonObject, IEnumerable<ActorSnapshot>
{
    public WorldSnapshot(PyObject pythonObject) : base(pythonObject) { }

    public WorldSnapshot() : base(PythonUtils.Create("WorldSnapshot")) { }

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

    public int Count => Invoke<int>("__len__");

    public IEnumerator<ActorSnapshot> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is ActorSnapshot actorSnapshot)
            {
                yield return actorSnapshot;
                continue;
            }

            if (item is PyObject pyObject)
            {
                yield return new ActorSnapshot(pyObject);
                continue;
            }

            if (item is not null)
            {
                yield return new ActorSnapshot(PyObject.FromManagedObject(item));
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
