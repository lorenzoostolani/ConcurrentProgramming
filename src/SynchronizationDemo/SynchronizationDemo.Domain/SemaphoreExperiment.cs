namespace SynchronizationDemo.Domain;

public class SemaphoreExperiment
{
    public void Run()
    {
        Console.WriteLine("Esecuzione dell'esperimento con Semaphore...");
        // Creazione di un semaforo con un massimo di 2 thread concorrenti
        var printer = new SemaphoreSlim(2, 2);

        Thread[] students = new Thread[6];

        for(int i = 0; i < students.Length; i++)
        {
            int id = i + 1; //ogni studente (thread) avra un ID partendo da 1
            // funzione anonima
            students[i] = new Thread(() => 
            {
                Console.WriteLine($"Thread {id} wanna print");
                Console.WriteLine($"Thread {id} calling wait on printer");

                //se due thread stanno gia stampando, il 3° thread che chiama Wait() si blocca e aspetta
                //dunque è un'azione bloccante
                printer.Wait();

                try
                {
                    Console.WriteLine($"Thread {id}: entering critical section");
                    Thread.Sleep(1000); // simulating printing...
                    Console.WriteLine($"Thread {id}: ended printing");
                }
                finally
                {
                    // missing something....
                    printer.Release();
                    Console.WriteLine($"Thread {id}: calling release");
                }
            });
        }

        foreach (var student in students)
        {
            student.Start();
        }
        foreach(var student in students)
        {
            student.Join();
        }
        Console.WriteLine("All students printed.");
    }
}
