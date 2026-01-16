using System;
using System.Collections.Generic;
using System.Text;

namespace Area51
{
    public class Base
    {
        public List<Agent> agents = new List<Agent>();
        public ManualResetEventSlim ClosingSignal = new ManualResetEventSlim(false);
        public Elevator Elevator;

        public Base(Elevator elevator) 
        {
            Elevator = elevator;
        }

        public void Arrive(Agent agent)
        {
            lock(agents)
                agents.Add(agent);
        }

        public void Depart(Agent agent)
        {
            lock(agents)
                agents.Remove(agent);
        }

        private void CloseBase()
        {
            ClosingSignal.Set();
            Console.WriteLine("Base is closing. All operations are halted.");
        }

        public void Run()
        {
            DateTime openingTime = DateTime.Now;
            while (DateTime.Now - openingTime < TimeSpan.FromSeconds(15))
                Thread.Sleep(1000);
            CloseBase();
        }

    }
}
