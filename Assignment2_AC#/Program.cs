using System.Collections;
using System.Collections.Specialized;
using System.Security.Cryptography.X509Certificates;

namespace Assignment2_AC_
{
    internal class Program
    {
        static void Main(string[] args)
        {    
            #region Q1

            //Console.WriteLine("What Is The Size Of Array Do Yoy Want ");
            //int.TryParse(Console.ReadLine(), out int size);

            //List<int> numbers = new List<int>();

            //for (int i = 0; i < size; i++)
            //{
            //    Console.WriteLine($"Enter Number {i+1} ");
            //    int.TryParse(Console.ReadLine(), out int num);
            //    numbers.Add(num);
            //}

            //Console.WriteLine("Enter The Query As Integer ");
            //int.TryParse(Console.ReadLine(), out int x);

            //Console.WriteLine($"The Numbers In The List Which Are Greater Than {x} Are:" );

            //var result = numbers.Where(n => n > x);
            //Console.WriteLine(string.Join(",",result));

            #endregion

            #region Q2
            //Console.WriteLine("Enter The Size Of List Which You Want");
            //int.TryParse(Console.ReadLine(), out int size);

            //List<int> numbers = new List<int>();

            //for (int i = 0; i < size; i++)
            //{
            //    Console.WriteLine($"Enter Number {i+1}:");
            //    int.TryParse(Console.ReadLine(), out int num);
            //    numbers.Add(num);
            //}

            //for (int i = 0; i < size; i++)
            //{
            //    if (numbers[i] == numbers[size-i-1])
            //    {
            //        Console.WriteLine( "Palindroma");
            //        break;
            //    }
            //    else
            //    {
            //        Console.WriteLine("Not Palindroma");
            //        break;
            //    }
            //}





            #endregion

            #region Q3
            //Queue<int> queue = new Queue<int>([10,20,30,50]);

            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);

            //}

            //Stack<int> stack = new Stack<int>();

            //stack.Push(queue.Dequeue());
            //stack.Push(queue.Dequeue());
            //stack.Push(queue.Dequeue());
            //stack.Push(queue.Dequeue());
            //Console.WriteLine("----------------------");

            //foreach (var item in stack)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q5

            //Console.WriteLine("Enter List Of Numbers");
            //string? input = Console.ReadLine();

            //Duplicate(input);
            #endregion

            #region Q6

            //Console.WriteLine("Enter List Of Numbers");
            //string input = Console.ReadLine();

            //RemoveOdd(input);


            #endregion

            #region Q7
            //Queue queue = new Queue();
            //queue.Enqueue(1);
            //queue.Enqueue("Apple");
            //queue.Enqueue(5.28);

            //foreach (var item in queue)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Q8
            Console.WriteLine("Enter List Of Numbers");
            string? input= Console.ReadLine();

            Console.WriteLine("Enter The Target Integer ");
            int.TryParse(Console.ReadLine(),out int target);

            Target(input,target);




            #endregion

        }

        #region Q5 Function
        public static void Duplicate(string? input)
        {

           

            List<int> numbers = new List<int>();
            List<int> uniquenumbers = new List<int>();

            foreach (var item in input.Split(" ",StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(item,out int num))
                {
                    numbers.Add(num);
                }

                if (!uniquenumbers.Contains(num))
                {
                    uniquenumbers.Add(num);

                }

            }

            foreach (var uniqueitem in uniquenumbers)
            {
                Console.WriteLine(uniqueitem);
            }

        }
        #endregion

        #region Q6 Function
        public static void RemoveOdd(string input)
        {
            List<int> numbers = new List<int>();
            List<int> nonevennumbers =new List<int>();

            foreach (var item in input.Split(" ",StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(item,out int num))
                {
                    numbers.Add(num);
                }

                if (num %2 ==0)
                {
                    nonevennumbers.Add(num);
                }
            }

            Console.WriteLine($"The Even Numbers Of The List Are:");

            var result = nonevennumbers.Where(n => n % 2 == 0);
            Console.WriteLine(string.Join(",",nonevennumbers));

        }
        #endregion

        #region Q8 Function
        public static void Target(string input,int target)
        {
            Stack<int> numbers = new Stack<int>();

            foreach (var item in input.Split(" ",StringSplitOptions.RemoveEmptyEntries))
            {
                if (int.TryParse(item,out int num))
                {
                    numbers.Push(num);

                   
                }
                
            }
                 if (numbers.Contains(target))
                 {
                    Console.WriteLine($"Target was Found And The Count Is {numbers.Count()}");
                         
                 }
                 else
                 {
                    Console.WriteLine("Target Was Not Found");
                          
                 }
        }

        #endregion



    }
}
