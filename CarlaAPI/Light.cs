using Python.Runtime;

namespace CarlaAPI;

public enum LightGroup
{
    None,
    Vehicle,
    Street,
    Building,
    Other,
}

public sealed class LightState : PythonObject
{
    public LightState(PyObject pythonObject) : base(pythonObject) { }
    public LightState(float intensity = 0f, Color? color = null, LightGroup group = LightGroup.None, bool active = false) :
        base(PythonUtils.Create("LightState",
            new PyFloat(intensity),
            (color ?? new Color()).PythonObj,
            new PyInt((int)group),
            new PyInt(active ? 1 : 0)))
    { }

    public float Intensity => GetProperty<float>("intensity");
    public Color Color => GetProperty<Color>("color")!;
    public LightGroup Group => GetProperty<LightGroup>("group");
    public bool Active => GetProperty<bool>("active");
}

public sealed class Light : PythonObject
{
    public Light(PyObject pythonObject) : base(pythonObject) { }
    public Light() : base(PythonUtils.Create("Light")) { }

    // Instance variables
    public int Id => GetProperty<int>("id");
    public bool IsOn => GetProperty<bool>("is_on");
    public Location Location => GetProperty<Location>("location")!;

    // Getter / setter pairs
    public Color Color
    {
        get => GetProperty<Color>("color")!;
        set => Invoke("set_color", value);
    }

    public float Intensity
    {
        get => GetProperty<float>("intensity");
        set => Invoke("set_intensity", value);
    }

    public LightGroup LightGroup
    {
        get => GetProperty<LightGroup>("light_group");
        set => Invoke("set_light_group", value);
    }

    public LightState LightState
    {
        get => GetProperty<LightState>("light_state")!;
        set => Invoke("set_light_state", value);
    }

    // Methods
    public void TurnOff() =>
        Invoke("turn_off");

    public void TurnOn() =>
        Invoke("turn_on");
}

public sealed class LightManager : PythonObject
{
    public LightManager(PyObject pythonObject) : base(pythonObject) { }
    public LightManager() : base(PythonUtils.Create("LightManager")) { }

    // Methods
    public List<bool> IsActive(IEnumerable<Light> lights) =>
        Invoke<List<bool>>("is_active", lights) ?? [];

    public void TurnOff(IEnumerable<Light> lights) =>
        Invoke("turn_off", lights);

    public void TurnOn(IEnumerable<Light> lights) =>
        Invoke("turn_on", lights);

    // Getter methods
    public List<Light> GetAllLights(LightGroup lightGroup = LightGroup.None) =>
        Invoke<List<Light>>("get_all_lights", lightGroup) ?? [];

    public List<Color> GetColor(IEnumerable<Light> lights) =>
        Invoke<List<Color>>("get_color", lights) ?? [];

    public List<float> GetIntensity(IEnumerable<Light> lights) =>
        Invoke<List<float>>("get_intensity", lights) ?? [];

    public List<LightGroup> GetLightGroup(IEnumerable<Light> lights) =>
        Invoke<List<LightGroup>>("get_light_group", lights) ?? [];

    public List<LightState> GetLightState(IEnumerable<Light> lights) =>
        Invoke<List<LightState>>("get_light_state", lights) ?? [];

    public List<Light> GetTurnedOffLights(LightGroup lightGroup) =>
        Invoke<List<Light>>("get_turned_off_lights", lightGroup) ?? [];

    public List<Light> GetTurnedOnLights(LightGroup lightGroup) =>
        Invoke<List<Light>>("get_turned_on_lights", lightGroup) ?? [];

    // Setter methods
    public void SetActive(
        IEnumerable<Light> lights,
        IEnumerable<bool> active) =>
        Invoke("set_active", lights, active);

    public void SetColor(
        IEnumerable<Light> lights,
        Color color) =>
        Invoke("set_color", lights, color);

    public void SetColors(
        IEnumerable<Light> lights,
        IEnumerable<Color> colors) =>
        Invoke("set_colors", lights, colors);

    public void SetIntensity(
        IEnumerable<Light> lights,
        float intensity) =>
        Invoke("set_intensity", lights, intensity);

    public void SetIntensities(
        IEnumerable<Light> lights,
        IEnumerable<float> intensities) =>
        Invoke("set_intensities", lights, intensities);

    public void SetLightGroup(
        IEnumerable<Light> lights,
        LightGroup lightGroup) =>
        Invoke("set_light_group", lights, lightGroup);

    public void SetLightGroups(
        IEnumerable<Light> lights,
        IEnumerable<LightGroup> lightGroups) =>
        Invoke("set_light_groups", lights, lightGroups);

    public void SetLightState(
        IEnumerable<Light> lights,
        LightState lightState) =>
        Invoke("set_light_state", lights, lightState);

    public void SetLightStates(
        IEnumerable<Light> lights,
        IEnumerable<LightState> lightStates) =>
        Invoke("set_light_states", lights, lightStates);
}