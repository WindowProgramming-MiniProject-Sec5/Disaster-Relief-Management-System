using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Runtime.Remoting.Channels;
/*
 * Lab Exam 5: Binary Files, String Streams & File/Directory Management
Coverage: Chapter 5 (BinaryWriter, BinaryReader, StringWriter, StringReader, DirectoryInfo, FileInfo, File.Copy, File.Move, File.Delete)
Application Type: C# Console Application
Total Marks: 20
Scenario
Create a System Error Log & Backup Utility that manages directories, stores binary error logs, processes multi-line strings in memory, and backs up files.
Tasks
1.	Use DirectoryInfo to check if a folder (e.g., D:\LabBackup) exists; if it exists, display Name, FullName, CreationTime, and LastAccessTime; otherwise, create it.
2.	Inside that directory, use BinaryWriter to create errorlog.bin and store at least 3 records containing an Error Code (string), Error Message (string), Severity Level (int), and IsResolved (bool).
3.	Read and display the exact typed values from errorlog.bin using BinaryReader (ReadString(), ReadInt32(), ReadBoolean()).
4.	Use StringWriter (with StringBuilder) and StringReader (Peek(), ReadLine()) to format a summary report in memory and print it line-by-line with line numbers.
5.	Use FileInfo and static File methods (File.Copy, File.Move, File.Delete) to duplicate the log file, move the copy to a subfolder, and prompt the user ('y') to delete a temporary test file safely.
Marking Scheme (20 Marks)
•	DirectoryInfo existence check, creation, and metadata display: 4 Marks
•	BinaryWriter and BinaryReader accurate binary write/read operations: 5 Marks
•	StringWriter (StringBuilder) and StringReader line-by-line numbering: 4 Marks
•	FileInfo and File.Copy / File.Move / File.Delete operations with user confirmation: 4 Marks
•	Error handling and group demonstration: 3 Marks
*/

namespace ex1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // 1. DirectoryInfo
                string path = @"C:\folder";

                DirectoryInfo dir = new DirectoryInfo(path);

                if (dir.Exists)
                {
                    Console.WriteLine("Directory already exists");
                    Console.WriteLine("Name: " + dir.Name);
                    Console.WriteLine("Full Name: " + dir.FullName);
                    Console.WriteLine("Creation Time: " + dir.CreationTime);
                    Console.WriteLine("Last Access Time: " + dir.LastAccessTime);
                }
                else
                {
                    dir.Create();
                    Console.WriteLine("Directory created successfully");
                }

                // 2. BinaryWriter - Write error records

                string file = @"C:\folder\errorlog.bin";

                using (BinaryWriter writer = new BinaryWriter(
                    File.Open(file, FileMode.Create)))
                {
                    writer.Write("E001");
                    writer.Write("File Not Found");
                    writer.Write(1);
                    writer.Write(false);

                    writer.Write("E002");
                    writer.Write("Access Denied");
                    writer.Write(2);
                    writer.Write(true);

                    writer.Write("E003");
                    writer.Write("Database Connection Failed");
                    writer.Write(3);
                    writer.Write(false);
                }

                Console.WriteLine("\nBinary File Created Successfully!");

                // 3. BinaryReader - Read error records

                using (BinaryReader reader = new BinaryReader(
                    File.Open(file, FileMode.Open)))
                {
                    Console.WriteLine("\n--- ERROR LOG RECORDS ---");

                    while (reader.BaseStream.Position <
                           reader.BaseStream.Length)
                    {
                        string code = reader.ReadString();
                        string message = reader.ReadString();
                        int severity = reader.ReadInt32();
                        bool resolved = reader.ReadBoolean();

                        Console.WriteLine("Error Code: " + code);
                        Console.WriteLine("Error Message: " + message);
                        Console.WriteLine("Severity Level: " + severity);
                        Console.WriteLine("Is Resolved: " + resolved);
                        Console.WriteLine("-------------------------");
                    }
                }

                // 4. StringWriter and StringReader

                StringBuilder sb = new StringBuilder();

                using (StringWriter writer = new StringWriter(sb))
                {
                    writer.WriteLine("SYSTEM ERROR SUMMARY");
                    writer.WriteLine("Total Errors: 3");
                    writer.WriteLine("Error E001: File Not Found");
                    writer.WriteLine("Error E002: Access Denied");
                    writer.WriteLine("Error E003: Database Connection Failed");
                }

                Console.WriteLine("\n--- SUMMARY REPORT ---");

                using (StringReader reader = new StringReader(sb.ToString()))
                {
                    int count = 0;
                    string line;

                    while (reader.Peek() > -1)
                    {
                        line = reader.ReadLine();
                        count++;

                        Console.WriteLine("Line " + count + ": " + line);
                    }
                }

                // 5. FileInfo

                FileInfo info = new FileInfo(file);

                Console.WriteLine("\n--- FILE INFORMATION ---");
                Console.WriteLine("File Name: " + info.Name);
                Console.WriteLine("Full Name: " + info.FullName);
                Console.WriteLine("Creation Time: " + info.CreationTime);
                Console.WriteLine("Last Access Time: " + info.LastAccessTime);

                // File.Copy

                string copy = @"C:\folder\errorlogCopy.bin";

                File.Copy(file, copy, true);

                Console.WriteLine("\nFile copied successfully!");

                // File.Move

                string subfolder = @"C:\folder\Backup";

                Directory.CreateDirectory(subfolder);

                string destination = subfolder + @"\errorlogCopy.bin";

                if (File.Exists(destination))
                {
                    File.Delete(destination);
                }

                File.Move(copy, destination);

                Console.WriteLine("File moved successfully!");

                // File.Delete with user confirmation

                string temp = @"C:\folder\temp.txt";

                using (StreamWriter sw = new StreamWriter(temp))
                {
                    sw.WriteLine("Temporary test file");
                }

                Console.WriteLine("\nDo you want to delete the temporary file? Press y:");

                char ch = Convert.ToChar(Console.ReadLine());

                if (ch == 'y')
                {
                    if (File.Exists(temp))
                    {
                        File.Delete(temp);
                        Console.WriteLine("Temporary file deleted successfully!");
                    }
                    else
                    {
                        Console.WriteLine("File does not exist!");
                    }
                }
                else
                {
                    Console.WriteLine("File was not deleted.");
                }
            }

            catch (DirectoryNotFoundException e1)
            {
                Console.WriteLine(e1.Message);
            }

            catch (FileNotFoundException e)
            {
                Console.WriteLine(e.Message);
            }

            catch (IOException e2)
            {
                Console.WriteLine(e2.Message);
            }

            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            Console.ReadKey();
        }
    }
}
