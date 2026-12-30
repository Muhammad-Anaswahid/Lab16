using DependancyInjectionDP;

internal class Program
{
    // Shaaraf Ameen 25-ST-046
    private static void Main(string[] args)
    {
        // Dependency Injection
        IMessageSender sender = new EmailSender();

        MessageService service =
            new MessageService(sender);

        service.Notify();

        Console.ReadLine();
    }
}
