namespace CarlaApiTest;

internal static class VehicleMonitor
{
    public static void CheckDistance(Carla.API.Vehicle ego, Carla.API.Transform tesla)
    {
        var area = CreateFrontVehicleSensorArea(_warningDistance);
        bool isInsideArea = area.Contains(tesla.Location, ego.Transform);

        //var distance = ego.Location.Distance(tesla.Location);
        //bool isInsideArea = distance < _warningDistance;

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