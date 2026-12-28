using Carla.Extensions;

namespace CarlaApiTest;

internal class Program
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    static Carla.API.Client? _client;
    static Carla.API.World? _world;
    static Carla.API.BlueprintLibrary? _library;
    static Carla.API.Vehicle? _egoCar;
    static int _teslaId = 0;

    enum Lane { Same, Right, Left }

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
            Console.WriteLine($"CARLA client connecting to {CARLA_IP}:{CARLA_PORT}");

            ChooseMap(_client);

            _world = _client.World;
            _library = _world.BlueprintLibrary;

            ChooseWeather(_world);
            Console.WriteLine($"Cloudness is '{_world.Weather.Cloudiness}'");

            //ListLibraryCars();
            //ListLibraryWalkers();
            //ListLibraryStaticObjects();

            //ListEnvironmentObjects(10);
            //ListBlueprintAttributes(_library.Vehicles[0]);

            using var spectator = _world.Spectator;
            Console.WriteLine($"\nSpectator: ID = {spectator.Id}");

            _egoCar = _world.EgoCar?.AsVehicle;
            if (_egoCar != null)
            {
                Console.WriteLine($"EGO car: ID = {_egoCar.Id}");

                using var dummy = _world.GetActor(502);
                if (dummy != null)
                    Console.WriteLine($"{dummy.TypeId}: ID = {dummy.Id}");

                //ListEgoCarAttributes(ego);
                //SpawnStaticObjectsAroundEgoCar(ego, "barrel", 16, spawnedObjects);
                //SpawnStaticObjectInFrontOfEgoCar(ego, "barrel", spawnedObjectIds);

                var teslaBlueprint = _library.Cars.First(bp => bp.Id.Contains("tesla"));
                
                //SpawnInFrontOfEgoCar(_egoCar, teslaBlueprint, 20, spawnedObjectIds);
                Spawn(_egoCar, teslaBlueprint, Lane.Right, 10, spawnedObjectIds);

                _teslaId = spawnedObjectIds.LastOrDefault();
                EnableAutopilot(spawnedObjectIds);
            }

            Console.WriteLine("\nReceiving snapshots...");
            cbId = _world.OnTick(OnWorldTick);

            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey(true);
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
                    $"but the runtime was initilized with Python version '{Carla.Runtime.PythonVersion}'");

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

    static void ChooseMap(Carla.API.Client client)
    {
        int i = 1;
        var maps = client.Maps
            .Where(map => !map.EndsWith("_Opt"))
            .Select(map => map.Split('/').Last())
            .ToArray();

        Console.WriteLine("\nChoose a map:");
        foreach (var map in maps)
        {
            Console.WriteLine($"{i++}: {map}");
        }

        var key = Console.ReadKey(true);
        if (key.Key != ConsoleKey.Escape)
        {
            int id = key.KeyChar - '1';
            if (id >= 0 && id < maps.Length)
            {
                Console.Write($" -- Loading {maps[id]}... ");
                client.LoadWorld(maps[id]);
                Console.WriteLine("  done.");
            }
            else
            {
                Console.WriteLine($"\nInvalid map ID.");
            }
        }
    }

    static void ChooseWeather(Carla.API.World world)
    {
        int i = 1;
        Console.WriteLine("\nChoose weather:");
        var wps = Carla.API.WeatherParameters.GetKnownPresets();
        foreach (var wp in wps)
        {
            Console.WriteLine($"{i++}: {wp.Key}");
        }

        var key = Console.ReadKey(true);
        if (key.Key != ConsoleKey.Escape)
        {
            int id = key.KeyChar - '1';
            if (id >= 0 && id < wps.Count)
            {
                var wpName = wps.Keys.ToArray()[id];
                world.Weather = wps[wpName];
                Console.WriteLine($". Weather is sets to `{wpName}`");
            }
            else
            {
                Console.WriteLine("\nInvalid weather ID.");
            }
        }
    }

    static void OnWorldTick(Carla.API.WorldSnapshot snapshot)
    {
        //Console.WriteLine(snapshot.Frame);

        //var egoLoc = _egoCar.Transform.Location;
        //var egoRot = _egoCar.Transform.Rotation;
        //Console.WriteLine($" EGO: [{egoLoc.X:F2}, {egoLoc.Y:F2}] / [{egoRot.Pitch:F1}, {egoRot.Yaw:F1}, {egoRot.Roll:F1}]");

        var tesla = snapshot.Find(_teslaId);
        if (tesla != null && _egoCar != null)
        {
            //var teslaLoc = tesla.Transform.Location;
            //var teslaRot = tesla.Transform.Rotation;
            //Console.WriteLine($" TESLA: [{teslaLoc.X:F2}, {teslaLoc.Y:F2}] / [{teslaRot.Pitch:F1}, {teslaRot.Yaw:F1}, {teslaRot.Roll:F1}]");

            VehicleMonitor.CheckDistance(_egoCar.Transform, tesla.Transform);
        }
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
                    egoLocation.Y - 8 * Math.Cos(Math.PI * 2 * i / count + 0.15),
                    egoLocation.Z + 0.5),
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
        double distance,
        List<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_library);

        using var blueprint = _library.StaticObjects.First(abp => abp.Id.EndsWith($".{objectName}"));
        SpawnInFrontOfEgoCar(ego, blueprint, distance, spawnedObjectIds);
    }

    static void SpawnInFrontOfEgoCar(
        Carla.API.Actor ego,
        Carla.API.ActorBlueprint blueprint,
        double distance,
        List<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_client);
        ArgumentNullException.ThrowIfNull(_world);

        using var egoTransform = ego.Transform;

        var angle = Math.PI * (egoTransform.Rotation.Yaw + 90) / 180;
        var objTransform = new Carla.API.Transform(
            new Carla.API.Location(
                egoTransform.Location.X + distance * Math.Sin(angle),
                egoTransform.Location.Y - distance * Math.Cos(angle),
                egoTransform.Location.Z + 0.5),
            new Carla.API.Rotation(egoTransform.Rotation.Pitch, egoTransform.Rotation.Yaw, egoTransform.Rotation.Roll)
        );

        var cmdSpawn = new Carla.API.Commands.SpawnActor(blueprint, objTransform);
        var responses = _client.ApplyBatchSync([cmdSpawn]);

        var actorIds = HandleBatchResponses($"Spawning '{blueprint.Id}' in front of the EGO car", responses);
        spawnedObjectIds.AddRange(actorIds);
    }

    static void Spawn(
        Carla.API.Actor ego,
        Carla.API.ActorBlueprint blueprint,
        Lane lane,
        double distance,
        List<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_client);
        ArgumentNullException.ThrowIfNull(_world);

        using var egoTransform = ego.Transform;

        var waypoint = _world.Map.GetWaypoint(egoTransform.Location);
        if (waypoint != null)
        {
            Console.WriteLine($"Current waypoint lane: {waypoint.LaneId}");

            var waypoints = distance > 0
                ? waypoint.Next(distance)
                : waypoint.Previous(Math.Abs(distance));

            foreach (Carla.API.Waypoint wp in waypoints)
                Console.WriteLine($"Close waypoint lane: {wp.LaneId}");

            waypoint = waypoints.FirstOrDefault();

            if (lane == Lane.Right)
                waypoint = waypoint?.RightLane;
            else if (lane == Lane.Left)
                waypoint = waypoint?.LeftLane;
        }

        if (waypoint != null)
        {
            Console.WriteLine($"Spawning waypoint lane: {waypoint.LaneId}");

            var cmdSpawn = new Carla.API.Commands.SpawnActor(blueprint, waypoint.Transform);
            var responses = _client.ApplyBatchSync([cmdSpawn]);

            var actorIds = HandleBatchResponses($"Spawning '{blueprint.Id}' on the {lane} lane", responses);
            spawnedObjectIds.AddRange(actorIds);
        }
        else
        {
            Console.WriteLine($"No waypoint is available to spawn '{blueprint.Id}' on the {lane} lane");
        }
    }

    static void DestroyObjects(IEnumerable<int> spawnedObjectIds)
    {
        ArgumentNullException.ThrowIfNull(_client);
        ArgumentNullException.ThrowIfNull(_world);

        var commands = spawnedObjectIds
            .Select(id => _world.GetActor(id))
            .Where(actor => actor is not null)
            .Select(actor => new Carla.API.Commands.DestroyActor(actor!))
            .ToList();

        if (commands.Count > 0)
        {
            var responses = _client.ApplyBatchSync(commands);
            HandleBatchResponses("Destroying spawned objects", responses);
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

        List<Carla.API.Commands.CommandBase> commands = [];
        foreach (int id in spawnedObjectIds)
        {
            var actor = _world.GetActor(id)!;
            if (actor.IsVehicle)
                commands.Add(new Carla.API.Commands.SetAutopilot(actor, true));
        }

        if (commands.Count > 0)
        {
            var responses = _client.ApplyBatchSync(commands);
            HandleBatchResponses("Enabling autopilot", responses);
        }
    }

    static IEnumerable<int> HandleBatchResponses(
        string commandInfo,
        IEnumerable<Carla.API.Commands.Response> responses)
    {
        List<int> actorIds = [];
        Console.WriteLine($"\n{commandInfo}");
        foreach (var response in responses)
        {
            if (string.IsNullOrEmpty(response.Error))
            {
                actorIds.Add(response.ActorId);
                Console.WriteLine($"  [{response.ActorId}] OK");
            }
            else
            {
                Console.WriteLine($"  failed: {response.Error}");
            }
        }
        return actorIds;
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
