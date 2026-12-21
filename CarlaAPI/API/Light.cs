using Python.Runtime;

namespace Carla.API;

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
    public LightState(double intensity = 0f, Color? color = null, LightGroup group = LightGroup.None, bool active = false) :
        base(Create("LightState", intensity, color, group, active)) { }

    public double Intensity => GetProperty<double>("intensity");
    public Color Color => GetProperty<Color>("color")!;
    public LightGroup Group => GetProperty<LightGroup>("group");
    public bool Active => GetProperty<bool>("active");
}

public sealed class Light : PythonObject
{
    public Light(PyObject pythonObject) : base(pythonObject) { }
    public Light() : base(Create("Light")) { }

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

    public double Intensity
    {
        get => GetProperty<double>("intensity");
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

#if CARLA_VERSION_16_OR_GREATER
#else
public sealed class LightManager : PythonObject
{
    public LightManager(PyObject pythonObject) : base(pythonObject) { }
    public LightManager() : base(Create("LightManager")) { }

    // Methods
    public IReadOnlyList<bool> IsActive(IEnumerable<Light> lights) =>
        Invoke<IReadOnlyList<bool>>("is_active", lights) ?? [];

    public void TurnOff(IEnumerable<Light> lights) =>
        Invoke("turn_off", lights);

    public void TurnOn(IEnumerable<Light> lights) =>
        Invoke("turn_on", lights);

    // Getter methods
    public IReadOnlyList<Light> GetAllLights(LightGroup lightGroup = LightGroup.None) =>
        Invoke<IReadOnlyList<Light>>("get_all_lights", lightGroup) ?? [];

    public IReadOnlyList<Color> GetColor(IEnumerable<Light> lights) =>
        Invoke<IReadOnlyList<Color>>("get_color", lights) ?? [];

    public IReadOnlyList<double> GetIntensity(IEnumerable<Light> lights) =>
        Invoke<IReadOnlyList<double>>("get_intensity", lights) ?? [];

    public IReadOnlyList<LightGroup> GetLightGroup(IEnumerable<Light> lights) =>
        Invoke<IReadOnlyList<LightGroup>>("get_light_group", lights) ?? [];

    public IReadOnlyList<LightState> GetLightState(IEnumerable<Light> lights) =>
        Invoke<IReadOnlyList<LightState>>("get_light_state", lights) ?? [];

    public IReadOnlyList<Light> GetTurnedOffLights(LightGroup lightGroup) =>
        Invoke<IReadOnlyList<Light>>("get_turned_off_lights", lightGroup) ?? [];

    public IReadOnlyList<Light> GetTurnedOnLights(LightGroup lightGroup) =>
        Invoke<IReadOnlyList<Light>>("get_turned_on_lights", lightGroup) ?? [];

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
        double intensity) =>
        Invoke("set_intensity", lights, intensity);

    public void SetIntensities(
        IEnumerable<Light> lights,
        IEnumerable<double> intensities) =>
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
#endif