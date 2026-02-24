namespace _12_x_first_server;

internal class Program
{
    static void Main(string[] args)
    {
        ServerConnection connection = new ServerConnection("http://127.1.1.1:3000");
        connection.GetCPU();
        Console.ReadKey();
    }
}
