namespace task_tracker
{
    internal class Program
    {
        static string[] tasks = new string[100];
        static int taskIndex = 0;

        static void Main(string[] args)
        {
            //welcome user 
            
            Console.WriteLine("Welcome to my task tracker");
            while (true)
            {
                Console.WriteLine("-------------------------------------------------------");
                Console.WriteLine("Chose from 1 to 5");
                Console.WriteLine("1. Add task      2. View all tasks");
                Console.WriteLine("3. Mark task complete        4. Remove task");
                Console.WriteLine("5. Exit");
    
                string userChoise = Console.ReadLine();

                switch (userChoise)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        ViewTasks();
                        break;
                    case "3":
                        MarkComplete();
                        break;
                    case "4":
                        RemoveTask();
                        break;
                    case "5":
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("please enter number from 1 to 5");
                        break;

                }

            }


        }


        private static void AddTask()
        {
            Console.WriteLine("enter task title");
            string taskName = Console.ReadLine();
            tasks[taskIndex] = taskName;
            Console.WriteLine("task added");
            taskIndex++;
        }
        private static void ViewTasks()
        {
            Console.WriteLine("Task list :");
            for (int i = 0; i < taskIndex; i++)
            {
                Console.WriteLine($"{i+1}. {tasks[i]}");
            }
        }
        private static void MarkComplete()
        {
            Console.WriteLine("enter the number of the task you want to mark");
            ViewTasks();
            int tasknumber=Convert.ToInt32(Console.ReadLine())-1;
            tasks[tasknumber]=tasks[tasknumber]+"__completed";
            
        }
        private static void RemoveTask()
        {
            Console.WriteLine("enter the number of the task you want to mark");
            ViewTasks();
            int tasknumber = Convert.ToInt32(Console.ReadLine()) - 1;
            tasks[tasknumber] = string.Empty;

        }

    }
}
