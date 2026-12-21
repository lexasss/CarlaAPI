using Carla.API;

namespace Carla.Extensions;

public static class BlueprintLibraryExtension
{
    extension(BlueprintLibrary bpl)
    {
        public BlueprintLibrary StaticObjects =>
            bpl.Filter("static.*");
        public BlueprintLibrary Walkers =>
            bpl.Filter("walker.*");
        public BlueprintLibrary Vehicles =>
            bpl.Filter("vehicle.*");

        public IEnumerable<ActorBlueprint> Cars =>
            bpl.Filter("vehicle.*")
                .Where(v => v.FirstOrDefault(attr => attr.Id == "number_of_wheels")?.AsInt == 4);
        public IEnumerable<ActorBlueprint> NotCars =>
            bpl.Filter("vehicle.*")
                .Where(v => v.FirstOrDefault(attr => attr.Id == "number_of_wheels")?.AsInt != 4);
    }
}