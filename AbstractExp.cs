using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oopsconcept
{
    public class LocationPoint : IComparer<LocationPoint>
    { 
    public int X { get; set; }
        public int Y { get; set; }
        public int Compare(LocationPoint? x, LocationPoint? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            int xComparison = x.X.CompareTo(y.X);
            if (xComparison != 0)
            {
                return xComparison;
            }

            return x.Y.CompareTo(y.Y);
        }
    }


    public class AbstractExp
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("comparer");
            LocationPoint p1 = new LocationPoint { X = 10, Y = 15 };
            LocationPoint p2 = new LocationPoint { X = 10, Y = 20 };
            LocationPoint comparer = new LocationPoint();
            int r1 = comparer.Compare(p1, p1);
            Console.WriteLine($"Comparison of point1 with itself: {r1} (Expected: 0)");

            int r2 = comparer.Compare(p1, p2);
            Console.WriteLine($"Comparison of point1 with point2: {r2} (Expected: -1)");
            int r3 = comparer.Compare(p2, p1);
            Console.WriteLine($"Comparison of point2 with point1: {r3} (Expected: 1)");
            int r4 = comparer.Compare(p1, null);
            Console.WriteLine($"Comparison of point1 with null: {r4} (Expected: 1)");
            int r5 = comparer.Compare(null, p2);
            Console.WriteLine($"Comparison of null with point2: {r5} (Expected: -1)");
            int r6 = comparer.Compare(null, null);
            Console.WriteLine($"Comparison of null with null: {r6} (Expected: 0)");
        }



        }
    }
