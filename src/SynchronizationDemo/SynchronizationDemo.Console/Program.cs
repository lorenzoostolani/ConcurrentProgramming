using SynchronizationDemo.Domain;

// new expt
var semaphore = new SemaphoreExperiment();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("SYNCHRONIZATION DEMO");
    Console.WriteLine("0. Esci");
    Console.WriteLine("1. Semaphore");
    Console.Write("Scelta: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            semaphore.Run();
            break;

        case "2":
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Scelta non valida.");
            break;
    }

    Console.WriteLine("Premi INVIO per continuare...");
    Console.ReadLine();
}