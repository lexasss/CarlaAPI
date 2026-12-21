using Carla.API;

namespace Carla.Extensions;

public static class WorldExtension
{
    extension(World world)
    {
        public Actor? EgoCar
        {
            get
            {
                var actor501 = world.GetActor(501);
                if (actor501 != null && actor501.TypeId == "vehicle.dreyevr.egovehicle")
                    return actor501;

                var allActors = world.GetActors(Enumerable.Range(0, 1000));
                var ego = allActors.FirstOrDefault(actor => actor.TypeId == "vehicle.dreyevr.egovehicle");
                return ego;
            }
        }
    }
}
