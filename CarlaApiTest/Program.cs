namespace CarlaApiTest;

internal class Program
{
    const string CARLA_IP = "localhost";
    const int CARLA_PORT = 2000;

    static void Main(string[] args)
    {
        Console.WriteLine("CARLA wrapper test");

        try
        {
            Console.WriteLine($"Using CARLA API v{Carla.CarlaApi.GetVersion()}");

            using var client = Carla.CarlaApi.Connect(CARLA_IP, CARLA_PORT);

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
