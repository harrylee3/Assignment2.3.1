// Write a console application to create a text file and save your basic details like name, age, address ( use dummy data). 
//Read the details from same file and print on console.

//Including necessary namespace for file operations
using Assignment2._3._1;
using System.IO;

// Writing text to a file
string filePath = "myFile.txt";
/*string content = """
    Name: John Smith
    Age: 30
    Address: 123 Main St, Anytown, USA 46538
    """;
File.WriteAllText(filePath, content); //Creates/overwrites the file
Console.WriteLine($"Content written to {filePath}!\n");

// Reading text from a file
if (File.Exists(filePath))
{
    string readContent = File.ReadAllText(filePath);
    Console.WriteLine($"Content read from {filePath}:\n{readContent}");
}
else
{
    Console.WriteLine($"File {filePath} does not exist.");
}

 private static string GetRequiredString(string prompt)
    {
        string? input;
        do
        {
            Console.Write(prompt);
            input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        } while (string.IsNullOrWhiteSpace(input));
        return input;
    }
error handling for  a single char in a string
if (string.IsNullOrEmpty(symbol) || symbol.Length != 1)
{
    Console.WriteLine("Please enter a single character/symbol.");
    return;
}

error handling for positive integer
if (!int.TryParse(Console.ReadLine(), out width) || width <= 0)
{
    Console.WriteLine("Please enter a positive integer for the width.");
    return;
}
 */

bool continueProgram = true;

do
{

    Console.WriteLine("""
        Please enter an option:
        -----------------------
        1 - Create New User
        2 - Display User Details
        3 - End Program
        """);

    string? menuSelection = Console.ReadLine();
    Console.WriteLine();

    switch (menuSelection)
    {
        case "1":
            User user = new User();
            Console.Write("Enter User ID: ");
            user.id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter User First Name: ");
            user.firstName = Console.ReadLine();
            Console.Write("Enter User Last Name: ");
            user.lastName = Console.ReadLine();
            Console.Write("Enter User Age: ");
            user.age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter User Address: ");
            user.address = Console.ReadLine();
            Console.WriteLine();
            User.WriteDetailsToFile(user, filePath);
            break;
        case "2":
           User.ReadDetailsFromFile(filePath);
            break;
        case "3":
            continueProgram = false;
            break;
        default:
            Console.WriteLine("Invalid selection!");
            break;
    }

} while (continueProgram);
