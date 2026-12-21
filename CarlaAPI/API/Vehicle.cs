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

#if CARLA_VERSION_14_OR_GREATER
public enum VehicleFailureState
{
    None,
    Rollover,
    Engine,
    TirePuncture,
}
#endif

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

#if CARLA_VERSION_15_OR_GREATER
public sealed class VehicleAckermannControl : PythonObject
{
    public VehicleAckermannControl(PyObject pythonObject) : base(pythonObject) { }
    public VehicleAckermannControl(
            double steer = 0,
            double steerSpeed = 0,
            double speed = 0,
            double acceleration = 0,
            double jerk = 0) :
        base(Create("VehicleAckermannControl",
            steer,
            steerSpeed,
            speed,
            acceleration,
            jerk))
    { }
    public double steer =>
        GetProperty<double>("steer");
    public double steerSpeed =>
        GetProperty<double>("steer_speed");
    public double speed =>
        GetProperty<double>("speed");
    public double acceleration =>
        GetProperty<double>("acceleration");
    public double jerk =>
        GetProperty<double>("jerk");

    public bool Equals(VehicleAckermannControl other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(VehicleAckermannControl other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<VehicleAckermannControl: Speed={speed}>";
}

public sealed class AckermannControllerSettings : PythonObject
{
    public AckermannControllerSettings(PyObject pythonObject) : base(pythonObject) { }
    public AckermannControllerSettings(
            double speed_kp = 0,
            double speed_ki = 0,
            double speed_kd = 0,
            double accel_kp = 0,
            double accel_ki = 0,
            double accel_kd = 0) :
        base(Create("AckermannControllerSettings",
            speed_kp,
            speed_ki,
            speed_kd,
            accel_kp,
            accel_ki,
            accel_kd))
    { }
    public double SpeedKp =>
        GetProperty<double>("speed_kp");
    public double SpeedKi =>
        GetProperty<double>("speed_ki");
    public double SpeedKd =>
        GetProperty<double>("speed_kd");
    public double AccelKp =>
        GetProperty<double>("accel_kp");
    public double AccelKi =>
        GetProperty<double>("accel_ki");
    public double AccelKd =>
        GetProperty<double>("accel_kd");

    public bool Equals(AckermannControllerSettings other) =>
        Invoke<bool>("__eq__", other);

    public bool NotEquals(AckermannControllerSettings other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<AckermannControllerSettings>";
}
#endif


public sealed class Vehicle : Actor
{
    public Vehicle(PyObject pythonObject) : base(pythonObject) { }
    public Vehicle() : base(Create("Vehicle")) { }

#if CARLA_VERSION_15_OR_GREATER
#else
    public BoundingBox BoundingBox => GetProperty<BoundingBox>("bounding_box")!;
#endif

#if CARLA_VERSION_15_OR_GREATER
    public void ApplyAckermannControl(VehicleAckermannControl control) =>
        Invoke("apply_ackermann_control", control);
    public void ApplyAckermannControlerSettings(AckermannControllerSettings settings) =>
        Invoke("apply_ackermann_controller_settings", settings);
#endif

    public void ApplyControl(VehicleControl control) =>
        Invoke("apply_control", control);

    public VehicleControl? Control =>
        Invoke<VehicleControl>("get_control");

#if CARLA_VERSION_14_OR_GREATER
    public void GetFailureState() =>
        Invoke<VehicleFailureState>("get_failure_state");
#endif

#if CARLA_VERSION_15_OR_GREATER
    public AckermannControllerSettings GetAckermannControlerSettings() =>
        Invoke<AckermannControllerSettings>("get_ackermann_controller_settings");
#endif

    public void ApplyPhysicsControl(VehiclePhysicsControl physicsControl) =>
        Invoke("apply_physics_control", physicsControl);

    public VehiclePhysicsControl? PhysicsControl =>
        Invoke<VehiclePhysicsControl>("get_physics_control");

    public void SetAutopilot(bool enabled = true, int port = 8000) =>
        Invoke("set_autopilot", enabled, port);

    public double SpeedLimit =>
        Invoke<double>("get_speed_limit");

    public bool IsAtTrafficLight =>
        Invoke<bool>("is_at_traffic_light");

    public TrafficLight? TrafficLight =>
        Invoke<TrafficLight>("get_traffic_light");
    public TrafficLightState TrafficLightState =>
        Invoke<TrafficLightState>("get_traffic_light_state");

    public VehicleLightState LightState
    {
        get => Invoke<VehicleLightState>("get_light_state");
        set => Invoke("set_light_state", value);
    }

    public double GetWheelSteerAngle(VehicleWheelLocation wheelLocation) =>
        Invoke<double>("get_wheel_steer_angle", wheelLocation);
    public void SetWheelSteerDirection(VehicleWheelLocation wheelLocation, double angle) =>
        Invoke<double>("set_wheel_steer_direction", wheelLocation, angle);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Vehicle: {Id}>";
}