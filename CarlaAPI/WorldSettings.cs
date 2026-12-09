using Python.Runtime;

namespace CarlaAPI;

public sealed class WorldSettings : PythonObject
{
    public WorldSettings(PyObject pythonObject) : base(pythonObject) { }

    public WorldSettings(
        bool synchronousMode = false,
        bool noRenderingMode = false,
        float fixedDeltaSeconds = 0.0f)
        : base(PythonUtils.Create(
            "WorldSettings",
            PythonUtils.ToPyBool(synchronousMode),
            PythonUtils.ToPyBool(noRenderingMode),
            new PyFloat(fixedDeltaSeconds)))
    { }

    // Instance variables

    public bool SynchronousMode
        => GetProperty<bool>("synchronous_mode");

    public bool NoRenderingMode
        => GetProperty<bool>("no_rendering_mode");

    public float FixedDeltaSeconds
        => GetProperty<float>("fixed_delta_seconds");

    public bool Substepping
        => GetProperty<bool>("substepping");

    public float MaxSubstepDeltaTime
        => GetProperty<float>("max_substep_delta_time");

    public int MaxSubsteps
        => GetProperty<int>("max_substeps");

    public float MaxCullingDistance
        => GetProperty<float>("max_culling_distance");

    public bool DeterministicRagdolls
        => GetProperty<bool>("deterministic_ragdolls");

    public float TileStreamDistance
        => GetProperty<float>("tile_stream_distance");

    public float ActorActiveDistance
        => GetProperty<float>("actor_active_distance");


    // Dunder methods

    public bool Equals(WorldSettings other)
        => Invoke<bool>("__eq__", other);
    public bool NotEquals(WorldSettings other)
        => Invoke<bool>("__ne__", other);

    public override string ToString()
        => Invoke<string>("__str__") ?? "<WorldSettings>";
}
