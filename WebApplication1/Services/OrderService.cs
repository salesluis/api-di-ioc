namespace WebApplication1.Services;

public class OrderService
{
    private readonly INotifier _notifier;

    public OrderService(INotifier notifier)
    {
        _notifier = notifier;
    }

    public string FinishOrder()
    {
        _notifier.Send("Pedido conluido com sucesso");
        return "Pedido finalizado";
    }
}