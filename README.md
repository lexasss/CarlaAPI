# CARLA simulator Python API wrapper for C# .NET

The package wraps CARLA's Python classes listed below.
However, only a small fraction of them and their methods were tested and proved functioning correctly.

The package primarily supports CARLA version 0.9.13. Support for higher versions can be enabled with preprocessing directives: 
edit the `CarlaAPI` project file and uncomment all `<DefineConstants>CARLA_VERSION_XX_OR_GREATER</DefineConstants>` up to the version that must tbe supported.
Note that possibly not all new class members in versions higher than 0.9.13 are defined yet.

Also note that Carla's Python API is not available if no network is available on the machine running the code.

Python.NET Nuget package is the only dependency. It must be of version 3.0.5, as higher versions do not support Python 3.7 which is required for CARLA 0.9.13.

## Usage

The following code demosgtrates how to
- initialize Carla's runtime
- load a 'Town01' map
- set weather parameters
- spawn a car
- detect short distance between the ego car and the spawned car
- destroy the spawned car

```c#
using Carla.API;
using Carla.Extensions;

internal class CarlaApiUsageExample
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    static Vehicle? _egoCar = null;
    static int _teslaId = 0;

    public static async Task Run()
    {
        if (!TryToInitilize(out var client) || client == null)
            return;

        World? world = null;
        BlueprintLibrary? library = null;

        int cbId = 0;
        List<int> spawnedObjectIds = [];

        try
        {
            var maps = client.Maps
                .Where(map => !map.EndsWith("_Opt"))
                .Select(map => map.Split('/').Last())
                .ToArray();
            client.LoadWorld(maps.First());

            world = client.World;
            library = world.BlueprintLibrary;

            world.Weather = WeatherParameters.SoftRainNoon;

            _egoCar = world.EgoCar?.AsVehicle;
            if (_egoCar != null)
            {
                var teslaBlueprint = library.Cars.First(bp => bp.Id.Contains("tesla"));
                SpawnInFrontOfEgoCar(client, _egoCar, teslaBlueprint, 20, spawnedObjectIds);
                _teslaId = spawnedObjectIds.LastOrDefault();
                EnableAutopilot(client, world, _teslaId);
            }

            cbId = world.OnTick(OnWorldTick);

            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey(true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            if (world != null)
            {
                if (cbId > 0)
                    world.RemoveOnTick(cbId);

                DestroyObjects(client, world, spawnedObjectIds);
            }

            _egoCar?.Dispose();
            library?.Dispose();
            world?.Dispose();
            client?.Dispose();
        }
    }

    static bool TryToInitilize(out Client? client)
    {
        try
        {
            // Initializes Python runtime using CARLA_PYTHON_DLL environment variable
            // and Carla's package using CARLA_EGG environment variable.
            // If either of these variable are not defined, pass the corresponding path
            // as the Initialize method argument
            Carla.Runtime.Initialize();

            if (!Carla.Runtime.PythonVersion.StartsWith(Carla.Runtime.CarlaPythonVersion))  // does Python version match?
                throw new Exception(
                    $"Carla requires Python version '{Carla.Runtime.CarlaPythonVersion}', " +
                    "but the runtime was initilized with Python version '{Carla.Runtime.PythonVersion}'");

            client = new Client(CARLA_IP, CARLA_PORT);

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

    static void OnWorldTick(WorldSnapshot snapshot)
    {
        if (_egoCar == null)
            return;

        var tesla = snapshot.Find(_teslaId);
        if (tesla != null)
        {
            VehicleMonitor.CheckDistance(_egoCar, tesla.Transform);
        }
    }

    static void SpawnInFrontOfEgoCar(
        Client client,
        Actor ego,
        ActorBlueprint blueprint,
        double distance,
        List<int> spawnedObjectIds)
    {
        using var egoTransform = ego.Transform;

        var angle = Math.PI * (egoTransform.Rotation.Yaw + 90) / 180;
        var objTransform = new Transform(
            new Location(
                egoTransform.Location.X + distance * Math.Sin(angle),
                egoTransform.Location.Y - distance * Math.Cos(angle),
                egoTransform.Location.Z + 0.5),
            new Rotation(egoTransform.Rotation.Pitch, egoTransform.Rotation.Yaw, egoTransform.Rotation.Roll)
        );

        var cmdSpawn = new Carla.API.Commands.SpawnActor(blueprint, objTransform);
        var responses = client.ApplyBatchSync([cmdSpawn]);

        var actorIds = HandleBatchResponses($"Spawning '{blueprint.Id}' in front of the EGO car", responses);
        spawnedObjectIds.AddRange(actorIds);
    }

    static void DestroyObjects(Client client, World world, IEnumerable<int> spawnedObjectIds)
    {
        var commands = spawnedObjectIds
            .Select(id => world.GetActor(id))
            .Where(actor => actor is not null)
            .Select(actor => new Carla.API.Commands.DestroyActor(actor!))
            .ToList();

        if (commands.Count > 0)
        {
            var responses = client.ApplyBatchSync(commands);
            HandleBatchResponses("Destroying spawned objects", responses);
        }
    }

    static void EnableAutopilot(Client client, World world, int id)
    {
        List<Carla.API.Commands.CommandBase> commands = [];

        var actor = world.GetActor(id);
        if (actor?.IsVehicle == true)
            commands.Add(new Carla.API.Commands.SetAutopilot(actor, true));

        if (commands.Count > 0)
        {
            var responses = client.ApplyBatchSync(commands);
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
```

The short distance detector may be implemented as follow:

```c#
internal static class VehicleMonitor
{
    public static void CheckDistance(Carla.API.Vehicle ego, Carla.API.Transform tesla)
    {
        var area = CreateFrontVehicleSensorArea(_warningDistance);
        bool isInsideArea = area.Contains(tesla.Location, ego.Transform);

        if (isInsideArea)
        {
            if (!_isWarningVisible)
            {
                Console.WriteLine("WARNING! Tesla ahead!");
                _isWarningVisible = true;
                _warningDistance += _distanceHisteresis;
            }
        }
        else
        {
            if (_isWarningVisible)
            {
                Console.WriteLine("Good! Drive safely.");
                _isWarningVisible = false;
                _warningDistance -= _distanceHisteresis;
            }
        }
    }

    public static Carla.API.BoundingBox CreateFrontVehicleSensorArea(double length)
    {
        var extForward = length / 2;
        return new Carla.API.BoundingBox(
            new Carla.API.Location(extForward, 0, 0),
            new Carla.API.Vector3D(extForward, 2, 2));
    }

    static double _distanceHisteresis = 1;
    static double _warningDistance = 15;
    static bool _isWarningVisible = false;
}
```

## Core classes

- Actor
- ActorAttribute
- ActorBlueprint
- ActorList
- ActorSnapshot
- ActorState
- BlueprintLibrary
- BoundingBox
- Client
- CollisionEvent
- Color
- DVSEvent
- DVSEventArray
- DebugHelper
- EnvironmentObject
- FloatColor
- GearPhysicsControl
- GeoLocation
- GnssMeasurement
- IMUMeasurement
- Image
- Junction
- LabelledPoint
- Landmark
- LaneInvasionEvent
- LaneMarking
- LidarDetection
- LidarMeasurement
- Light
- LightManager
- LightState
- Location
- Map
- ObstacleDetectionEvent
- OpendriveGenerationParameters
- OpticalFlowImage
- OpticalFlowPixel
- Osm2Odr
- Osm2OdrSettings
- RadarDetection
- RadarMeasurement
- Rotation
- SemanticLidarDetection
- SemanticLidarMeasurement
- Sensor
- SensorData
- TextureColor
- TextureFloatColor
- Timestamp
- TrafficLight
- TrafficManager
- TrafficSign
- Transform
- Vector2D
- Vector3D
- Vehicle
- VehicleControl
- VehiclePhysicsControl
- Walker
- WalkerAIController
- WalkerBoneControlIn
- WalkerBoneControlOut
- WalkerControl
- Waypoint
- WeatherParameters
- WheelPhysicsControl
- World
- WorldSettings
- WorldSnapshot

0.9.15
- AckermannControllerSettings
- VehicleAckermannControl

## Command classes

- ApplyAngularImpulse
- ApplyForce
- ApplyImpulse
- ApplyTargetAngularVelocity
- ApplyTargetVelocity
- ApplyTorque
- ApplyTransform
- ApplyVehicleControl
- ApplyVehiclePhysicsControl
- ApplyWalkerControl
- ApplyWalkerState
- DestroyActor
- Response
- SetAutopilot
- SetEnableGravity
- SetSimulatePhysics
- SetVehicleLightState
- ShowDebugTelemetry
- SpawnActor

## Enums

- ActorAttributeType
- AttachmentType
- CityObjectLabel
- ColorConverter
- LandmarkOrientation
- LandmarkType
- LaneChange
- LaneMarkingColor
- LaneMarkingType
- LaneType
- LightGroup
- MapLayer
- MaterialParameter
- TrafficLightState
- VehicleDoor
- VehicleLightState
- VehicleWheelLocation

0.9.14
- GBufferTextureID
- VehicleFailureState

0.9.15
- ActorState

## Other notes

There are few classes existing in the Python library v0.9.13 but not visible in API docs. These were not wrapped in this package either.

- ClientSideSensor
- DReyeVREvent
- FakeImage
- LaneInvasionSensor
- ServerSideSensor
