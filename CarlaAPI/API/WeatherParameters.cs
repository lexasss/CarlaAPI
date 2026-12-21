using Python.Runtime;
using System.Reflection;

namespace Carla.API;

public sealed class WeatherParameters : PythonObject
{
    public WeatherParameters(PyObject pythonObject) : base(pythonObject) { }
    public WeatherParameters(
            double cloudiness = 0f,
            double precipitation = 0f,
            double precipitationDeposits = 0f,
            double windIntensity = 0f,
            double sunAzimuthAngle = 0f,
            double sunAltitudeAngle = 0f,
            double fogDensity = 0f,
            double fogDistance = 0f,
            double wetness = 0f,
            double fogFalloff = 0f,
            double scatteringIntensity = 0f,
            double mieScatteringScale = 0f,
            double rayleighScatteringScale = 0.0331f) : 
        base(Create("WeatherParameters",
            cloudiness,
            precipitation,
            precipitationDeposits,
            windIntensity,
            sunAzimuthAngle,
            sunAltitudeAngle,
            fogDensity,
            fogDistance,
            wetness,
            fogFalloff,
            scatteringIntensity,
            mieScatteringScale,
            rayleighScatteringScale))
    { }

    public static WeatherParameters ClearNoon { get; } = CreateStatic<WeatherParameters>("ClearNoon")!;
    public static WeatherParameters CloudyNoon { get; } = CreateStatic<WeatherParameters>("CloudyNoon")!;
    public static WeatherParameters WetNoon { get; } = CreateStatic<WeatherParameters>("WetNoon")!;
    public static WeatherParameters WetCloudyNoon { get; } = CreateStatic<WeatherParameters>("WetCloudyNoon")!;
    public static WeatherParameters SoftRainNoon { get; } = CreateStatic<WeatherParameters>("SoftRainNoon")!;
    public static WeatherParameters MidRainyNoon { get; } = CreateStatic<WeatherParameters>("MidRainyNoon")!;
    public static WeatherParameters HardRainNoon { get; } = CreateStatic<WeatherParameters>("HardRainNoon")!;
    public static WeatherParameters ClearSunset { get; } = CreateStatic<WeatherParameters>("ClearSunset")!;
    public static WeatherParameters CloudySunset { get; } = CreateStatic<WeatherParameters>("CloudySunset")!;
    public static WeatherParameters WetSunset { get; } = CreateStatic<WeatherParameters>("WetSunset")!;
    public static WeatherParameters WetCloudySunset { get; } = CreateStatic<WeatherParameters>("WetCloudySunset")!;
    public static WeatherParameters SoftRainSunset { get; } = CreateStatic<WeatherParameters>("SoftRainSunset")!;
    public static WeatherParameters MidRainSunset { get; } = CreateStatic<WeatherParameters>("MidRainSunset")!;
    public static WeatherParameters HardRainSunset { get; } = CreateStatic<WeatherParameters>("HardRainSunset")!;

    public double Cloudiness => GetProperty<double>("cloudiness");
    public double Precipitation => GetProperty<double>("precipitation");
    public double PrecipitationDeposits => GetProperty<double>("precipitation_deposits");
    public double WindIntensity => GetProperty<double>("wind_intensity");

    public double SunAzimuthAngle => GetProperty<double>("sun_azimuth_angle");
    public double SunAltitudeAngle => GetProperty<double>("sun_altitude_angle");

    public double FogDensity => GetProperty<double>("fog_density");
    public double FogDistance => GetProperty<double>("fog_distance");
    public double FogFalloff => GetProperty<double>("fog_falloff");

    public double Wetness => GetProperty<double>("wetness");
    public double ScatteringIntensity => GetProperty<double>("scattering_intensity");
    public double MieScatteringScale => GetProperty<double>("mie_scattering_scale");
    public double RayleighScatteringScale => GetProperty<double>("rayleigh_scattering_scale");

    public double DustStorm => GetProperty<double>("dust_storm");

    public bool Equals(WeatherParameters other) =>
        Invoke<bool>("__eq__", other);
    public bool NotEquals(WeatherParameters other) =>
        Invoke<bool>("__ne__", other);

    public override string ToString() =>
        Invoke<string>("__str__") ??
        $"<WeatherParameters: Cloudiness={Cloudiness}, Precipitation={Precipitation}, Wetness={Wetness}>";

    // New
    public static IReadOnlyDictionary<string, WeatherParameters> GetKnownPresets()
    {
        return typeof(WeatherParameters)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(p => p.CanRead && p.GetMethod is { IsStatic: true })
            .Where(p => p.SetMethod is null) // Get-only properties
            .Select(p => new KeyValuePair<string, WeatherParameters>(p.Name, (WeatherParameters)p.GetValue(null)!))
            .ToDictionary();
    }
}