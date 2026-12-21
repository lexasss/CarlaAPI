using Carla.API;

namespace Carla.Extensions;

public static class ActorExtension
{
    extension(Actor actor)
    {
        public bool IsVehicle => actor is Vehicle;
        public bool IsWalker => actor is Walker;
        public bool IsWalkerAIController => actor is WalkerAIController;
        public bool IsSensor => actor is Sensor;
        public bool IsTrafficSign => actor is TrafficSign;

        public Vehicle? AsVehicle => actor is Vehicle ? (Vehicle)actor : null;
        public Walker? AsWalker => actor is Walker ? (Walker)actor : null;
        public WalkerAIController? AsWalkerAIController => actor is WalkerAIController ? (WalkerAIController)actor : null;
        public Sensor? AsSensor => actor is Sensor ? (Sensor)actor : null;
        public TrafficSign? AsTrafficSign => actor is TrafficSign ? (TrafficSign)actor : null;
    }
}
