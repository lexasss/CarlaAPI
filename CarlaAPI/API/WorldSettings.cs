using Python.Runtime;

namespace Carla.API;

public sealed class WorldSettings : PythonObject
{
    public WorldSettings(PyObject pythonObject) : base(pythonObject) { }

    public WorldSettings(
        bool synchronousMode = false, 
        bool noRenderingMode = false, 
        double fixedDeltaSeconds = 0.0f
#if CARLA_VERSION_15_OR_GREATER
        , 
        double maxCullingDistance = 0.0,
        bool deterministicRagdolls = false,
        double tileStreamDistance = 3000,
        double actorActiveDistance = 2000,
        bool spectatorAsEgo = True
#endif
        )
        : base(Create("WorldSettings", synchronousMode, noRenderingMode, fixedDeltaSeconds
#if CARLA_VERSION_15_OR_GREATER
            maxCullingDistance, deterministicRagdolls, tileStreamDistance, actorActiveDistance, spectatorAsEgo
#endif
            ))
    { }

    // Instance variables

    public bool SynchronousMode
        => GetProperty<bool>("synchronous_mode");

    public bool NoRenderingMode
        => GetProperty<bool>("no_rendering_mode");

    public double FixedDeltaSeconds
        => GetProperty<double>("fixed_delta_seconds");

    public bool Substepping
        => GetProperty<bool>("substepping");

    public double MaxSubstepDeltaTime
        => GetProperty<double>("max_substep_delta_time");

    public int MaxSubsteps
        => GetProperty<int>("max_substeps");

    public double MaxCullingDistance
        => GetProperty<double>("max_culling_distance");

    public bool DeterministicRagdolls
        => GetProperty<bool>("deterministic_ragdolls");

    public double TileStreamDistance
        => GetProperty<double>("tile_stream_distance");

    public double ActorActiveDistance
        => GetProperty<double>("actor_active_distance");

#if CARLA_VERSION_15_OR_GREATER
    public bool SpectatorAsEgo
        => GetProperty<bool>("spectator_as_ego");
#endif


    // Dunder methods

    public bool Equals(WorldSettings other)
        => Invoke<bool>("__eq__", other);
    public bool NotEquals(WorldSettings other)
        => Invoke<bool>("__ne__", other);

    public override string ToString()
        => Invoke<string>("__str__") ?? "<WorldSettings>";
}
