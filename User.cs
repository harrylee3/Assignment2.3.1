using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2._3._1
{
    internal class User
    {
        public int id { get; set; }
        public int age { get; set; }
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? address { get; set; }

        static public void WriteDetailsToFile(User user, string filePath)
        {
            string content = $"""
                ID: {user.id}
                Name: {user.firstName} {user.lastName}
                Age: {user.age}
                Address: {user.address}
                """;
            // If the file exists, append the content; otherwise, create a new file and write the content
            if (File.Exists(filePath))
            {
                using (StreamWriter sw = File.AppendText(filePath))
                {
                    sw.WriteLine(content);
                }
                Console.WriteLine($"Content added to {filePath}!\n");
            }
            else
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    sw.WriteLine(content);
                }
                Console.WriteLine($"File {filePath} created and content written!\n");
            }
        }

        static public void ReadDetailsFromFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                using (StreamReader sr = File.OpenText(filePath))
                {
                    string? outputString = "";
                    while ((outputString = sr.ReadLine()) != null)
                    {
                        Console.WriteLine(outputString);
                    }
                }
            }
            else
            {
                Console.WriteLine($"File {filePath} does not exist.");
            }
        }

    }
}
