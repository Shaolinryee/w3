using week3assignment.week3;
using System;

namespace week3assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            Operators t1 = new();
            t1.Add(1, 2);
            t1.Subtract(1,1);
            t1.Multiply(2,2);
            t1.Divide(3,3);
            t1.OddEvenFinder();

            null_operations t2 = new();
            t2.NullCheck();

            ElseSwitch t3 = new();
            t3.ageCheck();
            t3.dayOfWeekSwitch();

            Loops t4 = new();
            t4.calculateSum();
            t4.printNumbers();
            t4.sumofArray();

            TryCatch t5 = new();
            t5.NumCheck();
            t5.AskPasswords();
        }
    }
}