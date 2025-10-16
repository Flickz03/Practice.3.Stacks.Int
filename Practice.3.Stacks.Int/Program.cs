using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice._03.Stacks.Int
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<int> stack = new Stack<int>();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);
            stack.Push(4);
            stack.Push(5);
            stack.Pop();
            Console.WriteLine($"{stack.Peek()}");
            stack.Push(8);
            stack.Push(9);
            print(stack);

            Console.WriteLine("Enter a stack to be searched: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (stack.Contains(num))
            {
                Console.WriteLine("The stack is found!");

            }else
            {
                Console.WriteLine("Stack is not found");
            }

                Console.ReadKey();
        }
        private static void print(Stack<int> stack)
        {
            foreach (int item in stack)

            {
                Console.WriteLine(item);
            }
        }
    }
}
