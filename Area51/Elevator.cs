using System;
using System.Collections.Generic;
using System.Text;

namespace Area51
{
    public class Elevator
    {
        public ProducerConsumer pc = new ProducerConsumer();
        private Floor CurrentFloor = Floor.G;
        private Agent CurrentAgent;
        public ManualResetEventSlim cancelSignal = new ManualResetEventSlim(false);
        private void MoveTo(Floor target)
        {
            while (CurrentFloor != target)
            {
                Thread.Sleep(1000);

                if (CurrentFloor < target)
                    CurrentFloor++;
                else
                    CurrentFloor--;

                Console.WriteLine($"Elevator at {CurrentFloor}");
            }
        }

        private bool HasAccess(SecurityLevel level, Floor floor)
        {
            return level switch
            {
                SecurityLevel.Confidential => floor == Floor.G,
                SecurityLevel.Secret => floor <= Floor.S,
                SecurityLevel.TopSecret => true,
                _ => false
            };
        }

        private void CloseElevator()
        {
            cancelSignal.Set();
            Console.WriteLine("Elevator is closing. All operations are halted.");
        }

        public void Run()
        {
            while (cancelSignal.Wait(0) is false)
            {
                var request = (agent: null as Agent, targetFloor: Floor.G);
                request = pc.Consume();
                CurrentAgent = request.agent;
                bool exited = false;

                MoveTo(CurrentAgent.CurrentFloor); // Move to agent's current floor
                while (!exited)
                {
                    MoveTo(request.targetFloor); // Move to target floor

                    if (HasAccess(CurrentAgent.Level, request.targetFloor)) // Check access. If granted, agent exits. Else, agent chooses a new floor.
                    {
                        Console.WriteLine($"{CurrentAgent.Name} exited at {request.targetFloor}");
                        request.agent.CurrentFloor = request.targetFloor;
                        exited = true;
                    }
                    else
                    {
                        Console.WriteLine($"{CurrentAgent.Name} denied access to {request.targetFloor}");
                        request.targetFloor = CurrentAgent.ChooseFloor();
                        Console.WriteLine($"{CurrentAgent.Name} chooses new floor {request.targetFloor}");
                    }
                }

                if(pc.RequestsCount() == 0) 
                    CloseElevator(); // Close elevator if no pending requests
            }
        }
    }

}
