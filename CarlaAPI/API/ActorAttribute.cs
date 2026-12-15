using Python.Runtime;

namespace Carla.API;

public enum ActorAttributeType : byte
{
    Bool,
    Int,
    Float,
    String,
    RgbColor,
    Vector,
}

public sealed class ActorAttribute : PythonObject
{
    public ActorAttribute(PyObject pythonObject) : base(pythonObject) { }
    public ActorAttribute() : base(Create("ActorAttribute")) { }

    // Instance variables
    public string Id => GetProperty<string>("id") ?? string.Empty;
    public bool IsModifiable => GetProperty<bool>("is_modifiable");
    public IReadOnlyList<string> RecommendedValues => GetProperty<IReadOnlyList<string>>("recommended_values") ?? [];
    public ActorAttributeType? Type => GetProperty<ActorAttributeType>("type");

    // Getter methods
    public bool? AsBool => Invoke<bool>("as_bool");
    public Color? AsColor => Invoke<Color>("as_color");
    public double? AsFloat => Invoke<double>("as_float");
    public int? AsInt => Invoke<int>("as_int");
    public string? AsStr => Invoke<string>("as_str");

    // Comparison methods
    public bool Equals(ActorAttribute other) => 
        Invoke<bool>("__eq__", other);
    public bool NotEquals(ActorAttribute other) => 
        Invoke<bool>("__ne__", other);
    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<ActorAttribute: {Id}>";
}
