namespace WebApplication1.Services;

public class SmsNotifier : INotifier
{
    public void Send(string mensage)
    {
        Console.WriteLine($"[SMS] Send: {mensage}");
    }
}