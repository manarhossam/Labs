using System.Diagnostics.CodeAnalysis;

namespace Lab3
{
    internal class Program
    {

        #region Methods Q1
        static bool IsPrime(int n)
        {
            if (n < 2)
            {
                Console.WriteLine("0 && 2 Not Prime");
            }
            for (int i = 2; i < n; i++)
            {
                if (n % i == 0)
                {

                    return false;

                }

            }

            return true;


        }
        #endregion

        #region Methods Q1 Part2
        static int AddDigits(int num)
        {
            int sum = 0;
            while (num >= 9)
            {

                sum = 0;
                while (num > 0)
                {
                    int digit = num % 10;
                    sum += digit;
                    num = num / 10;
                }
                num = sum;

            }
            return sum;
        }

        #endregion

        #region Q2 Pass by Value and ref
        static void ApplyDiscount(double price)
        {
            price *= 0.9;
        }

        static void ApplyDiscountRef(ref double price)
        {
            price *= 0.9;
        }
        #endregion
        #region Q2 part2
        static void RaiseAll(int[] salaries, int bonus)
        {
            for (int i = 0; i < salaries.Length; i++)
            {
                salaries[i] += bonus;
            }
        }
        static void ResetAll(int[] salaries)
        {
            salaries = new int[salaries.Length];
        }

        #endregion
        #region Q3 Out 
        static double GetStats(int[] arr, out int min, out int max, out int positives, out int negatives)
        {
            min = arr[0];
            max = arr[0];
            positives = 0;
            negatives = 0;
            int sum = 0;
            for (int i = 0; i < arr?.Length; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }
                if (arr[i] < min)
                {
                    min = arr[i];
                }

                if (arr[i] < 0)
                {
                    negatives++;
                }
                else if (arr[i] > 0)
                {
                    positives++;
                }
                sum += arr[i];
            }

            return ((sum) / arr.Length);
        }
        #endregion

        #region Q4 Enums
        enum Grade { A, B, C, D, F, non };
        static Grade ToGrade(int score)
        {
            if (score < 0 || score > 100)
            {
                Console.WriteLine("Invalid score");
                return Grade.non;

            }
            if (score >= 90)
            {
                return Grade.A;
            }
            else if (score > 80 && score < 89)
            {
                return Grade.B;
            }
            else if (score > 60 && score < 69)
            {
                return Grade.D;
            }
            else
            {
                return Grade.F;
            }
        }
        #endregion

        #region
        enum FilePermission : byte
        {
            None = 0, Read = 1, Write = 2, Execute = 4, Delete = 8
        }
        #endregion
        static void Main(string[] args)
        {
            //   int.TryParse(Console.ReadLine(), out int n);
            //   Console.WriteLine( IsPrime(n));

            //   int.TryParse(Console.ReadLine(), out int num);
            //   Console.WriteLine(AddDigits(num));

            //   Console.WriteLine("Enter Price");
            //   double.TryParse(Console.ReadLine(), out double price);
            //   ApplyDiscount(price);
            //   Console.WriteLine(price);


            //   Console.WriteLine("Enter Price1");
            //   double.TryParse(Console.ReadLine(), out double price2);
            //   ApplyDiscountRef( ref price2);
            //   Console.WriteLine(price2);

            //   Console.WriteLine("Enter Array");
            //   int[] array = (Console.ReadLine().Split().Select(int.Parse).ToArray());

            //   Console.WriteLine("score");

            //   int score=int.Parse(Console.ReadLine());
            //   int[] arr = (Console.ReadLine().Split().Select(int.Parse).ToArray());
            //Console.WriteLine(   GetStats(arr, out int min, out int max, out int positives, out int negatives));

            //   FilePermission p = FilePermission.Read;
            //   p = p | FilePermission.Write |FilePermission.Execute;
            //   Console.WriteLine(p);
            //   Console.WriteLine((Byte)p);
            //       p = p & ~FilePermission.Write;
            //   Console.WriteLine(p);
            //   Console.WriteLine((byte)p);


            int[] salaries = new int[3];
            for (int i = 0; i < salaries.Length; i++)
            {
                Console.Write($"Enter salary {i + 1}: ");
                salaries[i] = int.Parse(Console.ReadLine());
            }

            Console.Write("Enter bonus: ");
            int bonus = int.Parse(Console.ReadLine());
            RaiseAll(salaries, bonus);
            ResetAll(salaries);

            Console.WriteLine("Salaries after calling both methods:");
            for (int i = 0; i < salaries.Length; i++)
            {
                Console.WriteLine(salaries[i]);
            }
     
           


        }
    }
}

