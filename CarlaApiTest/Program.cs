namespace CarlaApiTest;

internal class Program
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    const string CARLA_PYTHON_DLL = @"C:\Users\TAUCHI\AppData\Local\Programs\Python\Python37\python37.dll";
    const string CARLA_EGG = @"D:\CarlaGit\carla\PythonAPI\carla\dist\carla-0.9.13-py3.7-win-amd64.egg";

    static void Main(string[] args)
    {
        Console.WriteLine("CARLA wrapper test");
        
        try
        {
            CarlaAPI.Runtime.Initialize(CARLA_PYTHON_DLL, CARLA_EGG);

            using var client = new CarlaAPI.Client(CARLA_IP, CARLA_PORT);

            Console.WriteLine($"Using CARLA API v{client.ClientVersion}");
            using var world = client.World;

            Console.WriteLine($"CARLA client is connected to {CARLA_IP}:{CARLA_PORT}");
            Console.WriteLine($"The map is '{world.Map.Name}'");

            var spectator = world.GetActor(1);
            Console.WriteLine(spectator == null 
                ? "Found no spectator"
                : $"Spectator ID is {spectator.Id}: {spectator}");

            var ego = world.GetActor(2);
            Console.WriteLine(ego == null
                ? "Found no EGO car"
                : $"EGO car ID is {ego.Id}: {ego}");

            var actors = world.GetActors();

            foreach (var actor in actors)
            {
                Console.WriteLine($"{actor.Id}: {actor.TypeId}");
            }

            Console.WriteLine($"The cloudness is '{world.Weather.Cloudiness}'");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
        }
    }
}
