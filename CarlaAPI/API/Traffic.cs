using Python.Runtime;

namespace Carla.API;

public enum TrafficLightState : byte
{
    Red,
    Yellow,
    Green,
    Off,
    Unknown
}

public class TrafficSign : Actor
{
    public TrafficSign(PyObject pythonObject) : base(pythonObject) { }
    public TrafficSign() : base(Create("TrafficSign")) { }

    public BoundingBox? TriggerVolume => GetProperty<BoundingBox>("trigger_volume");

    // New
    public TrafficLight? AsTrafficLight => this is TrafficLight ? (TrafficLight)this : null;
}

public sealed class TrafficLight : TrafficSign
{
    public TrafficLight(PyObject pythonObject) : base(pythonObject) { }
    public TrafficLight() : base(Create("TrafficLight")) { }
    
    public TrafficLightState State
    {
        get => GetProperty<TrafficLightState>("state");
        set => Invoke("set_state", value);
    }

    public double GreenTime
    {
        get => Invoke<double>("get_green_time");
        set => Invoke("set_green_time", value);
    }

    public double YellowTime
    {
        get => Invoke<double>("get_yellow_time");
        set => Invoke("set_yellow_time", value);
    }

    public double RedTime
    {
        get => Invoke<double>("get_red_time");
        set => Invoke("set_red_time", value);
    }

    public double ElapsedTime => Invoke<double>("get_elapsed_time");

    public int PoleIndex => Invoke<int>("get_pole_index");

    public bool IsFrozen => Invoke<bool>("is_frozen");

    public IReadOnlyList<TrafficLight> GroupTrafficLights =>
        Invoke<IReadOnlyList<TrafficLight>>("get_group_traffic_lights") ?? [];

    public void Freeze(bool freeze) =>
        Invoke("freeze", freeze);

    public void ResetGroup() =>
        Invoke("reset_group");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<TrafficLight: {Id}>";
}

#if CARLA_VERSION_14_OR_GREATER
public class RouteInstruction
{
    public const string Left = "Left";
    public const string Right = "Right";
    public const string Straight = "Straight";
}
#endif

public sealed class TrafficManager : PythonObject
{
    public TrafficManager(PyObject pythonObject) : base(pythonObject) { }
    public TrafficManager() : base(Create("TrafficManager")) { }

    // Methods
    public void AutoLaneChange(Actor actor, bool enable) =>
        Invoke("auto_lane_change", actor, enable);
#if CARLA_VERSION_14_OR_GREATER
#else
    public void AutoUpdateLights(Actor actor, bool doUpdate) =>
        Invoke("auto_update_lights", actor, doUpdate);
#endif
    public void CollisionDetection(Actor referenceActor, Actor otherActor, bool detectCollision) =>
        Invoke("collision_detection", referenceActor, otherActor, detectCollision);
    public void DistanceToLeadingVehicle(Actor actor, double distance) =>
        Invoke("distance_to_leading_vehicle", actor, distance);
    public void ForceLaneChange(Actor actor, bool direction) =>
        Invoke("force_lane_change", actor, direction);
#if CARLA_VERSION_14_OR_GREATER
    public void GlobalLaneOffset(double offset) =>
        Invoke("global_lane_offset", offset);
#endif
    public void GlobalPercentageSpeedDifference(double percentage) =>
        Invoke("global_percentage_speed_difference", percentage);
    public void IgnoreLightsPercentage(Actor actor, double percentage) =>
        Invoke("ignore_lights_percentage", actor, percentage);
    public void IgnoreSignsPercentage(Actor actor, double percentage) =>
        Invoke("ignore_signs_percentage", actor, percentage);
    public void IgnoreVehiclesPercentage(Actor actor, double percentage) =>
        Invoke("ignore_vehicles_percentage", actor, percentage);
    public void IgnoreWalkersPercentage(Actor actor, double percentage) =>
        Invoke("ignore_walkers_percentage", actor, percentage);
    public void KeepRightRulePercentage(Actor actor, double percentage) =>
        Invoke("keep_right_rule_percentage", actor, percentage);
#if CARLA_VERSION_14_OR_GREATER
    public void RandomLeftLanechangeRercentage(Actor actor, double percentage) =>
        Invoke("random_left_lanechange_percentage", actor, percentage);
    public void RandomRightLanechangeRercentage(Actor actor, double percentage) =>
        Invoke("random_right_lanechange_percentage", actor, percentage);
    public void UpdateVehicleLights(Actor actor, bool doUpdate) =>
        Invoke("update_vehicle_lights", actor, doUpdate);
    public void VehicleLaneOffset(Actor actor, double offset) =>
        Invoke("vehicle_lane_offset", actor, offset);
#endif
#if CARLA_VERSION_15_OR_GREATER
    public void ShutDown() =>
        Invoke("shut_down");
#endif
    public void VehiclePercentageSpeedDifference(Actor actor, double percentage) =>
        Invoke("vehicle_percentage_speed_difference", actor, percentage);

    // Getter
#if CARLA_VERSION_14_OR_GREATER
    // RouteInstruction as the first tuple value
    public IReadOnlyList<(string, Waypoint)> GetAllActions(Actor actor) => 
        Invoke<IReadOnlyList<(string, Waypoint)>>("get_all_actions");
    public (string, Waypoint) GetNextActions(Actor actor) => 
        Invoke<(string, Waypoint)>("get_next_action");
#endif
    public int Port => Invoke<int>("get_port");

    // Configuration methods
    public void SetBoundariesRespawnDormantVehicles(double lowerBound, double upperBound)
    {
        if (lowerBound > upperBound)
            throw new ArgumentException("Lower bound cannot be greater than upper bound.");
        if (lowerBound < 25.0f || upperBound > 100.0f)
            throw new ArgumentOutOfRangeException("Bounds must be greater than 25.0");

        Invoke("set_boundaries_respawn_dormant_vehicles", lowerBound, upperBound);
    }
#if CARLA_VERSION_14_OR_GREATER
    public void SetDesiredSpeed(Actor actor, double speed) => 
        Invoke("set_desired_speed", speed);
#endif
    public void SetGlobalDistanceToLeadingVehicle(double distance) =>
        Invoke("set_global_distance_to_leading_vehicle", distance);
    public void SetHybridPhysicsMode(bool enabled = false) =>
        Invoke("set_hybrid_physics_mode", enabled);
    public void SetHybridPhysicsRadius(double radius = 50.0f) =>
        Invoke("set_hybrid_physics_radius", radius);
    public void SetOsmMode(bool modeSwitch = true) =>
        Invoke("set_osm_mode", modeSwitch);
#if CARLA_VERSION_15_OR_GREATER
    // Pass list of values from RouteInstruction
    public void SetPath(Actor actor, IReadOnlyList<Location> path) =>
        Invoke("set_path", actor, path);
#endif
    public void SetRandomDeviceSeed(int value) =>
        Invoke("set_random_device_seed", value);
    public void SetRespawnDormantVehicles(bool modeSwitch = false) =>
        Invoke("set_respawn_dormant_vehicles", modeSwitch);
#if CARLA_VERSION_14_OR_GREATER
    // Pass list of values from RouteInstruction
    public void SetRoute(Actor actor, IReadOnlyList<string> path) =>
        Invoke("set_route", actor, path);
#endif
    public void SetSynchronousMode(bool modeSwitch = true) =>
        Invoke("set_synchronous_mode", modeSwitch);
}