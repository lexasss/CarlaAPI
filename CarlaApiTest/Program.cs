using Carla.Helpers;

namespace CarlaApiTest;

internal class Program
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    static async Task Main(string[] args)
    {
        Console.WriteLine("CARLA wrapper test");

        Carla.API.Client client;
        try
        {
            Carla.Runtime.Initialize();

            client = new Carla.API.Client(CARLA_IP, CARLA_PORT);

            Console.WriteLine($"Using CARLA API v{client.ClientVersion}");
        }
        catch
        {
            return;
        }

        using var world = client.World;
        using var library = world.BlueprintLibrary;

        int cbId = 0;
        try
        {
            //cbId = world.OnTick(snapshot => { Console.WriteLine(snapshot.Frame); });

            /*/ List some environment objects
            var envObjs = world.GetEnvironmentObjects(Carla.API.CityObjectLabel.Any).Take(10);
            foreach (var envObj in envObjs)
                Console.WriteLine($"{envObj.Name}");
            //*/

            Console.WriteLine($"CARLA client is connected to {CARLA_IP}:{CARLA_PORT}");
            Console.WriteLine($"The map is '{world.Map.Name}'");

            using var spectator = world.Spectator;
            Console.WriteLine(spectator == null 
                ? "Found no spectator"
                : $"Spectator ID is {spectator.Id} at {spectator.Location}");

            /*/ Actor Blueprint Attributes
            foreach (var vehicle in bpl.Vehicles.Take(5))
            {
                Console.WriteLine($"Blueprint '{vehicle.Id}'");
                foreach (var attr in vehicle)
                    Console.WriteLine($"  {attr.Id} = '{attr}'");
            }*/

            List<Carla.API.Actor> spawnedObjects = [];

            using var ego = world.EgoCar;
            /*for (int i = 3; i < 20; i++)
            {
                using var actor = world.GetActor(i);
                if (actor != null)
                    Console.WriteLine($"Actor {actor.Id} is {actor.TypeId} at {actor.Location}");
            }*/

            if (ego != null)
            {
                var egoLocation = ego.Location;
                Console.WriteLine($"EGO car ID is {ego.Id} at {egoLocation}");

                foreach (var attr in ego!.Attributes)
                    Console.WriteLine($"  {attr.Key} = '{attr.Value}'");

                // Spawn barrels
                var barrelBP = library.StaticObjects.First(abp => abp.Id.EndsWith(".barrel"));
                for (int i = 0; i < 16; i++)
                {
                    var barrel = world.TrySpawnActor(barrelBP, new Carla.API.Transform(
                        new Carla.API.Location(
                            egoLocation.X + 8 * Math.Sin(Math.PI * 2 * i / 16 + 0.15), 
                            egoLocation.Y + 8 * Math.Cos(Math.PI * 2 * i / 16 + 0.15),
                            0),
                        new Carla.API.Rotation()
                    ));
                    if (barrel != null)
                        spawnedObjects.Add(barrel);
                }
                //*/
            }

            /*/ List all vehicles
            Console.WriteLine("\nCars (4 wheels):");
            var cars = library.Cars;
            foreach (var car in cars)
            {
                var p = car.Id.Split('.');
                Console.WriteLine($"{p[1].ToUpperFirst()} {p[2].ToUpperFirst()} ({car.Id})");
            }//*/

            /*/ List all walkers
            Console.WriteLine("\nWalkers:");
            var walkers = bpl.Filter("walker.*").Select(walker =>
            {
                var p = walker.Id.Split('.');
                return p[2];
            }).ToArray();
            walkers.Sort();
            foreach (var walker in walkers)
                Console.WriteLine($"{walker} ({walker.Id})");
            //*/

            /*/ List all static objects
            Console.WriteLine("\nStatic objects:");
            var objects = bpl.Filter("static.*");
            foreach (var obj in objects)
            {
                var p = obj.Id.Split('.');
                if (p[1].Equals("prop"))
                    Console.WriteLine($"{p[2].ToUpperFirst()} ({obj.Id})");
            }//*/
            
            Console.WriteLine();
            Console.WriteLine($"The cloudness is '{world.Weather.Cloudiness}'");

            world.WaitForTick(10);
            await Task.Delay(10000);

            foreach (var spawnedObject in spawnedObjects)
            {
                spawnedObject?.Destroy();
                spawnedObject?.Dispose();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            //world.RemoveOnTick(cbId);
        }
    }
}

public static class StringExtensions
{
    public static string ToUpperFirst(this string input) =>
        input switch
        {
            null => throw new ArgumentNullException(nameof(input)),
            "" => throw new ArgumentException($"{nameof(input)} cannot be empty", nameof(input)),
            _ => string.Concat(input[0].ToString().ToUpper(), input.AsSpan(1))
        };
}