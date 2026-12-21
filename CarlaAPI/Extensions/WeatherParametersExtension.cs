using Carla.API;
using System.Reflection;

namespace Carla.Extensions;

public static class WeatherParametersExtension
{
    extension(WeatherParameters wp)
    {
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
}
