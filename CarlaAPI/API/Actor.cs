using Python.Runtime;

namespace Carla.API;

#if CARLA_VERSION_15_OR_GREATER
public enum ActorState
{
    Invalid,
    Active,
    Dormant
}
#endif

public class Actor : PythonObject
{
    public Actor(PyObject pythonObject) : base(pythonObject) { }
    public Actor() : base(Create("Actor")) { }

    // Instance variables
#if CARLA_VERSION_15_OR_GREATER
    public ActorState ActorState => GetProperty<ActorState>("actor_state");
#endif
    public IReadOnlyDictionary<string, string?> Attributes => 
        GetProperty<IReadOnlyDictionary<string, string?>>("attributes")!;
#if CARLA_VERSION_15_OR_GREATER
    public BoundingBox BoundingBox => GetProperty<BoundingBox>("bounding_box")!;
#endif
    public int Id => GetProperty<int>("id");
#if CARLA_VERSION_15_OR_GREATER
    public bool IsActive => GetProperty<bool>("is_active");
#endif
    public bool IsAlive => GetProperty<bool>("is_alive");
#if CARLA_VERSION_15_OR_GREATER
    public bool IsDormant => GetProperty<bool>("is_dormant");
#endif
    public Actor? Parent => GetProperty<Actor>("parent");
    public IReadOnlyList<string> SemanticTags => 
        GetProperty<IReadOnlyList<string>>("semantic_tags") ?? [];
    public string TypeId => GetProperty<string>("type_id") ?? string.Empty;

    // Getter / setter pair
    public Vector3D Acceleration => 
        Invoke<Vector3D>("get_acceleration")!;
    public Vector3D AngularVelocity
    {
        get => Invoke<Vector3D>("get_angular_velocity")!;
        set => Invoke("set_target_angular_velocity", value);
    }
    public Location Location
    {
        get => Invoke<Location>("get_location")!;
        set => Invoke("set_location", value);
    }
    public Transform Transform
    {
        get => Invoke<Transform>("get_transform")!;
        set => Invoke("set_transform", value);
    }
    public Vector3D Velocity
    {
        get => Invoke<Vector3D>("get_velocity")!;
        set => Invoke("set_target_velocity", value);
    }
    public World World => Invoke<World>("get_world")!;

    // Methods
    public void SetEnableGravity(bool enableGravity) => 
        Invoke("set_enable_gravity", enableGravity);
    public void SetSimulatePhysics(bool simulatePhysics) => 
        Invoke("set_simulate_physics", simulatePhysics);

    public void AddAngularImpulse(Vector3D impulse) => 
        Invoke("add_angular_impulse", impulse);
    public void AddForce(Vector3D force) => 
        Invoke("add_force", force);
    public void AddImpulse(Vector3D impulse) => 
        Invoke("add_impulse", impulse);
    public void AddTorque(Vector3D torque) => 
        Invoke("add_torque", torque);
    public void OpenDoor(VehicleDoor door) => 
        Invoke("open_door", door);    // only for Vehicle
    public void CloseDoor(VehicleDoor door) => 
        Invoke("close_door", door);  // only for Vehicle
    public void DisableConstantVelocity() => 
        Invoke("disable_constant_velocity");
    public void EnableConstantVelocity(Vector3D velocity) => 
        Invoke("enable_constant_velocity", velocity);
    public void ShowDebugTelemetry(bool show) => 
        Invoke("show_debug_telemetry", show);

    public void Destroy() => 
        Invoke("destroy");

    public bool Equals(Actor other) => 
        Invoke<bool>("__eq__", other);
    public bool NotEquals(Actor other) => 
        Invoke<bool>("__ne__", other);
    public override string ToString() => 
        Invoke<string>("__str__") ?? $"<Actor: {TypeId} ({Id})>";

    // New
    public bool IsVehicle => this is Vehicle;
    public bool IsWalker => this is Walker;
    public bool IsWalkerAIController => this is WalkerAIController;
    public bool IsSensor => this is Sensor;
    public bool IsTrafficSign => this is TrafficSign;

    public Vehicle? AsVehicle => this is Vehicle ? (Vehicle)this : null;
    public Walker? AsWalker => this is Walker ? (Walker)this : null;
    public WalkerAIController? AsWalkerAIController => this is WalkerAIController ? (WalkerAIController)this : null;
    public Sensor? AsSensor => this is Sensor ? (Sensor)this : null;
    public TrafficSign? AsTrafficSign => this is TrafficSign ? (TrafficSign)this : null;

    // missed:
    // enable_chrono_physics
}
