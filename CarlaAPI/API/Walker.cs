using Python.Runtime;

namespace Carla.API;

public sealed class Walker : Actor
{
    public Walker(PyObject pythonObject) : base(pythonObject) { }
    public Walker() : base(Create("Walker")) { }

    public BoundingBox BoundingBox => GetProperty<BoundingBox>("bounding_box")!;

    public void ApplyControl(WalkerControl control) =>
        Invoke("apply_control", control);

    public WalkerControl? Control =>
        Invoke<WalkerControl>("get_control");

    public WalkerBoneControlOut Bones => Invoke<WalkerBoneControlOut>("get_bones")!;

    public void SetBones(WalkerBoneControlIn bones) =>
        Invoke("set_bones", bones);

    public void BlendPose(double blendValue) =>
        Invoke("blend_pose", blendValue);

    public void HidePose() =>
        Invoke("hide_pose");

    public void ShowPose() =>
        Invoke("show_pose");

    public WalkerBoneControlOut? PoseFromAnimation =>
        Invoke<WalkerBoneControlOut>("get_pose_from_animation");

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<Walker: {Id}>";
}

public sealed class WalkerAIController : Actor
{
    public WalkerAIController(PyObject pythonObject) : base(pythonObject) { }
    public WalkerAIController() : base(Create("WalkerAIController")) { }

    public void Start() =>
        Invoke("start");

    public void Stop() =>
        Invoke("stop");

    public void GoToLocation(Location destination) =>
        Invoke("go_to_location", destination);

    public void SetMaxSpeed(double speed = 1.4f) =>
        Invoke("set_max_speed", speed);

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<WalkerAIController: {Id}>";
}
/*
public sealed class BoneTransformDataIn(PyObject pythonObject) : PythonObject(pythonObject)
{
    public string Name => GetProperty<string>("name") ?? string.Empty;
    public Transform Transform => GetProperty<Transform>("transform")!;

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<BoneTransformDataIn: {Name}>";
}
*/
public sealed class WalkerBoneControlIn : PythonObject
{
    public WalkerBoneControlIn(PyObject pythonObject) : base(pythonObject) { }
    public WalkerBoneControlIn(IReadOnlyList<(string, Transform)> bones) :
        base(Create("WalkerBoneControlIn", bones)) { }

    public IReadOnlyList<(string, Transform)> BoneTransforms =>
        GetProperty<IReadOnlyList<(string, Transform)>>("bone_transforms") ?? [];

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<WalkerBoneControlIn: {BoneTransforms.Count} bones>";
}

/*
name: bone name
world: transform in world coordinates
component: transform based on the pivot of the actor
relative: transform based on the bone parent. 
*/
public sealed class WalkerBoneControlOut : PythonObject
{
    public WalkerBoneControlOut(PyObject pythonObject) : base(pythonObject) { }
    public WalkerBoneControlOut() : base(Create("WalkerBoneControlOut")) { }

    public IReadOnlyList<(string, Transform, Transform, Transform)> BoneTransforms =>
        GetProperty<IReadOnlyList<(string, Transform, Transform, Transform)>>("bone_transforms") ?? [];

    public override string ToString() =>
        Invoke<string>("__str__") ?? $"<WalkerBoneControlOut: {BoneTransforms.Count} bones>";
}

public sealed class WalkerControl : PythonObject
{
    public WalkerControl(PyObject pythonObject) : base(pythonObject) { }
    public WalkerControl(Vector3D? direction = null, double speed = 0f, bool jump = false) :
        base(Create("Vector2D", direction, speed, jump)) { }

    public Vector3D Direction => GetProperty<Vector3D>("direction")!;
    public double Speed => GetProperty<double>("speed");
    public bool Jump => GetProperty<bool>("jump");

    public bool Equals(WalkerControl other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(WalkerControl other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<WalkerControl: Direction={Direction}, Speed={Speed}, Jump={Jump}>";
}