using Python.Runtime;
using System.Collections;

namespace CarlaAPI;

public sealed class BlueprintLibrary : PythonObject, IReadOnlyList<ActorBlueprint>
{
    public BlueprintLibrary(PyObject pythonObject) : base(pythonObject) { }
    public BlueprintLibrary() : base(PythonUtils.Create("BlueprintLibrary")) { }

    public BlueprintLibrary? Filter(string wildcardPattern) =>
        Invoke<BlueprintLibrary>("filter", wildcardPattern);
    public ActorBlueprint? Find(string id) =>
        Invoke<ActorBlueprint>("find", id);

    #region IReadOnlyList

    public int Count
    {
        get
        {
            var managed = PythonUtils.ToManaged(PythonObj);
            return managed is IEnumerable enumerable ? enumerable.Cast<object?>().Count() : 0;
        }
    }

    public ActorBlueprint this[int index]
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
            if (item is ActorBlueprint actorBlueprint)
            {
                return actorBlueprint;
            }

            if (item is PyObject pyObject)
            {
                return new ActorBlueprint(pyObject);
            }

            return new ActorBlueprint(PyObject.FromManagedObject(item));
        }
    }

    public IEnumerator<ActorBlueprint> GetEnumerator()
    {
        var managed = PythonUtils.ToManaged(PythonObj);
        if (managed is not IEnumerable enumerable)
        {
            yield break;
        }

        foreach (var item in enumerable)
        {
            if (item is ActorBlueprint actorBlueprint)
            {
                yield return actorBlueprint;
                continue;
            }

            if (item is PyObject pyObject)
            {
                yield return new ActorBlueprint(pyObject);
                continue;
            }

            if (item is not null)
            {
                yield return new ActorBlueprint(PyObject.FromManagedObject(item));
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
