using Python.Runtime;

namespace CarlaAPI;

public sealed class WeatherParameters : PythonObject
{
    public WeatherParameters(PyObject pythonObject) : base(pythonObject) { }
    public WeatherParameters(
        float cloudiness = 0f,
        float precipitation = 0f,
        float precipitationDeposits = 0f,
        float windIntensity = 0f,
        float sunAzimuthAngle = 0f,
        float sunAltitudeAngle = 0f,
        float fogDensity = 0f,
        float fogDistance = 0f,
        float wetness = 0f,
        float fogFalloff = 0f,
        float scatteringIntensity = 0f,
        float mieScatteringScale = 0f,
        float rayleighScatteringScale = 0.0331f) : 
        base(PythonUtils.Create("WeatherParameters",
            new PyFloat(cloudiness),
            new PyFloat(precipitation),
            new PyFloat(precipitationDeposits),
            new PyFloat(windIntensity),
            new PyFloat(sunAzimuthAngle),
            new PyFloat(sunAltitudeAngle),
            new PyFloat(fogDensity),
            new PyFloat(fogDistance),
            new PyFloat(wetness),
            new PyFloat(fogFalloff),
            new PyFloat(scatteringIntensity),
            new PyFloat(mieScatteringScale),
            new PyFloat(rayleighScatteringScale)))
    { }

    public static WeatherParameters ClearNoon { get; } = PythonUtils.CreateStatic<WeatherParameters>("ClearNoon")!;
    public static WeatherParameters CloudyNoon { get; } = PythonUtils.CreateStatic<WeatherParameters>("CloudyNoon")!;
    public static WeatherParameters WetNoon { get; } = PythonUtils.CreateStatic<WeatherParameters>("WetNoon")!;
    public static WeatherParameters WetCloudyNoon { get; } = PythonUtils.CreateStatic<WeatherParameters>("WetCloudyNoon")!;
    public static WeatherParameters SoftRainNoon { get; } = PythonUtils.CreateStatic<WeatherParameters>("SoftRainNoon")!;
    public static WeatherParameters MidRainyNoon { get; } = PythonUtils.CreateStatic<WeatherParameters>("MidRainyNoon")!;
    public static WeatherParameters HardRainNoon { get; } = PythonUtils.CreateStatic<WeatherParameters>("HardRainNoon")!;
    public static WeatherParameters ClearSunset { get; } = PythonUtils.CreateStatic<WeatherParameters>("ClearSunset")!;
    public static WeatherParameters CloudySunset { get; } = PythonUtils.CreateStatic<WeatherParameters>("CloudySunset")!;
    public static WeatherParameters WetSunset { get; } = PythonUtils.CreateStatic<WeatherParameters>("WetSunset")!;
    public static WeatherParameters WetCloudySunset { get; } = PythonUtils.CreateStatic<WeatherParameters>("WetCloudySunset")!;
    public static WeatherParameters SoftRainSunset { get; } = PythonUtils.CreateStatic<WeatherParameters>("SoftRainSunset")!;
    public static WeatherParameters MidRainSunset { get; } = PythonUtils.CreateStatic<WeatherParameters>("MidRainSunset")!;
    public static WeatherParameters HardRainSunset { get; } = PythonUtils.CreateStatic<WeatherParameters>("HardRainSunset")!;

    public float Cloudiness => GetProperty<float>("cloudiness");
    public float Precipitation => GetProperty<float>("precipitation");
    public float PrecipitationDeposits => GetProperty<float>("precipitation_deposits");
    public float WindIntensity => GetProperty<float>("wind_intensity");

    public float SunAzimuthAngle => GetProperty<float>("sun_azimuth_angle");
    public float SunAltitudeAngle => GetProperty<float>("sun_altitude_angle");

    public float FogDensity => GetProperty<float>("fog_density");
    public float FogDistance => GetProperty<float>("fog_distance");
    public float FogFalloff => GetProperty<float>("fog_falloff");

    public float Wetness => GetProperty<float>("wetness");
    public float ScatteringIntensity => GetProperty<float>("scattering_intensity");
    public float MieScatteringScale => GetProperty<float>("mie_scattering_scale");
    public float RayleighScatteringScale => GetProperty<float>("rayleigh_scattering_scale");

    public float DustStorm => GetProperty<float>("dust_storm");

    public bool Equals(WeatherParameters other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(WeatherParameters other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<WeatherParameters: Cloudiness={Cloudiness}, Precipitation={Precipitation}, Wetness={Wetness}>";
}