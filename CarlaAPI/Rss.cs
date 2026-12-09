using Python.Runtime;

namespace CarlaAPI;

public sealed class RssActorConstellationData : PythonObject
{
    public RssActorConstellationData(PyObject pythonObject) : base(pythonObject) { }
    public RssActorConstellationData() : base(PythonUtils.Create("RssActorConstellationData")) { }

    // Instance variables

    public PyObject EgoMatchObject
        => GetProperty<PyObject>("ego_match_object")!;

    public PyObject EgoRoute
        => GetProperty<PyObject>("ego_route")!;

    public RssEgoDynamicsOnRoute EgoDynamicsOnRoute
        => GetProperty<RssEgoDynamicsOnRoute>("ego_dynamics_on_route")!;

    public PyObject? OtherMatchObject
        => GetProperty<PyObject>("other_match_object");

    public Actor? OtherActor
        => GetProperty<Actor?>("other_actor");

    // Dunder methods

    public override string ToString()
        => Invoke<string>("__str__") ?? "<RssActorConstellationData>";
}


public sealed class RssActorConstellationResult : PythonObject
{
    public RssActorConstellationResult(PyObject pythonObject) : base(pythonObject) { }
    public RssActorConstellationResult() : base(PythonUtils.Create("RssActorConstellationResult")) { }

    // Instance variables

    public PyObject RssCalculationMode
        => GetProperty<PyObject>("rss_calculation_mode")!;

    public PyObject RestrictSpeedLimitMode
        => GetProperty<PyObject>("restrict_speed_limit_mode")!;

    public PyObject EgoVehicleDynamics
        => GetProperty<PyObject>("ego_vehicle_dynamics")!;

    public PyObject ActorObjectType
        => GetProperty<PyObject>("actor_object_type")!;

    public PyObject ActorDynamics
        => GetProperty<PyObject>("actor_dynamics")!;

    // Dunder methods

    public override string ToString()
        => Invoke<string>("__str__") ?? "<RssActorConstellationResult>";
}


public sealed class RssEgoDynamicsOnRoute : PythonObject
{
    public RssEgoDynamicsOnRoute(PyObject pythonObject) : base(pythonObject) { }
    public RssEgoDynamicsOnRoute() : base(PythonUtils.Create("RssEgoDynamicsOnRoute")) { }

    // Instance variables

    public PyObject EgoSpeed
        => GetProperty<PyObject>("ego_speed")!;

    public PyObject MinStoppingDistance
        => GetProperty<PyObject>("min_stopping_distance")!;

    public PyObject EgoCenter
        => GetProperty<PyObject>("ego_center")!;

    public PyObject EgoHeading
        => GetProperty<PyObject>("ego_heading")!;

    public bool EgoCenterWithinRoute
        => GetProperty<bool>("ego_center_within_route");

    public bool CrossingBorder
        => GetProperty<bool>("crossing_border");

    public PyObject RouteHeading
        => GetProperty<PyObject>("route_heading")!;

    public PyObject RouteNominalCenter
        => GetProperty<PyObject>("route_nominal_center")!;

    public PyObject HeadingDiff
        => GetProperty<PyObject>("heading_diff")!;

    public PyObject RouteSpeedLat
        => GetProperty<PyObject>("route_speed_lat")!;

    public PyObject RouteSpeedLon
        => GetProperty<PyObject>("route_speed_lon")!;

    public PyObject RouteAccelLat
        => GetProperty<PyObject>("route_accel_lat")!;

    public PyObject RouteAccelLon
        => GetProperty<PyObject>("route_accel_lon")!;

    public PyObject AvgRouteAccelLat
        => GetProperty<PyObject>("avg_route_accel_lat")!;

    public PyObject AvgRouteAccelLon
        => GetProperty<PyObject>("avg_route_accel_lon")!;

    // Dunder methods

    public override string ToString()
        => Invoke<string>("__str__") ?? "<RssEgoDynamicsOnRoute>";
}

public enum RssLogLevel : byte
{
    Trace,
    Debug,
    Info,
    Warn,
    Err,
    Critical,
    Off
}


public sealed class RssResponse : SensorData
{
    public RssResponse(PyObject pythonObject) : base(pythonObject) { }
    public RssResponse() : base(PythonUtils.Create("RssResponse")) { }

    // Instance variables

    public bool ResponseValid
        => GetProperty<bool>("response_valid");

    public PyObject ProperResponse
        => GetProperty<PyObject>("proper_response")!;

    public PyObject RssStateSnapshot
        => GetProperty<PyObject>("rss_state_snapshot")!;

    public RssEgoDynamicsOnRoute EgoDynamicsOnRoute
        => GetProperty<RssEgoDynamicsOnRoute>("ego_dynamics_on_route")!;

    public PyObject WorldModel
        => GetProperty<PyObject>("world_model")!;

    public PyObject SituationSnapshot
        => GetProperty<PyObject>("situation_snapshot")!;

    // Dunder methods

    public override string ToString()
        => Invoke<string>("__str__") ?? "<RssResponse>";
}


public sealed class RssRestrictor : PythonObject
{
    public RssRestrictor(PyObject pythonObject) : base(pythonObject) { }
    public RssRestrictor() : this(PythonUtils.Create("RssRestrictor")) { }

    // Methods

    public VehicleControl RestrictVehicleControl(
        VehicleControl vehicleControl,
        PyObject properResponse,
        RssEgoDynamicsOnRoute egoDynamicsOnRoute,
        VehiclePhysicsControl vehiclePhysics)
        => Invoke<VehicleControl>(
            "restrict_vehicle_control",
            vehicleControl,
            properResponse,
            egoDynamicsOnRoute,
            vehiclePhysics)!;

    // Setters

    public void SetLogLevel(RssLogLevel logLevel)
        => Invoke("set_log_level", logLevel);
}

public enum RssRoadBoundariesMode
{
    On,
    Off
}

public sealed class RssSensor : Sensor
{
    public RssSensor(PyObject pythonObject) : base(pythonObject) { }
    public RssSensor() : base(PythonUtils.Create("RssSensor")) { }

    // Instance variables

    public PyObject EgoVehicleDynamics
        => GetProperty<PyObject>("ego_vehicle_dynamics")!;

    public PyObject OtherVehicleDynamics
        => GetProperty<PyObject>("other_vehicle_dynamics")!;

    public PyObject PedestrianDynamics
        => GetProperty<PyObject>("pedestrian_dynamics")!;

    public RssRoadBoundariesMode RoadBoundariesMode
        => GetProperty<RssRoadBoundariesMode>("road_boundaries_mode");

    public IReadOnlyList<Transform> RoutingTargets
        => GetProperty<IReadOnlyList<Transform>>("routing_targets") ?? [];

    // Methods

    public void AppendRoutingTarget(Transform routingTarget)
        => Invoke("append_routing_target", routingTarget);

    public void DropRoute()
        => Invoke("drop_route");

    public void RegisterActorConstellationCallback(PyObject callback)
        => Invoke("register_actor_constellation_callback", callback);

    public void ResetRoutingTargets()
        => Invoke("reset_routing_targets");

    // Setters

    public void SetLogLevel(RssLogLevel logLevel)
        => Invoke("set_log_level", logLevel);

    public void SetMapLogLevel(RssLogLevel logLevel)
        => Invoke("set_map_log_level", logLevel);

    // Dunder methods

    public override string ToString()
        => Invoke<string>("__str__") ?? $"<RssSensor: {Id}>";
}
