using System;

namespace ToDoTracker {
    class Program {
        static void Main(string[] arg) {
            List<string> todos = [];

            // Display Menu
            while (true) {
                Console.Clear();
                Console.Write("\n----- ToDo Tracker -----\n1. List ToDos\n2. Add ToDo\n3. Edit ToDo\n4. Delete ToDo\n5. Exit\n\nEnter Choice (1-5): ");
                int choice = int.Parse(Console.ReadLine() ?? "5"); // ?? 4 sets a default value of 4 if s is null

                // Listing ToDos
                if (choice == 1) {
                    Console.WriteLine("\nListing ToDos");
                    if (todos.Count == 0) {
                        Console.WriteLine("No ToDos yet!");
                    }

                    else {
                        for (int i = 0; i < todos.Count; i++) {
                            Console.WriteLine($"ToDo #{i + 1}: {todos[i]}");
                        }
                    }
                }

                // Adding ToDo
                else if (choice == 2) {
                    Console.Write($"\nAdding new ToDo\nWrite ToDo #{todos.Count + 1}: ");
                    string newToDo = Console.ReadLine() ?? "";
                    todos.Add(newToDo);
                }

                // Editing ToDo
                else if (choice == 3) {
                    Console.Write($"\nEditing ToDo\nChoose ToDo #1 to #{todos.Count}: ");
                    int todoNum = int.Parse(Console.ReadLine() ?? "-1");
                    if (todoNum == -1) {
                        Console.WriteLine("Invalid ToDo #!");
                    }

                    else {
                        Console.Write($"Edit ToDo #{todoNum}");
                        string editToDoContent = Console.ReadLine() ?? "";
                        todos[todoNum - 1] = editToDoContent;
                    }
                }
                
                // Deleting ToDo
                else if (choice == 4) {
                    Console.Write($"\nDeleting ToDo\nChoose ToDo #1 to #{todos.Count + 1}: ");
                    int todoNum = int.Parse(Console.ReadLine() ?? "-1");
                    if (todoNum == -1) {
                        Console.WriteLine("Invalid ToDo #!");
                    }

                    else {
                        Console.WriteLine($"ToDo #{todoNum} ({todos[todoNum - 1]}) has been deleted!");
                        todos.RemoveAt(todoNum - 1);
                    }
                }

                // Exit
                else if (choice == 5) {
                    Console.WriteLine("Exiting!");
                    break;
                }

                // Abnormal data
                else {
                    Console.WriteLine("Invalid Input!");
                }

                Console.WriteLine("\nPress any key to continue!");
                Console.ReadKey();
            }
        }
    }
}