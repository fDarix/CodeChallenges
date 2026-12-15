namespace learningOUt
{
    internal class Program
    {
        static List<string> tasks = new List<string>();
        static List<string> taskCompleted = new List<string>();

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the To-Do APP");
            string command;
            do
            {
                Console.WriteLine("Commands: Add, view, complete, delete, exit");
                Console.Write("Enter a Command:");
                command = Console.ReadLine().ToLower();
                switch (command)
                {
                    case "add":
                        AddTask();
                        break;

                    case "view":
                        ViewTasks(); break;

                    case "complete":
                        CompleteTask(); break;

                    case "completed":
                        viewCompletedTasks(); break;

                    case "delete":
                        DeleteTask();
                        break;
                    
}







            } while (command != "exit");
        }

        private static void DeleteTask()
        {
            if(tasks.Count > 0) {


                ViewTasks();
                Console.WriteLine("Which task would you like to delete?");
                string TaskToDelete = Console.ReadLine();
                int m = int.Parse(TaskToDelete)-1;
                if (TaskToDelete != null)
                {

                    tasks.RemoveAt(m);

                } }
            else { Console.WriteLine("The storage is empty"); }
        }

        static void AddTask()
        {
            Console.WriteLine("Which Task would you like to add:");
            string task = Console.ReadLine();
            if (!string.IsNullOrEmpty(task))
            {
                tasks.Add(task);
                Console.WriteLine($"Task: {task} has been added!");
            }



        }
        static void ViewTasks()
        {
            if (tasks.Count.Equals(0))
            {
                Console.WriteLine("The storage is empty");


            }
            else
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    Console.WriteLine($"{i + 1} {tasks[i]}");

                }
            }




        }

        static void CompleteTask()
        {
            ViewTasks();
            string taskItemToMove;
            Console.WriteLine("Enter the task number you want to complete:");
            if (int.TryParse(Console.ReadLine(), out int taskNumber) && taskNumber > 0 && taskNumber <= tasks.Count)
            {
                Console.WriteLine($"task number: {taskNumber} has been completed and added to the completed list");
                taskNumber = taskNumber - 1;
                taskItemToMove = tasks[taskNumber];
                taskCompleted.Add(taskItemToMove);
                tasks.RemoveAt(taskNumber);

            }
            else { Console.WriteLine("Invalid task number"); }
        }
        static void viewCompletedTasks()
        {
            if (taskCompleted.Count.Equals(0))
            {
                Console.WriteLine("the completed list is empty");
            }
            else
            {
                for (int i = 0; i < taskCompleted.Count; i++)
                {
                    Console.WriteLine($"{i + 1} {taskCompleted[i]}");
                }
            }
        }
    }
}