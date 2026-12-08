using Python.Runtime;

namespace CarlaAPI;

public sealed class ActorBlueprint(PyObject pythonObject) : PythonObject(pythonObject)
{
    // Instance variables
    public string Id => GetProperty<string>("id")!;
    public List<string> Tags => GetProperty<List<string>>("tags")!;

    // Methods
    public bool HasAttribute(string id) =>
        Invoke<bool>("has_attribute", id);

    public bool HasTag(string tag) =>
        Invoke<bool>("has_tag", tag);

    public bool MatchTags(string wildcardPattern) =>
        Invoke<bool>("match_tags", wildcardPattern);

    // Getter / setter pair
    public ActorAttribute? GetAttribute(string id) =>
        Invoke<ActorAttribute>("get_attribute", id);

    public void SetAttribute(string id, string value) =>
        Invoke("set_attribute", id, value);

    // Dunder methods
    public int Length => Invoke<int>("__len__");

    public override string ToString() => Invoke<string>("__str__") ?? $"<ActorBlueprint: {Id}>";
}
