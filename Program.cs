using System.Collections.Specialized;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;

namespace D02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>();
            char choice;

            do
            {
                Console.WriteLine("  P - Print numbers\r\n    A - Add a number\r\n    M - Display mean of the numbers\r\n    S - Display the smallest number\r\n    L - Display the largest number\r\n    F - Find a number in the list\r\n    B - To know how many numbers in the list\r\n    C - To clear the list\r\n    Q - Quit\r\n\r\n    Enter your choice:\r\n");

                choice = Convert.ToChar(Console.ReadLine());


                switch (choice)
                {

                    case 'P':
                        if (list.Count == 0)

                            Console.WriteLine("[] - the list is empty");


                        else if (list.Count != 0)
                        {
                            Console.Write("[ ");
                            for (int i = 0; i < list.Count; i++)
                            {

                                Console.Write($"{list[i]} ");
                            }
                            Console.WriteLine("]");
                        }
                        break;
                    case 'p':
                        if (list.Count == 0)
                            Console.WriteLine("[] - the list is empty");
                        else if (list.Count != 0)
                        {
                            Console.Write("[ ");
                            for (int i = 0; i < list.Count; i++)
                            {
                                Console.Write($"{list[i]} ");
                            }
                            Console.WriteLine("]");
                        }
                        break;

                    case 'A':
                        // DON'T FORGET THE BOUNS
                        Console.WriteLine("enter an integer to add");
                        int X = Convert.ToInt32(Console.ReadLine());
                        int sign = 0;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (list[i] == X)
                            {
                                Console.WriteLine("the number isn't added because dublicate isn't allowed");
                                sign++;
                            }
                        }
                        if (sign == 0)
                        {
                            list.Add(X);
                            Console.WriteLine($"{X} is added ");
                        }
                        break;
                    case 'a':
                        // DON'T FORGET THE BOUNS
                        Console.WriteLine("enter an integer to add");
                        int y = Convert.ToInt32(Console.ReadLine());
                        int sign1 = 0;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (list[i] == y)
                            {
                                Console.WriteLine("the number isn't added because dublicate isn't allowed");
                                sign1++;
                            }
                        }
                        if (sign1 == 0)
                        {
                            list.Add(y);
                            Console.WriteLine($"{y} is added ");
                        }
                        break;

                    case 'M':
                        if (list.Count == 0)
                            Console.WriteLine("Unable to calculate the mean - no data");
                        else
                        {
                            int sum = 0;
                            for (int i = 0; i < list.Count; i++)
                            {

                                sum = sum + list[i];
                            }
                            int av = sum / list.Count;
                            Console.WriteLine($"the mean of list= {av}");
                        }
                        break;
                    case 'm':
                        if (list.Count == 0)
                            Console.WriteLine("Unable to calculate the mean - no data");
                        else
                        {
                            int sum = 0;
                            for (int i = 0; i < list.Count; i++)
                            {

                                sum = sum + list[i];
                            }
                            int av = sum / list.Count;
                            Console.WriteLine($"the mean of list= {av}");
                        }
                        break;

                    case 'S':
                        if (list.Count == 0)
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        else
                        {
                            int min = list[0];
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (min > list[i])
                                    min = list[i];
                            }
                            Console.WriteLine($"The smallest number is {min}");
                        }
                        break;
                    case 's':
                        if (list.Count == 0)
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        else
                        {
                            int min = list[0];
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (min > list[i])
                                    min = list[i];
                            }
                            Console.WriteLine($"The smallest number is {min}");
                        }
                        break;

                    case 'L':
                        if (list.Count == 0)
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        else
                        {
                            int max = list[0];
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (max < list[i])
                                    max = list[i];
                            }
                            Console.WriteLine($"The largest number is {max}");
                        }
                        break;
                    case 'l':
                        if (list.Count == 0)
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        else
                        {
                            int max = list[0];
                            for (int i = 0; i < list.Count; i++)
                            {
                                if (max < list[i])
                                    max = list[i];
                            }
                            Console.WriteLine($"The largest number is {max}");
                        }
                        break;

                    case 'Q':
                        Console.WriteLine("Goodbye");
                        break;
                    case 'q':
                        Console.WriteLine("Goodbye");
                        break;

                    case 'F':
                        Console.WriteLine("enter a number to show its index");
                        int num = Convert.ToInt32(Console.ReadLine());
                        int j = 0;
                        int ind = -10000000;
                        for (; j < list.Count; j++)
                        {
                            if (num == list[j])
                                ind = j;
                        }
                        if (ind == -10000000)
                            Console.WriteLine("the number not found");
                        else
                            Console.WriteLine($"{num} found at index {ind}");
                        break;
                    case 'f':
                        Console.WriteLine("enter a number to show its index");
                        int numb = Convert.ToInt32(Console.ReadLine());
                        int k = 0;
                        int indx = -10000000;
                        for (; k < list.Count; k++)
                        {
                            if (numb == list[k])
                                indx = k;
                        }
                        if (indx == -10000000)
                            Console.WriteLine("the number not found");
                        else
                            Console.WriteLine($"{numb} found at index {indx}");
                        break;

                    case 'C':
                        list.Clear();
                        Console.WriteLine("The lis is cleared");
                        break;
                    case 'c':
                        list.Clear();
                        Console.WriteLine("The lis is cleared");
                        break;

                    case 'B':    //لا تنسي البونص اخي العزيز :D
                        int count = list.Count;
                        Console.WriteLine($"the count of numbers in the list = {count}");
                        break;
                    case 'b':    //لا تنسي البونص اخي العزيز :D
                        int cou = list.Count;
                        Console.WriteLine($"the count of numbers in the list = {cou}");
                        break;

                    default:
                        Console.WriteLine("Unknown selection, please try again");
                        break;
                }
            }
            while (choice != 'Q');
        }
    }
}
