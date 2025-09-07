namespace MyFirstProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Victoria Lindén .NET25


            int myNumber = 4;

             if (myNumber > 10) 
                            Console.WriteLine("Talet är stort!");
            
            else
            {
                Console.WriteLine("Oj. Lågt tal!");

                //my smal problems i run on this task was that i kept forgetting to end with ; or }. 

                
                
                //Next task is to ask the user for their name and greet them by name.
                
                Console.Write("Vad heter du? ");

                string namn = Console.ReadLine();  //i want to save the name as an variable

                Console.WriteLine("Hej " + namn + "!"); //greet the user by name


                //last task - loop
                //I use the same variable for my number as before.

                for (int i = 0; i <= myNumber; i++)
                    Console.WriteLine(i);

                /* i want my loop to start from zero and from then continue from low countdown. Each time the loop runs, 
                 i++ increases by 1. */
            }
        }
    }
}
