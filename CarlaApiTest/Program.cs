using Carla.Helpers;

namespace CarlaApiTest;

internal class Program
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    static Carla.API.World _world;
    static Carla.API.BlueprintLibrary _library;

    static async Task Main(string[] args)
    {
        Console.WriteLine("CARLA wrapper test");

        if (!TryToInitilize(out var client) || client == null)
            return;

        Console.WriteLine($"CARLA client is connected to {CARLA_IP}:{CARLA_PORT}");

        _world = client.World;
        Console.WriteLine($"\nThe map is '{_world.Map.Name}'");
        Console.WriteLine($"The cloudness is '{_world.Weather.Cloudiness}'");

        _library = _world.BlueprintLibrary;

        int cbId = 0;
        try
        {
            List<Carla.API.Actor> spawnedObjects = [];

            ListLibraryCars();
            ListLibraryWalkers();
            ListLibraryStaticObjects();

            ListEnvironmentObjects(10);
            ListBlueprintAttributes(_library.Vehicles[0]);

            using var ego = _world.EgoCar;
            if (ego != null)
            {
                ListEgoCarAttributes(ego);
                SpawnObjectsAroundEgoCar(ego, "barrel", 16, spawnedObjects);
            }

            Console.WriteLine("\nReceiving snapshots...");
            cbId = _world.OnTick(OnWorldTick);

            await Task.Delay(3000); // keep it if you spawned some objects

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
            _world.RemoveOnTick(cbId);

            _library.Dispose();
            _world.Dispose();
            client.Dispose();
        }
    }

    static bool TryToInitilize(out Carla.API.Client? client)
    {
        try
        {
            Carla.Runtime.Initialize(); // uses environment variable to initialize Python runtime and Carla's package

            client = new Carla.API.Client(CARLA_IP, CARLA_PORT);

            Console.WriteLine($"Using CARLA API v{client.ClientVersion}");  // a connection to Carla is established upon the first API call
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            client = null;
            return false;
        }

        return true;
    }

    static void OnWorldTick(Carla.API.WorldSnapshot snapshot)
    {
        Console.WriteLine(snapshot.Frame);
    }

    static void ListEnvironmentObjects(int maxCount)
    {
        var envObjs = _world.GetEnvironmentObjects(Carla.API.CityObjectLabel.Any).Take(maxCount);
        Console.WriteLine($"\nThe first {maxCount} environment objects:");
        foreach (var envObj in envObjs)
            Console.WriteLine($"{envObj.Name}, type = {envObj.Type}, id = {envObj.Id}");
    }

    static void ListBlueprintAttributes(Carla.API.ActorBlueprint blueprint)
    {
        Console.WriteLine($"\nBlueprint '{blueprint.Id}' attributes");
        foreach (var attr in blueprint)
            Console.WriteLine($"  {attr.Id} = '{attr}'");
    }

    static void ListEgoCarAttributes(Carla.API.Actor ego)
    {
        Console.WriteLine($"\nEGO car ID is {ego.Id} at {ego.Location}");
        foreach (var attr in ego.Attributes)
            Console.WriteLine($"  {attr.Key} = '{attr.Value}'");
    }

    static void SpawnObjectsAroundEgoCar(
        Carla.API.Actor ego,
        string objectName, 
        int count,
        List<Carla.API.Actor> spawnedObjects)
    {
        using var egoLocation = ego.Location;
        using var barrelBP = _library.StaticObjects.First(abp => abp.Id.EndsWith($".{objectName}"));

        for (int i = 0; i < count; i++)
        {
            var barrel = _world.TrySpawnActor(barrelBP, new Carla.API.Transform(
                new Carla.API.Location(
                    egoLocation.X + 8 * Math.Sin(Math.PI * 2 * i / count + 0.15),
                    egoLocation.Y + 8 * Math.Cos(Math.PI * 2 * i / count + 0.15),
                    0),
                new Carla.API.Rotation()
            ));

            if (barrel != null)
                spawnedObjects.Add(barrel);
        }

        Console.WriteLine($"\nSpawned {count} {objectName}s around the EGO car");
    }

    record class LibraryObjectInfo(string Name, string Id);
    record class CarInfo(string Brand, string Model, string Id) :
        LibraryObjectInfo($"{Brand} {Model}", Id);

    static void ListLibraryCars()
    {
        Console.WriteLine("\nCars (4 wheels):");
        var cars = _library.Cars.Select(car =>
        {
            var p = car.Id.Split('.');
            return new CarInfo(p[1].ToUpperFirst(), p[2].ToUpperFirst(), car.Id);
        }).ToArray();

        cars.Sort((a, b) => a.Brand.CompareTo(b.Brand));
        foreach (var car in cars)
            Console.WriteLine($"{car.Brand} {car.Model}".PadRight(30) + $"[{car.Id}]");
    }

    static void ListLibraryWalkers()
    {
        Console.WriteLine("\nWalkers:");
        var walkers = _library.Walkers.Select(walker =>
        {
            var p = walker.Id.Split('.');
            return new LibraryObjectInfo(p[2], walker.Id);
        }).ToArray();

        walkers.Sort((a, b) => a.Name.CompareTo(b.Name));
        foreach (var walker in walkers)
            Console.WriteLine(walker.Name.PadRight(30) + $"[{walker.Id}]");
    }

    static void ListLibraryStaticObjects()
    {
        Console.WriteLine("\nStatic objects:");
        var objects = _library.Filter("static.*")   // or use _library.StaticObjects
            .Where(so => so.Id.Contains(".prop."))
            .Select(so =>
            {
                var p = so.Id.Split('.');
                return new LibraryObjectInfo(p[2].ToUpperFirst(), so.Id);
            })
            .ToArray();

        objects.Sort((a, b) => a.Name.CompareTo(b.Name));
        foreach (var so in objects)
            Console.WriteLine(so.Name.PadRight(30) + $"[{so.Id}]");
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