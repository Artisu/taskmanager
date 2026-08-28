using System.Text.Json;

namespace TaskManager
{
    class Program
    {
        static void Main()
        {
            // Initialize the task list and load saved tasks if they exist
            List<TodoTask> tasks = [];

            string taskDataPath = "tasks.json";

            if (File.Exists(taskDataPath))
            {
                string loadedData = File.ReadAllText(taskDataPath);

                try
                {
                    tasks = JsonSerializer.Deserialize<List<TodoTask>>(loadedData) ?? [];
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(" - Failed to load data, new file will be created.\n");
                }
            }
            
            TaskMenu();

            // The application menu and sub-menus
            void TaskMenu()
            {
                while (true)
                {
                    SaveData();

                    Console.WriteLine(
                        "1. Add a task\n" +
                        "2. List all tasks\n" +
                        "3. Complete a task\n" +
                        "4. Delete a task\n" +
                        "5. Exit the task manager\n");
                    string? userInput = Console.ReadLine();
                    if (userInput is not null)
                    {
                        switch (userInput)
                        {
                            case "1":
                                Console.Clear();
                                AddTaskMenu();
                                break;
                            case "2":
                                Console.Clear();
                                ListTaskMenu();
                                break;
                            case "3":
                                Console.Clear();
                                CompleteTaskMenu();
                                break;
                            case "4":
                                Console.Clear();
                                DeleteTaskMenu();
                                break;
                            case "5":
                                return;
                            default:
                                Console.Clear();
                                Console.WriteLine("Input a number to choose one of the available options \n");
                                break;
                        }
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("invalid input \n");
                    }
                }
            }

            void AddTaskMenu()
            {
                while (true)
                {
                    Console.WriteLine("Enter the name of a task:");
                    string? task = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(task))
                    {
                        tasks.Add(new TodoTask(task));
                        Console.Clear();
                        return;
                    }

                    Console.Clear();
                    Console.WriteLine(" - You are required to enter a name for a task. \n");
                }
            }

            void ListTaskMenu()
            {
                for (int i = 0; i < tasks.Count; i++)
                {
                    TodoTask task = tasks[i];

                    Console.Write($"{i + 1}. ");

                    if (task.Completed)
                        Console.Write("[X]");
                    else
                        Console.Write("[ ]");

                    Console.WriteLine($" {task.Content}");
                }

                Console.WriteLine("\nPress any button to close task list...");
                Console.ReadKey();
                Console.Clear();
            }

            void CompleteTaskMenu()
            {
                while (true)
                {
                    Console.WriteLine("Enter the id of a task you wish to complete or 'exit' to come back to the menu:");
                    string? input = Console.ReadLine();

                    bool parsed = int.TryParse(input, out int id);

                    if (parsed && id >= 1 && id <= tasks.Count)
                    {
                        tasks[id - 1].Completed = true;
                        Console.Clear();
                        return;
                    }
                    else if (input == "exit")
                    {
                        Console.Clear();
                        return;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine(" - Invalid input or id not found, try again.\n");
                    }
                }
            }

            void DeleteTaskMenu()
            {
                while (true)
                {
                    Console.WriteLine("Enter the id of a task you wish to delete or 'exit' to come back to the menu:");
                    string? input = Console.ReadLine();

                    bool parsed = int.TryParse(input, out int id);

                    if (parsed && id >= 1 && id <= tasks.Count)
                    {
                        tasks.RemoveAt(id - 1);
                        Console.Clear();
                        return;
                    }
                    else if (input == "exit")
                    {
                        Console.Clear();
                        return;
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine(" - Invalid input or id not found, try again.\n");
                    }
                }
            }

            void SaveData()
            {
                string tasksJson = JsonSerializer.Serialize(tasks);
                File.WriteAllText("tasks.json", tasksJson);
            }
        }
    }
}