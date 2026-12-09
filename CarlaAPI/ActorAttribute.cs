using Python.Runtime;

namespace CarlaAPI;

public enum ActorAttributeType : byte
{
    Bool = 0,
    Int = 1,
    Float = 2,
    String = 3,
    RgbColor = 4,
    Vector = 5,
}

public sealed class ActorAttribute : PythonObject
{
    public ActorAttribute(PyObject pythonObject) : base(pythonObject) { }
    public ActorAttribute() : base(PythonUtils.Create("ActorAttribute")) { }

    // Instance variables
    public string Id => GetProperty<string>("id") ?? string.Empty;
    public bool IsModifiable => GetProperty<bool>("is_modifiable");
    public List<string> RecommendedValues => GetProperty<List<string>>("recommended_values") ?? [];
    public ActorAttributeType? Type => GetProperty<ActorAttributeType>("type");

    // Getter methods
    public bool? AsBool => Invoke<bool>("as_bool");
    public Color? AsColor => Invoke<Color>("as_color");
    public float? AsFloat => Invoke<float>("as_float");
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
