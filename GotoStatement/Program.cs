namespace GotoStatement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Goto Statement
          The C# goto statement is also known jump statement. 
           It is used to transfer control to the other part of the program. It unconditionally jumps to the specified label*/


            Console.WriteLine("Enter your age");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age < 18)
            {
                goto abc;
            }
            else
            {
                Console.WriteLine("You are eligible to vote!");
                goto end;
            }

            abc:
               Console.WriteLine("You are not eligible to vote!");

            end:
            Console.ReadLine();
        }
    }
}
