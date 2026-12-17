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

public sealed class TrafficManager : PythonObject
{
    public TrafficManager(PyObject pythonObject) : base(pythonObject) { }
    public TrafficManager() : base(Create("TrafficManager")) { }

    // Methods
    public void AutoLaneChange(Actor actor, bool enable) =>
        Invoke("auto_lane_change", actor, enable);

    public void AutoUpdateLights(Actor actor, bool doUpdate) =>
        Invoke("auto_update_lights", actor, doUpdate);

    public void CollisionDetection(Actor referenceActor, Actor otherActor, bool detectCollision) =>
        Invoke("collision_detection", referenceActor, otherActor, detectCollision);

    public void DistanceToLeadingVehicle(Actor actor, double distance) =>
        Invoke("distance_to_leading_vehicle", actor, distance);

    public void ForceLaneChange(Actor actor, bool direction) =>
        Invoke("force_lane_change", actor, direction);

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

    public void VehiclePercentageSpeedDifference(Actor actor, double percentage) =>
        Invoke("vehicle_percentage_speed_difference", actor, percentage);

    // Getter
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

    public void SetGlobalDistanceToLeadingVehicle(double distance) =>
        Invoke("set_global_distance_to_leading_vehicle", distance);

    public void SetHybridPhysicsMode(bool enabled = false) =>
        Invoke("set_hybrid_physics_mode", enabled);

    public void SetHybridPhysicsRadius(double radius = 50.0f) =>
        Invoke("set_hybrid_physics_radius", radius);

    public void SetOsmMode(bool modeSwitch = true) =>
        Invoke("set_osm_mode", modeSwitch);

    public void KeepRightRulePercentage(Actor actor, double percentage) =>
        Invoke("keep_right_rule_percentage", actor, percentage);

    public void SetRandomDeviceSeed(int value) =>
        Invoke("set_random_device_seed", value);

    public void SetRespawnDormantVehicles(bool modeSwitch = false) =>
        Invoke("set_respawn_dormant_vehicles", modeSwitch);

    public void SetSynchronousMode(bool modeSwitch = true) =>
        Invoke("set_synchronous_mode", modeSwitch);
}