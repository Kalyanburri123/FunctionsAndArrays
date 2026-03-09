using System;

namespace StudentFees
{
    class Program
    {
        public static void Main(string[] args)
        {
            int[] fees = new int[5];
            for (int i = 0; i < fees.Length; i++)
            {
                while (true)
                {
                    Console.WriteLine("Enter fees for student", i + 1);
                    int input = int.Parse(Console.ReadLine());
                    if (input < 5000 || input > 10000)
                    {
                        Console.WriteLine("Enter fees between 5000 and 10000 only");
                    }
                    else
                    {
                        fees[i] = input;
                        break;
                    }
                }
            }
            int[] discountedArray = DiscountFees(fees);
            Console.WriteLine("\nFees after applying discount:");
            foreach (int fee in discountedArray)
            {
                Console.WriteLine(fee);
            }
        }
        static int[] DiscountFees(int[] fees)
            {
                for(int i=0;i<fees.Length;i++)
                {
                    if (fees[i] >7000)
                    {
                        fees[i] = fees[i] - (fees[i] * 5 / 100);
                    }
                }
            return fees;
            }
        }
    }