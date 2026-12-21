# CARLA simulator Python API wrapper for C# .NET

The library wraps the classes listed belows, but only little fraction of them and their methods were tested proved functioning corectly.

Current supported CARLA version is 0.9.13. Support for higher versions is planned using preprocessing directives.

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

## Other notes

There are few classes existing in the Python library but not visible in API docs. These were not wrapped in this library either.

- ClientSideSensor
- DReyeVREvent
- FakeImage
- LaneInvasionSensor
- ServerSideSensor

Also note that Carla's Python API is not available if no network is available on the machine running the code.
