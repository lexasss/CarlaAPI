using Python.Runtime;

namespace Carla.API.Commands;

public abstract class CommandBase : PythonObject
{
    public CommandBase(PyObject pythonObject) : base(pythonObject) { }
    public CommandBase(string name, params object[] args) : base(Create($"command.{name}", args)) { }
    public int ActorId => GetProperty<int>("actor_id");
}

public sealed class ApplyAngularImpulse : CommandBase
{
    public ApplyAngularImpulse(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyAngularImpulse(Actor actor, Vector3D impulse) :
        base("ApplyAngularImpulse", actor, impulse)
    { }
    public ApplyAngularImpulse(int actorId, Vector3D impulse) :
        base("ApplyAngularImpulse", actorId, impulse)
    { }
    public Vector3D Impulse => GetProperty<Vector3D>("impulse")!;
}

public sealed class ApplyForce : CommandBase
{
    public ApplyForce(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyForce(Actor actor, Vector3D force) :
        base("ApplyForce", actor, force)
    { }
    public ApplyForce(int actorId, Vector3D force) :
        base("ApplyForce", actorId, force)
    { }
    public Vector3D Force => GetProperty<Vector3D>("force")!;
}

public sealed class ApplyImpulse : CommandBase
{
    public ApplyImpulse(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyImpulse(Actor actor, Vector3D impulse) :
        base("ApplyImpulse", actor, impulse)
    { }
    public ApplyImpulse(int actorId, Vector3D impulse) :
        base("ApplyImpulse", actorId, impulse)
    { }
    public Vector3D Impulse => GetProperty<Vector3D>("impulse")!;
}

public sealed class ApplyTargetAngularVelocity : CommandBase
{
    public ApplyTargetAngularVelocity(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyTargetAngularVelocity(Actor actor, Vector3D angularVelocity) :
        base("ApplyTargetAngularVelocity", actor, angularVelocity)
    { }
    public ApplyTargetAngularVelocity(int actorId, Vector3D angularVelocity) :
        base("ApplyTargetAngularVelocity", actorId, angularVelocity)
    { }
    public Vector3D AngularVelocity => GetProperty<Vector3D>("angular_velocity")!;
}

public sealed class ApplyTargetVelocity : CommandBase
{
    public ApplyTargetVelocity(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyTargetVelocity(Actor actor, Vector3D velocity) :
        base("ApplyTargetVelocity", actor, velocity)
    { }
    public ApplyTargetVelocity(int actorId, Vector3D velocity) :
        base("ApplyTargetVelocity", actorId, velocity)
    { }
    public Vector3D Velocity => GetProperty<Vector3D>("velocity")!;
}

public sealed class ApplyTorque : CommandBase
{
    public ApplyTorque(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyTorque(Actor actor, Vector3D torque) :
        base("ApplyTorque", actor, torque)
    { }
    public ApplyTorque(int actorId, Vector3D torque) :
        base("ApplyTorque", actorId, torque)
    { }
    public Vector3D Torque => GetProperty<Vector3D>("torque")!;
}

public sealed class ApplyTransform : CommandBase
{
    public ApplyTransform(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyTransform(Actor actor, Transform transform) :
        base("ApplyTransform", actor, transform)
    { }
    public ApplyTransform(int actorId, Transform transform) :
        base("ApplyTransform", actorId, transform)
    { }
    public Transform Transform => GetProperty<Transform>("transform")!;
}

public sealed class ApplyVehicleControl : CommandBase
{
    public ApplyVehicleControl(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyVehicleControl(Actor actor, VehicleControl control) :
        base("ApplyVehicleControl", actor, control)
    { }
    public ApplyVehicleControl(int actorId, VehicleControl control) :
        base("ApplyVehicleControl", actorId, control)
    { }
    public Transform Control => GetProperty<Transform>("control")!;
}

public sealed class ApplyVehiclePhysicsControl : CommandBase
{
    public ApplyVehiclePhysicsControl(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyVehiclePhysicsControl(Actor actor, VehiclePhysicsControl control) :
        base("ApplyVehiclePhysicsControl", actor, control)
    { }
    public ApplyVehiclePhysicsControl(int actorId, VehiclePhysicsControl control) :
        base("ApplyVehiclePhysicsControl", actorId, control)
    { }
    public VehiclePhysicsControl Control => GetProperty<VehiclePhysicsControl>("control")!;
}

public sealed class ApplyWalkerControl : CommandBase
{
    public ApplyWalkerControl(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyWalkerControl(Actor actor, WalkerControl control) :
        base("ApplyWalkerControl", actor, control)
    { }
    public ApplyWalkerControl(int actorId, WalkerControl control) :
        base("ApplyWalkerControl", actorId, control)
    { }
    public WalkerControl Control => GetProperty<WalkerControl>("control")!;
}

public sealed class ApplyWalkerState : CommandBase
{
    public ApplyWalkerState(PyObject pythonObject) : base(pythonObject)
    { }
    public ApplyWalkerState(Actor actor, Transform transform, double speed) :
        base("ApplyWalkerState", actor, transform, speed)
    { }
    public ApplyWalkerState(int actorId, Transform transform, double speed) :
        base("ApplyWalkerState", actorId, transform, speed)
    { }
    public Transform Transform => GetProperty<Transform>("transform")!;
    public double Speed => GetProperty<double>("speed");
}

public sealed class DestroyActor : CommandBase
{
    public DestroyActor(PyObject pythonObject) : base(pythonObject)
    { }
    public DestroyActor(Actor actor) :
        base("DestroyActor", actor)
    { }
    public DestroyActor(int actorId) :
        base("DestroyActor", actorId)
    { }
}

public sealed class Response : CommandBase
{
    public Response(PyObject pythonObject) : base(pythonObject)
    { }
    public Response() : base("Response")
    { }
    public string? Error => GetProperty<string>("error");
}

public sealed class SetAutopilot : CommandBase
{
    public SetAutopilot(PyObject pythonObject) : base(pythonObject)
    { }
    public SetAutopilot(Actor actor, bool enabled, ushort port = 8000) :
        base("SetAutopilot", actor, enabled, port)
    { }
    public SetAutopilot(int actorId, bool enabled, ushort port = 8000) :
        base("SetAutopilot", actorId, enabled, port)
    { }
    public bool Enabled => GetProperty<bool>("enabled")!;
    public ushort Port => GetProperty<ushort>("port");
}

public sealed class SetEnableGravity : CommandBase
{
    public SetEnableGravity(PyObject pythonObject) : base(pythonObject)
    { }
    public SetEnableGravity(Actor actor, bool enabled) :
        base("SetEnableGravity", actor, enabled)
    { }
    public SetEnableGravity(int actorId, bool enabled) :
        base("SetEnableGravity", actorId, enabled)
    { }
    public bool Enabled => GetProperty<bool>("enabled")!;
}

public sealed class SetSimulatePhysics : CommandBase
{
    public SetSimulatePhysics(PyObject pythonObject) : base(pythonObject)
    { }
    public SetSimulatePhysics(Actor actor, bool enabled) :
        base("SetSimulatePhysics", actor, enabled)
    { }
    public SetSimulatePhysics(int actorId, bool enabled) :
        base("SetSimulatePhysics", actorId, enabled)
    { }
    public bool Enabled => GetProperty<bool>("enabled")!;
}

public sealed class SetVehicleLightState : CommandBase
{
    public SetVehicleLightState(PyObject pythonObject) : base(pythonObject)
    { }
    public SetVehicleLightState(Actor actor, VehicleLightState lightState) :
        base("SetVehicleLightState", actor, lightState)
    { }
    public SetVehicleLightState(int actorId, VehicleLightState lightState) :
        base("SetVehicleLightState", actorId, lightState)
    { }
    public VehicleLightState LightState => GetProperty<VehicleLightState>("light_state")!;
}

public sealed class ShowDebugTelemetry : CommandBase
{
    public ShowDebugTelemetry(PyObject pythonObject) : base(pythonObject)
    { }
    public ShowDebugTelemetry(Actor actor, bool enabled) :
        base("ShowDebugTelemetry", actor, enabled)
    { }
    public ShowDebugTelemetry(int actorId, bool enabled) :
        base("ShowDebugTelemetry", actorId, enabled)
    { }
    public bool Enabled => GetProperty<bool>("enabled")!;
}

public sealed class SpawnActor : CommandBase
{
    public SpawnActor(PyObject pythonObject) : base(pythonObject)
    { }
    public SpawnActor(ActorBlueprint blueprint, Transform transform) :
        base("SpawnActor", blueprint, transform)
    { }
    public SpawnActor(ActorBlueprint blueprint, Transform transform, Actor parent) :
        base("SpawnActor", blueprint, transform, parent)
    { }
    public SpawnActor(ActorBlueprint blueprint, Transform transform, int parentId) :
        base("SpawnActor", blueprint, transform, parentId)
    { }
    public int ParentId => GetProperty<int>("parent_id")!;
    public void Then(CommandBase command) =>
        Invoke("then", command);
}
