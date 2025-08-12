using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY34
{
    internal class Program
    {
        class Service
        {
            public TimeSpan DepartureTime { get; private set; }
            public int Platform { get; set; }

            public Service(TimeSpan time)
            {
                DepartureTime = time;
                Platform = -1; 
            }

            public override string ToString()
            {
                return $"{DepartureTime:hh\\:mm}  (Platform {Platform})";
            }
        }

            static void Main(string[] args)
            {
                Console.WriteLine(" Train Timetable Merger ");

                Console.Write("Enter turnaround time (minutes): ");
                int turnaroundMinutes = int.Parse(Console.ReadLine() ?? "0");
                TimeSpan turnaroundTime = TimeSpan.FromMinutes(turnaroundMinutes);

                Console.Write("Enter number of platforms: ");
                int platformCount = int.Parse(Console.ReadLine() ?? "1");

                Console.WriteLine("\nEnter first line's departure times (HH:mm) separated by spaces:");
                var list1 = ReadTimeList();

                Console.WriteLine("Enter second line's departure times (HH:mm) separated by spaces:");
                var list2 = ReadTimeList();

                List<Service> mergedSchedule = list1.Concat(list2)
                                                    .OrderBy(s => s.DepartureTime)
                                                    .ToList();

                bool conflictDetected = AssignPlatforms(mergedSchedule, platformCount, turnaroundTime);

                Console.WriteLine("\n Merged Schedule ");
                foreach (var service in mergedSchedule)
                {
                    Console.WriteLine(service);
                }

                if (conflictDetected)
                    Console.WriteLine("\n Conflicts detected: Not enough platforms to meet turnaround constraints.");
                else
                    Console.WriteLine("\n Schedule fits within platform & turnaround limits.");
            }

            static List<Service> ReadTimeList()
            {
                var times = new List<Service>();
                string input = Console.ReadLine() ?? "";
                foreach (var token in input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    if (TimeSpan.TryParse(token, out TimeSpan time))
                        times.Add(new Service(time));
                }
                return times;
            }

            static bool AssignPlatforms(List<Service> schedule, int platformCount, TimeSpan turnaround)
            {
                var platformNextFree = new TimeSpan[platformCount];
                bool conflict = false;

                foreach (var service in schedule)
                {
                    bool assigned = false;
                    for (int p = 0; p < platformCount; p++)
                    {
                        if (service.DepartureTime >= platformNextFree[p])
                        {
                            service.Platform = p + 1;
                            platformNextFree[p] = service.DepartureTime + turnaround;
                            assigned = true;
                            break;
                        }
                    }

                    if (!assigned)
                    {
                        service.Platform = -1; 
                        conflict = true;
                    }
                }

                return conflict;
            }
        
    }
}
