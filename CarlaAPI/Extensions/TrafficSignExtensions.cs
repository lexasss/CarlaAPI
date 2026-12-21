using Carla.API;

namespace Carla.Extensions;

public static class TrafficSignExtensions
{
    extension(TrafficSign ts)
    {
        public bool IsTrafficLight => ts is TrafficLight;

        public TrafficLight? AsTrafficLight => ts is TrafficLight ? (TrafficLight)ts : null;
    }
}
