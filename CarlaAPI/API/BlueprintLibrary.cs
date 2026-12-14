using Python.Runtime;
using System.Collections;

namespace Carla.API;

public sealed class BlueprintLibrary : PythonObject, IReadOnlyList<ActorBlueprint>
{
    public BlueprintLibrary(PyObject pythonObject) : base(pythonObject) { }
    public BlueprintLibrary() : base(Create("BlueprintLibrary")) { }

    public BlueprintLibrary Filter(string wildcardPattern) =>
        Invoke<BlueprintLibrary>("filter", wildcardPattern) ?? [];
    public ActorBlueprint? Find(string id) =>
        Invoke<ActorBlueprint>("find", id);

    #region IReadOnlyList

    public int Count => PythonLength();

    public ActorBlueprint this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new ActorBlueprint(PythonGetItem(index));
        }
    }

    public IEnumerator<ActorBlueprint> GetEnumerator() =>
        PythonToList(py => new ActorBlueprint(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
