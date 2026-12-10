using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

public sealed class ActorList : PythonObject, IReadOnlyList<Actor>
{
    public ActorList(PyObject pythonObject) : base(pythonObject) { }
    public ActorList() : base(Create("ActorList")) { }

    public IReadOnlyList<Actor> Filter(string wildcardPattern) =>
        Invoke<IReadOnlyList<Actor>>("filter", wildcardPattern) ?? [];

    public Actor? Find(string id) =>
        Invoke<Actor>("find", id);

    #region IReadOnlyList

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public Actor this[int index]
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            if (managed is not IEnumerable enumerable)
            {
                throw new InvalidOperationException("The list cannot be indexed.");
            }

            var list = enumerable.Cast<object?>().ToList();
            if (index < 0 || index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            var item = list[index] ?? throw new ArgumentOutOfRangeException(nameof(index));
            if (item is Actor actor)
            {
                return actor;
            }

            if (item is PyObject pyObject)
            {
                return new Actor(pyObject);
            }

            return new Actor(PyObject.FromManagedObject(item));
        }
    }

    public IEnumerator<Actor> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is Actor actor)
            {
                yield return actor;
                continue;
            }

            if (item is PyObject pyObject)
            {
                yield return new Actor(pyObject);
                continue;
            }

            if (item is not null)
            {
                yield return new Actor(PyObject.FromManagedObject(item));
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}