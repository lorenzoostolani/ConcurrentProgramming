using System;
using System.Collections.Generic;
using System.Text;

namespace SynchronizationDemo.Domain
{
    public class ProducerConsumer
    {
        private const int BufferCapacity = 5;
        private const int Stop = -1; 
        private const int NProducers = 2; //non perforza, possono essere anche asimmetrici
        private const int NConsumers = 2;
        private const int MaxRequests = 20; // massimo di portate, simula fine giornata

        public void Run()
        {
            //Buffer: data structure
            Queue<int> buffer = new Queue<int>(); //FIFO access

            //Threads
            Thread[] producers = new Thread[NProducers];
            Thread[] consumers = new Thread[NConsumers];

            //3 Semaphore

            //1 solo thread alla volta può accedere al buffer (modifcare o leggere la queue)
            //using: autoclosable, garantisce il rilascio delle risorse immediato
            using var tableAccess = new SemaphoreSlim(1, 1); //1 thread alla volta

            //tenere traccia degli elementi presenti e bloccare un consumatore quando il buffer è vuoto
            var availableItems = new SemaphoreSlim(0, BufferCapacity); //0 elementi disponibili all'inizio
            
            //tenere traccia degli spazi liberi e bloccare un produttore quando il buffer è pieno
            var avaiableSlots = new SemaphoreSlim(BufferCapacity, BufferCapacity); //5 slot disponibili all'inizio

            //variabili condivise
            int nextElementId = 0;
            int NCreatedProduct = 0;
            int NConsumedProduct = 0;

            for(int i = 0; i < NConsumers; i++)
            {
                int id = i++;
                consumers[i] = new Thread(() => Consume(
                    id,
                    buffer,
                    avaiableSlots,
                    availableItems,
                    tableAccess,
                    ref nextElementId,
                    ref NConsumedProduct
                ));
                consumers[i].Start();
            }


            for (int i = 0; i < NProducers; i++)
            {
                int id = i++;
                producers[i] = new Thread(() => Produce(
                    id,
                    buffer,
                    avaiableSlots,
                    availableItems,
                    tableAccess,
                    ref nextElementId,
                    ref NCreatedProduct
                ));
                producers[i].Start();
            }

            foreach(Thread producer in producers)
            {
                producer.Join();
            }

            for(int i = 0; i < NConsumers; i++)
            {
                avaiableSlots.Wait(); // aspetta che ci sia uno slot disponibile nel buffer
                tableAccess.Wait();
                try
                {
                    buffer.Enqueue(Stop); // inserisce il segnale di stop nel buffer
                    Console.WriteLine($"Inserted stop signal into buffer. Buffer elements: {buffer.Count}");
                }
                finally
                {
                    tableAccess.Release(); // rilascia l'accesso al buffer
                }
                // notifica i consumatori solo dopo aver rilasciato l'accesso al buffer
                availableItems.Release();
            }

            foreach (Thread consumer in consumers)
            {
                consumer.Join();
            }

            Console.WriteLine();
            Console.WriteLine($"Produced {NCreatedProduct} products");
            Console.WriteLine($"Consumed {NConsumedProduct} products");
            Console.WriteLine($"Richieste attese: {MaxRequests}");

        }

        private static void Produce(int id, Queue<int> buffer, SemaphoreSlim availableSlots, SemaphoreSlim availableItems, SemaphoreSlim tableAccess, ref int nextElementId, ref int nCreatedProducts)
        {
            while(true) // per tutto il giorno ogni producer continua a lavorare finche non riceve un segnale di termine
            {
                // incremento atomico (con lock) del prossimo id
                int item = Interlocked.Increment(ref nextElementId);

                if (item > MaxRequests)
                    break;

                availableSlots.Wait(); // per aspettare che ci sia uno slot disponibile nel buffer
                try
                {
                    tableAccess.Wait(); // per aspettare che nessun altro thread stia accedendo al buffer
                    buffer.Enqueue(item);
                    Interlocked.Increment(ref nCreatedProducts);

                    // riporta quale produttore ha inserito l'elemento e la dimensione del buffer
                    Console.WriteLine($"Producer {id} produced item {item}. Buffer elements: {buffer.Count}");

                    // rilascia l'accesso al buffer
                    tableAccess.Release(); 
                }
                catch
                {
                    // Restituisce lo slot disponibile se c'è un'eccezione
                    availableSlots.Release();
                }

                // notifica i consumatori solo dopo aver rilasciato l'accesso al buffer
                availableItems.Release();

                // Simula il tempo di produzione
                Thread.Sleep(Random.Shared.Next(50, 151));
            }
        }
        private static void Consume(int id, Queue<int> buffer, SemaphoreSlim availableSlots, SemaphoreSlim availableItems, SemaphoreSlim tableAccess, ref int nextElementId, ref int nConsumedProducts)
        {
            // ogni consumer continua a lavorare finche non riceve un segnale di termine
            availableItems.Wait(); // aspetta che ci sia un elemento disponibile nel buffer

            int item;

            // tableaccess rende atomico l'accesso al buffer
            tableAccess.Wait(); 
            
            try
            {
                item = buffer.Dequeue();

                Console.WriteLine($"Consumer {id} consumed item {item}. Buffer elements: {buffer.Count}");
            }
            finally
            {
                // in ogni caso rilascia l'accesso al buffer
                tableAccess.Release();
            }
             
            // libera uno slot disponibile nel buffer per i produttori
            availableSlots.Release();

            //lo stop non è una richiesta: termina questo consuamtore senza aumentare il conteggio
            if (item == Stop)
            {
                Console.WriteLine($"Consumer {id} received stop signal. Terminating.");

                return;
            }

            Thread.Sleep(Random.Shared.Next(100, 251)); // Simula il tempo di consumo

            //Conta la richiesta solo dopo aver fatto l'elaborazione
            Interlocked.Increment(ref nConsumedProducts);

            Console.WriteLine($"Consumer {id} finished processing item {item}. Total consumed: {nConsumedProducts}");
        }
    }
}
