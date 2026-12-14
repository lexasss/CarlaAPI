using Python.Runtime;
using System.Collections;

namespace Carla.API;

public sealed class ActorList : PythonObject, IReadOnlyList<Actor>
{
    public ActorList(PyObject pythonObject) : base(pythonObject) { }
    public ActorList() : base(Create("ActorList")) { }

    public IReadOnlyList<Actor> Filter(string wildcardPattern) =>
        (Invoke<IReadOnlyList<Actor>>("filter", wildcardPattern) ?? [])
        .Cast<Actor>()
        .ToList();

    public Actor? Find(string id) =>
        Invoke<Actor>("find", id);

    #region IReadOnlyList

    public int Count => PythonLength();

    public Actor this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new Actor(PythonGetItem(index));
        }
    }

    public IEnumerator<Actor> GetEnumerator() =>
        PythonToList(py => new Actor(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}