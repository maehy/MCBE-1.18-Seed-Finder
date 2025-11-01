using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BedrockSeedFinder
{
    class Program
    {
        private static long checkedSeeds = 0;
        private static object lockObject = new object();
        private static HashSet<long> foundSeedsSet = new HashSet<long>();
        private static bool stopRequested = false;

        static void Main(string[] args)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("  Bedrock Structure Seed Finder (1.18+)");
            Console.WriteLine("==============================================\n");

            // Check for seed list file
            List<long> seedList = null;
            string listFile = "list.txt";
            if (File.Exists(listFile))
            {
                Console.Write($"Found {listFile}. Use seed list? [Y/N] (default: N): ");
                string useList = Console.ReadLine()?.Trim().ToUpper();
                if (useList == "Y")
                {
                    seedList = LoadSeedList(listFile);
                    if (seedList.Count == 0)
                    {
                        Console.WriteLine("Seed list is empty. Exiting.");
                        return;
                    }
                    Console.WriteLine($"Loaded {seedList.Count:N0} seeds from {listFile}");
                }
            }

            long seedStart = long.MinValue;
            long seedEnd = long.MaxValue;

            if (seedList == null)
            {
                // Get search range
                Console.Write("Search full seed space? [1] Yes (2^64) or [2] Custom range (default: 1): ");
                string rangeChoice = Console.ReadLine();

                if (rangeChoice == "2")
                {
                    Console.Write("Enter seed range start: ");
                    seedStart = long.Parse(Console.ReadLine());
                    Console.Write("Enter seed range end: ");
                    seedEnd = long.Parse(Console.ReadLine());
                }
            }

            // Get structure conditions
            List<StructureCondition> conditions = new List<StructureCondition>();
            Console.WriteLine("\n--- Enter Structure Conditions (enter 0 for Structure name to finish) ---");
            Console.WriteLine("Structure types:");
            Console.WriteLine("  1 = Village");
            Console.WriteLine("  2 = Stronghold");
            Console.WriteLine("  3 = Bastion Remnant");
            Console.WriteLine("  4 = Nether Fortress");
            Console.WriteLine("  5 = Ruined Portal");

            int groupNum = 1;
            while (true)
            {
                Console.WriteLine($"\nPlease enter group {groupNum}:");
                Console.Write("Structure name (1=Village, 2=Stronghold, 3=Bastion, 4=Fortress, 5=RuinedPortal, 0=finish): ");
                string structInput = Console.ReadLine();

                if (structInput == "0")
                    break;

                StructureType structType;
                if (structInput == "1")
                    structType = StructureType.Village;
                else if (structInput == "2")
                    structType = StructureType.Stronghold;
                else if (structInput == "3")
                    structType = StructureType.Bastion;
                else if (structInput == "4")
                    structType = StructureType.NetherFortress;
                else if (structInput == "5")
                    structType = StructureType.RuinedPortal;
                else
                {
                    Console.WriteLine("Invalid structure type.");
                    continue;
                }

                Console.Write("Structure type (0 for any, Bastion: 1=bridge 2=treasure 3=hoglin 4=housing, Portal: 1=underground 2=surface 3=giant 4=normal): ");
                int subType = int.Parse(Console.ReadLine());

                Console.Write("X coordinate: ");
                int x = int.Parse(Console.ReadLine());

                Console.Write("Z coordinate: ");
                int z = int.Parse(Console.ReadLine());

                Console.Write("Structure distance (blocks): ");
                int distance = int.Parse(Console.ReadLine());

                conditions.Add(new StructureCondition(structType, x, z, distance, subType));
                groupNum++;
            }

            if (conditions.Count == 0)
            {
                Console.WriteLine("\nNo conditions specified. Exiting.");
                return;
            }

            Console.Write("\nOutput filename (default: seed.txt): ");
            string filename = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(filename))
                filename = "seed.txt";

            Console.Write("\nNumber of CPU threads (0 for all, default: 0): ");
            string threadInput = Console.ReadLine();
            int threadCount = string.IsNullOrWhiteSpace(threadInput) ? 0 : int.Parse(threadInput);

            if (threadCount <= 0)
                threadCount = Environment.ProcessorCount;

            ulong totalSeeds = seedList != null ? (ulong)seedList.Count : (ulong)(seedEnd - seedStart + 1);

            Console.WriteLine($"\n========== Starting Seed Search ==========");
            Console.WriteLine($"Version: 1.18+");
            if (seedList != null)
            {
                Console.WriteLine($"Seed source: {listFile}");
            }
            else
            {
                Console.WriteLine($"Seed range: {seedStart} to {seedEnd}");
            }
            Console.WriteLine($"Total seeds: {totalSeeds:N0}");
            Console.WriteLine($"Conditions: {conditions.Count} structure(s)");
            Console.WriteLine($"Threads: {threadCount}");
            Console.WriteLine($"Output: {filename}");
            Console.WriteLine("===========================================");
            Console.WriteLine("Press 'Q' at any time to stop the search gracefully\n");

            var startTime = DateTime.Now;
            Task[] tasks = new Task[threadCount];

            if (seedList != null)
            {
                int seedsPerThread = seedList.Count / threadCount;
                for (int t = 0; t < threadCount; t++)
                {
                    int threadId = t;
                    int threadStart = threadId * seedsPerThread;
                    int threadEnd = (threadId == threadCount - 1) ? seedList.Count : threadStart + seedsPerThread;

                    tasks[t] = Task.Run(() => SearchSeedsList(seedList, threadStart, threadEnd, conditions));
                }
            }
            else
            {
                long seedsPerThread = ((long)(seedEnd - seedStart + 1)) / threadCount;
                for (int t = 0; t < threadCount; t++)
                {
                    int threadId = t;
                    long threadStart = seedStart + (threadId * seedsPerThread);
                    long threadEnd = (threadId == threadCount - 1) ? seedEnd : threadStart + seedsPerThread - 1;

                    tasks[t] = Task.Run(() => SearchSeeds(threadStart, threadEnd, conditions));
                }
            }

            Task progressTask = Task.Run(() => MonitorProgress(totalSeeds, startTime));
            Task keyboardTask = Task.Run(() => MonitorKeyboard());

            Task.WaitAll(tasks);
            stopRequested = true;
            progressTask.Wait();
            keyboardTask.Wait();

            var elapsed = DateTime.Now - startTime;

            // Sort and write results
            Console.WriteLine("\n\nSorting results...");
            List<long> sortedSeeds = new List<long>(foundSeedsSet);
            sortedSeeds.Sort();

            using (StreamWriter writer = new StreamWriter(filename, false))
            {
                foreach (long seed in sortedSeeds)
                {
                    writer.WriteLine(seed);
                }
            }

            Console.WriteLine($"\n========== Search Complete ==========");
            Console.WriteLine($"Time elapsed: {elapsed.TotalMinutes:F2} minutes");
            Console.WriteLine($"Seeds checked: {checkedSeeds:N0}");
            Console.WriteLine($"Seeds found: {sortedSeeds.Count:N0}");
            Console.WriteLine($"Results saved to: {filename}");
            Console.WriteLine("=====================================\n");

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        static List<long> LoadSeedList(string filename)
        {
            List<long> seeds = new List<long>();
            try
            {
                foreach (string line in File.ReadLines(filename))
                {
                    string trimmed = line.Trim();
                    if (!string.IsNullOrWhiteSpace(trimmed) && !trimmed.StartsWith("#"))
                    {
                        if (long.TryParse(trimmed, out long seed))
                        {
                            seeds.Add(seed);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading seed list: {ex.Message}");
            }
            return seeds;
        }

        static void MonitorKeyboard()
        {
            while (!stopRequested)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Q)
                    {
                        Console.WriteLine("\n\nStop requested. Waiting for threads to finish current batches...");
                        stopRequested = true;
                        break;
                    }
                }
                Thread.Sleep(100);
            }
        }

        static void SearchSeedsList(List<long> seedList, int start, int end, List<StructureCondition> conditions)
        {
            for (int i = start; i < end && !stopRequested; i++)
            {
                long seed = seedList[i];
                if (CheckSeed(seed, conditions))
                {
                    lock (lockObject)
                    {
                        if (foundSeedsSet.Add(seed))
                        {
                            Console.WriteLine($"Found seed: {seed}");
                        }
                    }
                }

                Interlocked.Increment(ref checkedSeeds);
            }
        }

        static void SearchSeeds(long start, long end, List<StructureCondition> conditions)
        {
            for (long seed = start; seed <= end && !stopRequested; seed++)
            {
                if (CheckSeed(seed, conditions))
                {
                    lock (lockObject)
                    {
                        if (foundSeedsSet.Add(seed))
                        {
                            Console.WriteLine($"Found seed: {seed}");
                        }
                    }
                }

                Interlocked.Increment(ref checkedSeeds);
            }
        }

        static bool CheckSeed(long worldSeed, List<StructureCondition> conditions)
        {
            int seed32 = (int)worldSeed;

            foreach (var condition in conditions)
            {
                bool matches = condition.Type switch
                {
                    StructureType.Village =>
                        VillageFinder.CheckVillage116(seed32, condition.X, condition.Z, condition.Distance),

                    StructureType.Stronghold =>
                        StrongholdFinder.CheckStronghold(seed32, condition.X, condition.Z, condition.Distance),

                    StructureType.Bastion =>
                        BastionFinder.CheckBastion116(seed32, condition.X, condition.Z, condition.Distance, condition.StructureSubType),

                    StructureType.NetherFortress =>
                        FortressFinder.CheckFortress116(seed32, condition.X, condition.Z, condition.Distance),

                    StructureType.RuinedPortal =>
                        RuinedPortalFinder.CheckRuinedPortal(seed32, condition.X, condition.Z, condition.Distance, condition.StructureSubType),

                    _ => false
                };

                if (!matches)
                    return false;
            }
            return true;
        }

        static void MonitorProgress(ulong totalSeeds, DateTime startTime)
        {
            while ((ulong)checkedSeeds < totalSeeds && !stopRequested)
            {
                Thread.Sleep(2000);
                long current = checkedSeeds;
                double percent = (double)current / (double)totalSeeds * 100;
                var elapsed = DateTime.Now - startTime;
                double seedsPerSecond = current / elapsed.TotalSeconds;
                double remainingSeconds = ((double)totalSeeds - current) / seedsPerSecond;
                var remainingTime = TimeSpan.FromSeconds(remainingSeconds);

                int foundCount;
                lock (lockObject)
                {
                    foundCount = foundSeedsSet.Count;
                }

                Console.Write($"\rProgress: {percent:F6}% | Checked: {current:N0} | Found: {foundCount} | Speed: {seedsPerSecond:F0} seeds/s | ETA: {remainingTime.Hours:D2}:{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}");
            }
        }
    }
}