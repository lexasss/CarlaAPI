using Carla.Helpers;

namespace CarlaApiTest;

internal class Program
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    static Carla.API.Client? _client;
    static Carla.API.World? _world;
    static Carla.API.BlueprintLibrary? _library;
    static int _egoCarId = 0;

    static async Task Main(string[] args)
    {
        Console.WriteLine("CARLA wrapper test");

        if (!TryToInitilize(out _client) || _client == null)
            return;

        int cbId = 0;
        List<Carla.API.Actor> spawnedObjects = [];
        List<int> spawnedObjectIds = [];

        try
        {
            _world = _client.World;

            Console.WriteLine($"CARLA client connected to {CARLA_IP}:{CARLA_PORT}");
            Console.WriteLine($"\nThe map is '{_world.Map.Name}'");
            Console.WriteLine($"The cloudness is '{_world.Weather.Cloudiness}'");

            _library = _world.BlueprintLibrary;

            ListLibraryCars();
            //ListLibraryWalkers();
            //ListLibraryStaticObjects();

            //ListEnvironmentObjects(10);
            //ListBlueprintAttributes(_library.Vehicles[0]);

            using var spectator = _world.Spectator;
            Console.WriteLine($"\nSpectator: ID = {spectator.Id}");

            using var ego = _world.EgoCar;
            if (ego != null)
            {
                _egoCarId = ego.Id;
                Console.WriteLine($"EGO car: ID = {_egoCarId}");

                using var dummy = _world.GetActor(502);
                if (dummy != null)
                    Console.WriteLine($"{dummy.TypeId}: ID = {dummy.Id}");

                //ListEgoCarAttributes(ego);
                //SpawnStaticObjectsAroundEgoCar(ego, "barrel", 16, spawnedObjects);
                //SpawnStaticObjectInFrontOfEgoCar(ego, "barrel", spawnedObjectIds);
                SpawnInFrontOfEgoCar(ego, 
                    _library.Cars.First(bp => bp.Id.Contains("tesla")), 
                    spawnedObjectIds);
                EnableAutopilot(spawnedObjectIds);
            }

            Console.WriteLine("\nReceiving snapshots...");
            cbId = _world.OnTick(OnWorldTick);

            await Task.Delay(10000); // keep it if you spawned some objects
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            if (cbId > 0)
                _world?.RemoveOnTick(cbId);

            foreach (var spawnedObject in spawnedObjects)
            {
                spawnedObject?.Destroy();
                spawnedObject?.Dispose();
            }

            if (_world != null)
                DestroyObjects(spawnedObjectIds);

            _library?.Dispose();
            _world?.Dispose();
            _client?.Dispose();
        }
    }

    static bool TryToInitilize(out Carla.API.Client? client)
    {
        try
        {
            Carla.Runtime.Initialize(); // uses environment variable to initialize Python runtime and Carla's package

            if (!Carla.Runtime.PythonVersion.StartsWith(Carla.Runtime.CarlaPythonVersion))  // does Python version match?
                throw new Exception(
                    $"Carla requires Python version '{Carla.Runtime.CarlaPythonVersion}', " +
                    "but the runtime was initilized with Python version '{Carla.Runtime.PythonVersion}'");

            client = new Carla.API.Client(CARLA_IP, CARLA_PORT);

            Console.WriteLine($"Using CARLA API `{Carla.Runtime.CarlaVersion}` (build {client.ClientVersion})");  // a connection to Carla is established upon the first API call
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
        //if (!_autopilotSet)
        //    SetAutopilotToAllSpawndVehicles(snapshot);

        string egoCarInfo = string.Empty;
        var egoCar = snapshot.Find(_egoCarId);
        if (egoCar != null)
        {
            var loc = egoCar.Transform.Location;
            var rot = egoCar.Transform.Rotation;
            egoCarInfo = $"ego car at [{loc.X:F2}, {loc.Y:F2}] rotated by [{rot.Pitch:F1}, {rot.Yaw:F1}, {rot.Roll:F1}]";
        }
        Console.WriteLine($"{snapshot.Frame} {egoCarInfo}");
    }

    static void ListEnvironmentObjects(int maxCount)
    {
        ArgumentNullException.ThrowIfNull(_world);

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

    static void SpawnStaticObjectsAroundEgoCar(
        Carla.API.Actor ego,
        string objectName, 
        int count,
        List<Carla.API.Actor> spawnedObjects)
    {
        ArgumentNullException.ThrowIfNull(_world);
        ArgumentNullException.ThrowIfNull(_library);

        using var egoLocation = ego.Location;
        using var blueprint = _library.StaticObjects.First(abp => abp.Id.EndsWith($".{objectName}"));

        for (int i = 0; i < count; i++)
        {
            var obj = _world.TrySpawnActor(blueprint, new Carla.API.Transform(
                new Carla.API.Location(
                    egoLocation.X + 8 * Math.Sin(Math.PI * 2 * i / count + 0.15),
                    egoLocation.Y + 8 * Math.Cos(Math.PI * 2 * i / count + 0.15),
                    0),
                new Carla.API.Rotation()
            ));

            if (obj != null)
                spawnedObjects.Add(obj);
        }

        Console.WriteLine($"\nSpawned {count} {objectName}s around the EGO car");
    }

    static void SpawnStaticObjectInFrontOfEgoCar(
        Carla.API.Actor ego,
        string objectName,
        List<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_library);

        using var blueprint = _library.StaticObjects.First(abp => abp.Id.EndsWith($".{objectName}"));
        SpawnInFrontOfEgoCar(ego, blueprint, spawnedObjectIds);
    }

    static void SpawnInFrontOfEgoCar(
        Carla.API.Actor ego,
        Carla.API.ActorBlueprint blueprint,
        List<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_client);

        using var egoTransform = ego.Transform;

        var angle = Math.PI * (egoTransform.Rotation.Yaw + 90) / 180;
        var objTransform = new Carla.API.Transform(
            new Carla.API.Location(
                egoTransform.Location.X + 10 * Math.Sin(angle),
                egoTransform.Location.Y + 10 * Math.Cos(angle),
                egoTransform.Location.Z + 0.5),
            new Carla.API.Rotation(egoTransform.Rotation.Pitch, egoTransform.Rotation.Yaw, egoTransform.Rotation.Roll)
        );

        var cmdSpawn = new Carla.API.Commands.SpawnActor(blueprint, objTransform);
        if (blueprint.Id.StartsWith("vehicle"))
        {
            //cmdSpawn.Then(new Carla.API.Commands.SetAutopilot(506, true));
            Task.Run(async() =>
            {
                await Task.Delay(500);
            });
        }

        var responses = _client.ApplyBatchSync([cmdSpawn]);

        Console.WriteLine($"\nSpawning '{blueprint.Id}' in front of the EGO car ...");
        foreach (var response in responses)
        {
            if (string.IsNullOrEmpty(response.Error))
            {
                spawnedObjectIds.Add(response.ActorId);
                Console.WriteLine($"  OK");
            }
            else
            {
                Console.WriteLine($"  failed: {response.Error}");
            }
        }
    }

    static void DestroyObjects(IEnumerable<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_client);
        ArgumentNullException.ThrowIfNull(_world);

        var actors = spawnedObjectIds
            .Select(id => _world.GetActor(id))
            .Where(actor => actor is not null)
            .Select(actor => new Carla.API.Commands.DestroyActor(actor!));
        var responses = _client.ApplyBatchSync(actors.ToList());

        Console.WriteLine($"\nDestroying objects in front of the EGO car ...");
        foreach (var response in responses)
        {
            if (string.IsNullOrEmpty(response.Error))
                Console.WriteLine($"\n  [{response.ActorId}] - OK");
            else
                Console.WriteLine($"\n  [{response.ActorId}] - failed: {response.Error}");
        }
    }

    record class LibraryObjectInfo(string Name, string Id);
    record class CarInfo(string Brand, string Model, string Id) :
        LibraryObjectInfo($"{Brand} {Model}", Id);

    static void ListLibraryCars()
    {
        ArgumentNullException.ThrowIfNull(_library);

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
        ArgumentNullException.ThrowIfNull(_library);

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
        ArgumentNullException.ThrowIfNull(_library);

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

    static void EnableAutopilot(IEnumerable<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_world);
        ArgumentNullException.ThrowIfNull(_client);

        List<Carla.API.Commands.CommandBase> cmds = [];
        foreach (int id in spawnedObjectIds)
        {
            var actor = _world.GetActor(id)!;
            if (actor.IsVehicle)
                cmds.Add(new Carla.API.Commands.SetAutopilot(actor, true));
        }
        var responses = _client.ApplyBatchSync(cmds);

        Console.WriteLine("\nEnabling autopilot");
        foreach (var response in responses)
        {
            if (!string.IsNullOrEmpty(response.Error))
                Console.WriteLine($"  failed: {response.Error}");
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