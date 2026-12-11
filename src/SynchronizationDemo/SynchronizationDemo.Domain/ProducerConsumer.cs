using System;
using System.Collections.Generic;
using System.Text;

namespace SynchronizationDemo.Domain
{
    public class ProducerConsumer
    {
        private const int BufferCapacity = 5;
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
            var avaiableItems = new SemaphoreSlim(0, BufferCapacity); //0 elementi disponibili all'inizio
            
            //tenere traccia degli spazi liberi e bloccare un produttore quando il buffer è pieno
            var avaiableSlots = new SemaphoreSlim(BufferCapacity, BufferCapacity); //5 slot disponibili all'inizio

            //variabili condivise
            int nextElementId = 0;
            int NCreatedRProduct = 0;
            int NConsumedRProduct = 0;
        }
        private static void Produce()
        {

        }
        private static void Consume()
        {

        }
    }
}
