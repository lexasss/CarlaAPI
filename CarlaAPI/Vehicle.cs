using Python.Runtime;

namespace CarlaAPI;

public enum VehicleDoor : byte
{
    FrontLeft,
    FrontRight,
    BackLeft,
    BackRight,
    All
}

[Flags]
public enum VehicleLightState : ushort
{
    None,
    Position,
    LowBeam,
    HighBeam,
    Brake,
    RightBlinker,
    LeftBlinker,
    Reverse,
    Fog,
    Interior,
    Special1,
    Special2,
    All
}

public enum VehicleWheelLocation : byte
{
    FL_Wheel = 0,
    FR_Wheel = 1,
    BL_Wheel = 2,
    BR_Wheel = 3,
    Front_Wheel = 0,
    Back_Wheel = 1
}

public sealed class WheelPhysicsControl : PythonObject
{
    public WheelPhysicsControl(PyObject pythonObject) : base(pythonObject) { }
    public WheelPhysicsControl(
        float tireFriction = 2f,
        float dampingRate = 0.25f,
        float maxSteerAngle = 70f,
        float radius = 30f,
        float maxBrakeTorque = 1500f,
        float maxHandbrakeTorque = 3000f,
        Vector3D? position = null) :
        base(PythonUtils.Create("WheelPhysicsControl",
            new PyFloat(tireFriction),
            new PyFloat(dampingRate),
            new PyFloat(maxSteerAngle),
            new PyFloat(radius),
            new PyFloat(maxBrakeTorque),
            new PyFloat(maxHandbrakeTorque),
            (position ?? new Vector3D()).PythonObj))
    { }

    public float TireFriction => GetProperty<float>("tire_friction");
    public float DampingRate => GetProperty<float>("damping_rate");
    public float MaxSteerAngle => GetProperty<float>("max_steer_angle");
    public float Radius => GetProperty<float>("radius");
    public float MaxBrakeTorque => GetProperty<float>("max_brake_torque");
    public float MaxHandbrakeTorque => GetProperty<float>("max_handbrake_torque");

    public Vector3D Position => GetProperty<Vector3D>("position")!;

    public float LongStiffValue => GetProperty<float>("long_stiff_value");
    public float LatStiffMaxLoad => GetProperty<float>("lat_stiff_max_load");
    public float LatStiffValue => GetProperty<float>("lat_stiff_value");

    public bool Equals(WheelPhysicsControl other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(WheelPhysicsControl other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<WheelPhysicsControl: Radius={Radius}, TireFriction={TireFriction}>";
}

public sealed class VehicleControl : PythonObject
{
    public VehicleControl(PyObject pythonObject) : base(pythonObject) { }
    public VehicleControl(float throttle = 0f, float steer = 0f, float brake = 0f, bool handBrake = false, bool reverse = false, bool manualGearShift = false, int gear = 0) : 
        base(PythonUtils.Create("VehicleControl",
            new PyFloat(throttle),
            new PyFloat(steer),
            new PyFloat(brake),
            new PyInt(handBrake ? 1 : 0),
            new PyInt(reverse ? 1 : 0),
            new PyInt(manualGearShift ? 1 : 0),
            new PyInt(gear)))
    { }

    public float Throttle => GetProperty<float>("throttle");
    public float Steer => GetProperty<float>("steer");
    public float Brake => GetProperty<float>("brake");
    public bool HandBrake => GetProperty<bool>("hand_brake");
    public bool Reverse => GetProperty<bool>("reverse");
    public bool ManualGearShift => GetProperty<bool>("manual_gear_shift");
    public int Gear => GetProperty<int>("gear");

    public bool Equals(VehicleControl other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(VehicleControl other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<VehicleControl: Throttle={Throttle}, Steer={Steer}, Brake={Brake}, Gear={Gear}>";
}

public sealed class VehiclePhysicsControl : PythonObject
{
    public VehiclePhysicsControl(PyObject pythonObject) : base(pythonObject) { }
    public VehiclePhysicsControl(
        IReadOnlyList<Vector2D> torqueCurve,
        float maxRpm = 5000f,
        float moi = 1f,
        float dampingRateFullThrottle = 0.15f,
        float dampingRateZeroThrottleClutchEngaged = 2f,
        float dampingRateZeroThrottleClutchDisengaged = 0.35f,
        bool useGearAutobox = true,
        float gearSwitchTime = 0.5f,
        float clutchStrength = 10f,
        float finalRatio = 4f,
        IReadOnlyList<GearPhysicsControl>? forwardGears = null,
        float dragCoefficient = 0.3f,
        Vector3D? centerOfMass = null,
        Vector2D? steeringCurve = null,
        IReadOnlyList<WheelPhysicsControl>? wheels = null,
        bool useSweepWheelCollision = false,
        float mass = 1000f) :
        base(PythonUtils.Create("VehiclePhysicsControl",
            new PyList(PythonUtils.ToPython(torqueCurve)),
            new PyFloat(maxRpm),
            new PyFloat(moi),
            new PyFloat(dampingRateFullThrottle),
            new PyFloat(dampingRateZeroThrottleClutchEngaged),
            new PyFloat(dampingRateZeroThrottleClutchDisengaged),
            new PyInt(useGearAutobox ? 1 : 0),
            new PyFloat(gearSwitchTime),
            new PyFloat(clutchStrength),
            new PyFloat(finalRatio),
            new PyList(PythonUtils.ToPython(forwardGears ?? [])),
            new PyFloat(dragCoefficient),
            (centerOfMass ?? new Vector3D()).PythonObj,
            (steeringCurve ?? new Vector2D()).PythonObj,
            new PyList(PythonUtils.ToPython(wheels ?? [])),
            new PyInt(useSweepWheelCollision ? 1 : 0),
            new PyFloat(mass)))
    { }

    public IReadOnlyList<Vector2D> TorqueCurve => GetProperty<IReadOnlyList<Vector2D>>("torque_curve") ?? [];

    public float MaxRpm => GetProperty<float>("max_rpm");
    public float Moi => GetProperty<float>("moi");

    public float DampingRateFullThrottle =>
        GetProperty<float>("damping_rate_full_throttle");

    public float DampingRateZeroThrottleClutchEngaged =>
        GetProperty<float>("damping_rate_zero_throttle_clutch_engaged");

    public float DampingRateZeroThrottleClutchDisengaged =>
        GetProperty<float>("damping_rate_zero_throttle_clutch_disengaged");

    public bool UseGearAutobox => GetProperty<bool>("use_gear_autobox");
    public float GearSwitchTime => GetProperty<float>("gear_switch_time");
    public float ClutchStrength => GetProperty<float>("clutch_strength");
    public float FinalRatio => GetProperty<float>("final_ratio");

    public IReadOnlyList<GearPhysicsControl> ForwardGears =>
        GetProperty<IReadOnlyList<GearPhysicsControl>>("forward_gears") ?? [];

    public float Mass => GetProperty<float>("mass");
    public float DragCoefficient => GetProperty<float>("drag_coefficient");

    public Vector3D CenterOfMass =>
        GetProperty<Vector3D>("center_of_mass")!;

    public IReadOnlyList<Vector2D> SteeringCurve =>
        GetProperty<IReadOnlyList<Vector2D>>("steering_curve") ?? [];

    public bool UseSweepWheelCollision =>
        GetProperty<bool>("use_sweep_wheel_collision");

    public IReadOnlyList<WheelPhysicsControl> Wheels =>
        GetProperty<IReadOnlyList<WheelPhysicsControl>>("wheels") ?? [];

    public bool Equals(VehiclePhysicsControl other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(VehiclePhysicsControl other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<VehiclePhysicsControl: Mass={Mass}>";
}

public sealed class Vehicle : Actor
{
    public Vehicle(PyObject pythonObject) : base(pythonObject) { }
    public Vehicle() : base(PythonUtils.Create("Vehicle")) { }

    public BoundingBox BoundingBox => GetProperty<BoundingBox>("bounding_box")!;

    public void ApplyControl(VehicleControl control) =>
        Invoke("apply_control", control);

    public VehicleControl? Control =>
        Invoke<VehicleControl>("get_control");

    public void ApplyPhysicsControl(VehiclePhysicsControl physicsControl) =>
        Invoke("apply_physics_control", physicsControl);

    public VehiclePhysicsControl? PhysicsControl =>
        Invoke<VehiclePhysicsControl>("get_physics_control");

    public void SetAutopilot(bool enabled = true) =>
        Invoke("set_autopilot", enabled);

    public float SpeedLimit =>
        Invoke<float>("get_speed_limit");

    public TrafficLightState TrafficLightState =>
        Invoke<TrafficLightState>("get_traffic_light_state");

    public bool IsAtTrafficLight =>
        Invoke<bool>("is_at_traffic_light");

    public TrafficLight? TrafficLight =>
        Invoke<TrafficLight>("get_traffic_light");

    public VehicleLightState LightState
    {
        get => Invoke<VehicleLightState>("get_light_state");
        set => Invoke("set_light_state", value);
    }

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Vehicle: {Id}>";
}