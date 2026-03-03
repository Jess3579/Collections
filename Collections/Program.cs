using System;
using System.Collections.Generic;

namespace GardeningCollections
{
    class Plant
    {
        public string Name { get; set; }
        public string Season { get; set; }

        public Plant(string name, string season)
        {
            Name = name;
            Season = season;
        }

        public override string ToString()
        {
            return $"{Name} (Season: {Season})";
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            QueueDemo();
            StackDemo();
            LinkedListDemo();
            DictionaryDemo();
            HashSetDemo();

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }

        static void QueueDemo()
        {
            Console.WriteLine("===== QUEUE: Plants To Plant Next =====");

            Queue<Plant> plantingQueue = new Queue<Plant>();

            plantingQueue.Enqueue(new Plant("Tomatoes", "Summer"));
            plantingQueue.Enqueue(new Plant("Carrots", "Spring"));
            plantingQueue.Enqueue(new Plant("Lavender", "Summer"));
            plantingQueue.Enqueue(new Plant("Spinach", "Fall"));
            plantingQueue.Enqueue(new Plant("Peppers", "Summer"));

            foreach (var plant in plantingQueue)
            {
                if (plant.Name == "Lavender")
                    Console.WriteLine("Lavender is in the planting queue.");
            }

            Plant removed = plantingQueue.Dequeue();
            Console.WriteLine($"Removed from queue: {removed}");

            Console.WriteLine($"Queue Count: {plantingQueue.Count}");

            Console.WriteLine("Remaining Plants:");
            foreach (Plant p in plantingQueue)
                Console.WriteLine(p);

            Console.WriteLine();
        }

        static void StackDemo()
        {
            Console.WriteLine("===== STACK: Recently Planted =====");

            Stack<Plant> recentPlanting = new Stack<Plant>();

            recentPlanting.Push(new Plant("Basil", "Summer"));
            recentPlanting.Push(new Plant("Rosemary", "Summer"));
            recentPlanting.Push(new Plant("Zucchini", "Summer"));
            recentPlanting.Push(new Plant("Kale", "Fall"));
            recentPlanting.Push(new Plant("Cucumbers", "Summer"));

            foreach (var plant in recentPlanting)
            {
                if (plant.Name == "Kale")
                    Console.WriteLine("Kale was recently planted.");
            }

            Plant removed = recentPlanting.Pop();
            Console.WriteLine($"Removed from stack: {removed}");

            Console.WriteLine($"Stack Count: {recentPlanting.Count}");

            Console.WriteLine("Remaining Recently Planted:");
            foreach (Plant p in recentPlanting)
                Console.WriteLine(p);

            Console.WriteLine();
        }

        static void LinkedListDemo()
        {
            Console.WriteLine("===== LINKED LIST: Seasonal Garden Plan =====");

            LinkedList<Plant> gardenPlan = new LinkedList<Plant>();

            gardenPlan.AddLast(new Plant("Strawberries", "Spring"));
            gardenPlan.AddLast(new Plant("Corn", "Summer"));
            gardenPlan.AddLast(new Plant("Pumpkin", "Fall"));
            gardenPlan.AddLast(new Plant("Garlic", "Winter"));
            gardenPlan.AddLast(new Plant("Onions", "Spring"));

            Console.WriteLine("First Plant: " + gardenPlan.First.Value);
            Console.WriteLine("Last Plant: " + gardenPlan.Last.Value);

            var node = gardenPlan.Find(gardenPlan.First.Next.Value);
            gardenPlan.AddAfter(node, new Plant("Sunflowers", "Summer"));


            gardenPlan.RemoveFirst();

            Console.WriteLine($"LinkedList Count: {gardenPlan.Count}");

            Console.WriteLine("Garden Plan:");
            foreach (Plant p in gardenPlan)
                Console.WriteLine(p);

            Console.WriteLine();
        }

        static void DictionaryDemo()
        {
            Console.WriteLine("===== DICTIONARY: Watering Schedule (Plant + Days Per Week) =====");

            Dictionary<string, int> wateringSchedule = new Dictionary<string, int>();

            wateringSchedule.Add("Tomatoes", 3);
            wateringSchedule.Add("Lavender", 2);
            wateringSchedule.Add("Carrots", 2);
            wateringSchedule.Add("Peppers", 3);
            wateringSchedule.Add("Spinach", 4);

            Console.WriteLine("Plant Names:");
            foreach (var key in wateringSchedule.Keys)
                Console.WriteLine(key);

            Console.WriteLine("\nWatering Days Per Week:");
            foreach (var value in wateringSchedule.Values)
                Console.WriteLine(value);

            Console.WriteLine("\nFull Schedule:");
            foreach (var pair in wateringSchedule)
                Console.WriteLine($"{pair.Key} - {pair.Value} days/week");

            wateringSchedule.Remove("Spinach");

            Console.WriteLine($"\nDictionary Count: {wateringSchedule.Count}");
            Console.WriteLine();
        }

        static void HashSetDemo()
        {
            Console.WriteLine("===== HASHSET: Garden Tools =====");

            HashSet<string> tools1 = new HashSet<string>
            { "Shovel", "Hoe", "Gloves", "Rake", "Watering Can" };

            HashSet<string> tools2 = new HashSet<string>
            { "Pruners", "Wheelbarrow", "Rake", "Gloves", "Hose" };

            HashSet<string> tools3 = new HashSet<string>
            { "Garden Fork", "Shovel", "Hose", "Compost Bin", "Hoe" };

            tools1.UnionWith(tools2);
            tools1.UnionWith(tools3);

            Console.WriteLine("Combined Tools:");
            foreach (string tool in tools1)
                Console.WriteLine(tool);

            Console.WriteLine();
        }
    }
}

