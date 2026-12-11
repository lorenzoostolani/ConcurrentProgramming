using System.Diagnostics.Metrics;

namespace ThreadDemo.Domain;

public sealed class ThreadExperiments
{
    private static int counter = 0;
    private static readonly object gate = new object();
    public void RunSequential()
    {
        Work("A");
        Work("B");
    }

    public void RunThreads()
    {
        // in questo sto associando il metodo Work al thread, quindi quando il thread parte esegue il metodo Work
        //ancora non ho fatto partire il thread
        Thread threadA = new Thread(() => Work("A"));
        Thread threadB = new Thread(() => Work("B"));

        Console.WriteLine($"Sto per avviare i thread...");
        // avvio i thread
        threadA.Start();
        threadB.Start();

        // ManagedThreadId scrivera questa riga mentre i thread A e B stanno eseguendo il loro lavoro
        Console.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId}, continuo a scrivere");

        // il metodo Join serve a dire al thread principale di aspettare che i thread terminino prima di continuare
        threadA.Join();
        threadB.Join();

        // ManagedThreadId scrivera questa riga dopo che i thread A e B hanno terminato il loro lavoro
        Console.WriteLine($"Thread: {Thread.CurrentThread.ManagedThreadId}, i threads sono terminati");
    }

    public (int Expected, int Actual) RunCounter(bool useLock, int iteration = 100_000)
    {
        counter = 0;

        Thread threadA = new Thread(() => Increment(iteration, useLock));
        Thread threadB = new Thread(() => Increment(iteration, useLock));

        threadA.Start();
        threadB.Start();

        threadA.Join();
        threadB.Join();

        //actual, expected
        return (Expected: iteration * 2, Actual: counter);
    }

    private static void Increment(int iteration, bool useLock)
    {
        for (int i = 0; i < iteration; i++)
        {
            // SEZIONE CRITICA: devo utilizzare un costrutto lock
            if (useLock) // i thread si sincronizzano tra di loro, quindi il contatore viene incrementato in modo corretto
            {
                //Gestione della sezione critica con lock
                //mutua eslusione: solo un thread alla volta può entrare nella sezione critica
                lock (gate)
                {
                    counter++;
                }
            }
            else // i thread non si sincronizzano 
            {
                //non gestione della sezione critica
                counter++;
            }
        }
    }

    private static void Work(string name)
    {
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Name: {name} - Thread: {Thread.CurrentThread.ManagedThreadId}");
            Thread.Sleep(500);
        }
    }


}