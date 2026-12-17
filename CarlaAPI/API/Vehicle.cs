using Python.Runtime;

namespace Carla.API;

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
    All = 0xFFFF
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
            double tireFriction = 2f,
            double dampingRate = 0.25f,
            double maxSteerAngle = 70f,
            double radius = 30f,
            double maxBrakeTorque = 1500f,
            double maxHandbrakeTorque = 3000f,
            Vector3D? position = null) :
        base(Create("WheelPhysicsControl",
            tireFriction,
            dampingRate,
            maxSteerAngle,
            radius,
            maxBrakeTorque,
            maxHandbrakeTorque,
            position))
    { }

    public double TireFriction => GetProperty<double>("tire_friction");
    public double DampingRate => GetProperty<double>("damping_rate");
    public double MaxSteerAngle => GetProperty<double>("max_steer_angle");
    public double Radius => GetProperty<double>("radius");
    public double MaxBrakeTorque => GetProperty<double>("max_brake_torque");
    public double MaxHandbrakeTorque => GetProperty<double>("max_handbrake_torque");

    public Vector3D Position => GetProperty<Vector3D>("position")!;

    public double LongStiffValue => GetProperty<double>("long_stiff_value");
    public double LatStiffMaxLoad => GetProperty<double>("lat_stiff_max_load");
    public double LatStiffValue => GetProperty<double>("lat_stiff_value");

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
    public VehicleControl(
            double throttle = 0f, 
            double steer = 0f, 
            double brake = 0f, 
            bool handBrake = false, 
            bool reverse = false, 
            bool manualGearShift = false, 
            int gear = 0) : 
        base(Create("VehicleControl",
            throttle,
            steer,
            brake,
            handBrake,
            reverse,
            manualGearShift,
            gear))
    { }

    public double Throttle => GetProperty<double>("throttle");
    public double Steer => GetProperty<double>("steer");
    public double Brake => GetProperty<double>("brake");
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
            double maxRpm = 5000f,
            double moi = 1f,
            double dampingRateFullThrottle = 0.15f,
            double dampingRateZeroThrottleClutchEngaged = 2f,
            double dampingRateZeroThrottleClutchDisengaged = 0.35f,
            bool useGearAutobox = true,
            double gearSwitchTime = 0.5f,
            double clutchStrength = 10f,
            double finalRatio = 4f,
            IReadOnlyList<GearPhysicsControl>? forwardGears = null,
            double dragCoefficient = 0.3f,
            Vector3D? centerOfMass = null,
            Vector2D? steeringCurve = null,
            IReadOnlyList<WheelPhysicsControl>? wheels = null,
            bool useSweepWheelCollision = false,
            double mass = 1000f) :
        base(Create("VehiclePhysicsControl",
            torqueCurve,
            maxRpm,
            moi,
            dampingRateFullThrottle,
            dampingRateZeroThrottleClutchEngaged,
            dampingRateZeroThrottleClutchDisengaged,
            useGearAutobox,
            gearSwitchTime,
            clutchStrength,
            finalRatio,
            forwardGears,
            dragCoefficient,
            centerOfMass,
            steeringCurve,
            wheels,
            useSweepWheelCollision,
            mass))
    { }

    public IReadOnlyList<Vector2D> TorqueCurve => 
        GetProperty<IReadOnlyList<Vector2D>>("torque_curve") ?? [];

    public double MaxRpm => 
        GetProperty<double>("max_rpm");
    public double Moi => 
        GetProperty<double>("moi");

    public double DampingRateFullThrottle =>
        GetProperty<double>("damping_rate_full_throttle");

    public double DampingRateZeroThrottleClutchEngaged =>
        GetProperty<double>("damping_rate_zero_throttle_clutch_engaged");

    public double DampingRateZeroThrottleClutchDisengaged =>
        GetProperty<double>("damping_rate_zero_throttle_clutch_disengaged");

    public bool UseGearAutobox => GetProperty<bool>("use_gear_autobox");
    public double GearSwitchTime => GetProperty<double>("gear_switch_time");
    public double ClutchStrength => GetProperty<double>("clutch_strength");
    public double FinalRatio => GetProperty<double>("final_ratio");

    public IReadOnlyList<GearPhysicsControl> ForwardGears =>
        GetProperty<IReadOnlyList<GearPhysicsControl>>("forward_gears") ?? [];

    public double Mass => GetProperty<double>("mass");
    public double DragCoefficient => GetProperty<double>("drag_coefficient");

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
    public Vehicle() : base(Create("Vehicle")) { }

    public BoundingBox BoundingBox => GetProperty<BoundingBox>("bounding_box")!;

    public void ApplyControl(VehicleControl control) =>
        Invoke("apply_control", control);

    public VehicleControl? Control =>
        Invoke<VehicleControl>("get_control");

    public void ApplyPhysicsControl(VehiclePhysicsControl physicsControl) =>
        Invoke("apply_physics_control", physicsControl);

    public VehiclePhysicsControl? PhysicsControl =>
        Invoke<VehiclePhysicsControl>("get_physics_control");

    public void SetAutopilot(bool enabled = true, int port = 8000) =>
        Invoke("set_autopilot", enabled, port);

    public double SpeedLimit =>
        Invoke<double>("get_speed_limit");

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