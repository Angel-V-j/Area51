namespace Area51
{
    class Program
    {
        private static List<Agent> agents = new List<Agent>();
        private static void CreateAgent(int numOfAgents, Base baseInstance)
        {
            for (int i = 0; i < numOfAgents; i++)
            {
                string name = Agent.CreateName(agents.Count == 0 ? "" : agents.Last().Name);
                SecurityLevel level = (SecurityLevel)(agents.Count % 3);
                Floor startingFloor;

                if (level == SecurityLevel.TopSecret)
                    startingFloor = (Floor)(agents.Count % 4);
                else if (level == SecurityLevel.Secret)
                    startingFloor = (Floor)(agents.Count % 2);
                else 
                    startingFloor = Floor.G;

                agents.Add(new Agent(name, baseInstance, level, startingFloor));
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Area 51 Simulation Started.");
            Elevator elevator = new Elevator();
            Base baseInstance = new Base(elevator);
            Thread elevatorThread = new Thread(elevator.Run);
            elevatorThread.Start();
            CreateAgent(7, baseInstance);
            Thread baseThread = new Thread(baseInstance.Run);
            baseThread.Start();
            
            Thread[] agentThreads = agents
                .Select(agent => new Thread(agent.Run))
                .ToArray();

            foreach (var thread in agentThreads)
            {
                thread.Start();
            }
        }
    }
}