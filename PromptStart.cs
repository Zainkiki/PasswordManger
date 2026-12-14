
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Transactions;
using System.Linq;

namespace PasswordManger
{
    public static class PromptStart
    {
        private static readonly string filePath = "passwords.json";

        public static void StartMenu()
        {
            string choice;
            string currentPassword = "";

            do
            {
                Console.Clear();
                Console.WriteLine("Please select an option:");
                Console.WriteLine("1. Generate a new password");
                Console.WriteLine("2. Save generated password");
                Console.WriteLine("3. View saved passwords");
                Console.WriteLine("4. Clear all saved passwords");
                Console.WriteLine("5. Delete a password by ID");
                Console.WriteLine("0. Exit");

                choice = Console.ReadLine() ?? "0";

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        currentPassword = GeneratePassword.RandomCombine(16);
                        Console.WriteLine($"Your generated password: {currentPassword}");
                        break;

                    case "2":
                        if (string.IsNullOrEmpty(currentPassword))
                        {
                            Console.WriteLine("No password has been generated yet. Please generate a password first!");
                            break;
                        }

                        Console.WriteLine("Please enter the username:");
                        string userName = Console.ReadLine() ?? "";

                        Console.WriteLine("Please enter the website name:");
                        string websiteName = Console.ReadLine() ?? "";

                        Console.WriteLine("Please enter the email address:");
                        string email = Console.ReadLine() ?? "";

                        Console.WriteLine("Add a note (optional):");
                        string note = Console.ReadLine() ?? "";

                        List<PasswordEntry> passwords = new List<PasswordEntry>();

                        if (File.Exists(filePath))
                        {
                            string existingJson = File.ReadAllText(filePath);

                            passwords = JsonSerializer.Deserialize<List<PasswordEntry>>(existingJson)
                                        ?? new List<PasswordEntry>();
                        }

                        int newID = passwords.Count > 0
                            ? passwords.Max(entry => entry.ID) + 1
                            : 1;

                        PasswordEntry newEntry = new PasswordEntry
                        {
                            ID = newID,
                            Password = currentPassword,
                            Username = userName,
                            Website = websiteName,
                            Email = email,
                            Note = note
                        };

                        passwords.Add(newEntry);

                        string json = JsonSerializer.Serialize(
                            passwords,
                            new JsonSerializerOptions { WriteIndented = true }
                        );

                        File.WriteAllText(filePath, json);

                        Console.WriteLine("Password successfully saved!");

                        currentPassword = "";
                        break;

                    case "3":
                        if (File.Exists(filePath))
                        {
                            string savedJson = File.ReadAllText(filePath);

                            List<PasswordEntry> savedPasswords =
                                JsonSerializer.Deserialize<List<PasswordEntry>>(savedJson)
                                ?? new List<PasswordEntry>();

                            foreach (PasswordEntry entry in savedPasswords)
                            {
                                Console.WriteLine("-------------------------");
                                Console.WriteLine($"ID: {entry.ID}");
                                Console.WriteLine($"Password: {entry.Password}");
                                Console.WriteLine($"Username: {entry.Username}");
                                Console.WriteLine($"Website: {entry.Website}");
                                Console.WriteLine($"Email: {entry.Email}");
                                Console.WriteLine($"Note: {entry.Note}");
                                Console.WriteLine("-------------------------");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No saved passwords were found.");
                        }
                        break;

                    case "4":
                        Console.WriteLine("You are about to delete all saved passwords.");
                        Console.WriteLine("Are you sure you want to continue?");
                        Console.WriteLine("1. Yes, clear all passwords");
                        Console.WriteLine("2. No, go back");

                        string pick = Console.ReadLine() ?? "0";

                        while (pick != "1" && pick != "2")
                        {
                            Console.WriteLine("\nInvalid selection. Please try again.");
                            Console.WriteLine("1. Yes, clear all passwords");
                            Console.WriteLine("2. No, go back");

                            pick = Console.ReadLine() ?? "0";
                        }

                        if (pick == "1")
                        {
                            File.WriteAllText(filePath, "[]");
                            Console.WriteLine("All saved passwords have been successfully deleted.");
                        }
                        else if (pick == "2")
                        {
                            Console.WriteLine("Operation cancelled.");
                        }
                        break;

                    case "5":
                        if (File.Exists(filePath))
                        {
                            string savedJson = File.ReadAllText(filePath);

                            var passwordEntry =
                                JsonSerializer.Deserialize<List<PasswordEntry>>(savedJson);

                            Console.WriteLine("Please enter the ID of the password you want to delete.");
                            int.TryParse(Console.ReadLine(), out int passwordID);

                            var newJsonString = JsonSerializer.Serialize(
                                passwordEntry.Where(entry => entry.ID != passwordID)
                            );

                            File.WriteAllText(filePath, newJsonString);
                        }
                        break;

                    case "0":
                        Console.WriteLine("Thank you for using Password Manager. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nPress any key to return to the main menu...");
                    Console.ReadKey();
                }

            } while (choice != "0");
        }
    }
}
