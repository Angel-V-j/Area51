using System;
using System.Collections.Generic;
using System.Text;

namespace Area51
{
    public class ProducerConsumer
    {
        SemaphoreSlim elevatorSemaphore = new SemaphoreSlim(1);
        SemaphoreSlim requestSemaphore = new SemaphoreSlim(0);
        private Queue<(Agent agent, Floor floor)> requestQueue = new Queue<(Agent agent, Floor floor)>();

        public void Produce(Agent agent, Floor floor)
        {
            elevatorSemaphore.Wait();
            lock (requestQueue)
            {
                requestQueue.Enqueue((agent, floor));
            }
            Console.WriteLine($"{agent.Name} requested elevator to floor {floor}");
            requestSemaphore.Release();
        }

        public (Agent agent, Floor floor) Consume()
        {
            requestSemaphore.Wait();
            (Agent agent, Floor floor) request;
            lock (requestQueue)
            {
                if (requestQueue.TryDequeue(out request) is false)
                    Console.WriteLine("Failed to dequeue request");
            }
            elevatorSemaphore.Release();
            return request;
        }

        public int RequestsCount()
        {
             return requestQueue.Count;
        }
    }
}
