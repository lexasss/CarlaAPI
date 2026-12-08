namespace CarlaApiTest;

internal class Program
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    const string CARLA_PYTHON_DLL = @"C:\Users\olequ\.pyenv\pyenv-win\versions\3.11.9\python311.dll";
    const string CARLA_EGG = @"C:\CARLA_0.9.13\PythonAPI\carla\dist\carla-0.9.13-py3.7-win-amd64.egg";  

    static void Main(string[] args)
    {
        Console.WriteLine("CARLA wrapper test");

        try
        {
            CarlaAPI.Runtime.Initialize(CARLA_PYTHON_DLL, CARLA_EGG);

            Console.WriteLine($"Using CARLA API v{CarlaAPI.Runtime.GetVersion()}");

            using var client = new CarlaAPI.Client(CARLA_IP, CARLA_PORT);

            Console.WriteLine($"CARLA client created, connect on {CARLA_IP}:{CARLA_PORT}");
            Console.WriteLine($"The map is {client.GetTownName().ToUpper()}");

            var world = client.GetWorld();
            Console.WriteLine($"World: {world.GetName()}");

            var actors = world.GetActors();

            foreach (var actor in actors)
            {
                Console.WriteLine($"{actor.Id}: {actor.TypeId}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
