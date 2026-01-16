using System;
using System.Collections.Generic;
using System.Text;

namespace Area51
{
    public class Agent
    {
        public string Name { get; private set; }
        public Base Base {  get; private set; }
        public SecurityLevel Level { get; private set; }
        public Floor CurrentFloor { get; set; }
        private Random random = new Random();
        public Agent(string name, Base baseInstance, SecurityLevel level, Floor startingFloor)
        {
            Name = name;
            Base = baseInstance;
            Level = level;
            CurrentFloor = startingFloor;
        }
        //There is a 1 in 3 chance that the agent will decide to leave the base
        private static bool ThrowDice()
        {
            return Random.Shared.Next(1, 4) % 2 == 0;
        }

        public Floor ChooseFloor()
        {
            return (Floor)random.Next((int)Floor.G, (int)Floor.T2);
        }

        private void GoToBase()
        {
            Console.WriteLine($"{Name} is going to the Base from {CurrentFloor} floor.");
            Base.Arrive(this);
        }

        public void LeaveBase()
        {
            Console.WriteLine($"{Name} is leaving the Base at {CurrentFloor} floor.");
            Base.Depart(this);
        }
        //Produces a request to the Cosumer-Producer system to move the agent to the target floor
        public void Move(Floor target)
        {
            while (target == CurrentFloor)
                target = ChooseFloor();

            Console.WriteLine($"{Name} wants to go from {CurrentFloor} to {target}");
            Base.Elevator.pc.Produce(this, target);
        }

        public void Run()
        {
            GoToBase();

            while (Base.ClosingSignal.Wait(0) is false)
            {
                Move(ChooseFloor());
                Thread.Sleep(1000);
                if (ThrowDice())
                    break;
            }

            LeaveBase();
        }

        public static string CreateName(string name)
        { 
            if (string.IsNullOrEmpty(name))
                return "Agent_A";

            char lastChar = name.Last();
            if (lastChar < 'Z')
                return name.Remove(name.Length - 1) + ++lastChar;
            else
                return name.Remove(name.Length - 1) + 'A' + 'A';
        }
    }
}
