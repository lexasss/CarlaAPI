using Python.Runtime;
using System.Collections;

namespace Carla.API;

/// <summary>
/// Car blueprints attributes: 
///   role_name (str)
///   color (Color)
///   sticky_control (bool)
///   object_type (str)
///   generation (int)
///   number_of_wheels (int)
/// </summary>
public sealed class ActorBlueprint : PythonObject, IEnumerable<ActorAttribute>
{
    public ActorBlueprint(PyObject pythonObject) : base(pythonObject) { }
    public ActorBlueprint() : base(Create("ActorBlueprint")) { }

    // Instance variables
    public string Id => GetProperty<string>("id") ?? string.Empty;
    public IReadOnlyList<string> Tags => GetProperty<IReadOnlyList<string>>("tags") ?? [];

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
    public override string ToString() => 
        Invoke<string>("__str__") ?? $"<ActorBlueprint: {Id}>";

    #region IEnumerator

    public int Length => Invoke<int>("__len__");

    public IEnumerator<ActorAttribute> GetEnumerator() =>
        PythonToList(py => new ActorAttribute(py)).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion
}
