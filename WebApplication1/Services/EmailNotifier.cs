namespace WebApplication1.Services;

public class EmailNotifier : INotifier
{
    public void Send(string mensage)
    {
        Console.WriteLine($"[EMAIL] Send: {mensage}");
    }
}