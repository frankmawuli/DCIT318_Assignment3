using System;
using System.Collections.Generic;
using System.IO;


public class InvalidScoreFormatException : Exception
{
    public InvalidScoreFormatException(string message) : base(message) { }
}

public class MissingFieldException : Exception
{
    public MissingFieldException(string message) : base(message) { }
}


public class Student
{
    public int Id;
    public string FullName;
    public int Score;

    public Student(int id, string fullName, int score)
    {
        Id = id;
        FullName = fullName;
        Score = score;
    }

    public string GetGrade()
    {
        if (Score >= 80 && Score <= 100) return "A";
        if (Score >= 70) return "B";
        if (Score >= 60) return "C";
        if (Score >= 50) return "D";
        return "F";
    }

    public override string ToString()
    {
        return $"{FullName} (ID: {Id}): Score = {Score}, Grade = {GetGrade()}";
    }
}


public class StudentResultProcessor
{
    public List<Student> ReadStudentsFromFile(string inputFilePath)
    {
        List<Student> students = new List<Student>();

        using (StreamReader reader = new StreamReader(inputFilePath))
        {
            string line;
            int lineNumber = 0;

            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                string[] parts = line.Split(',');

                if (parts.Length != 3)
                    throw new MissingFieldException($"Line {lineNumber}: Missing fields. Found {parts.Length} fields instead of 3.");

                try
                {
                    int id = int.Parse(parts[0].Trim());
                    string name = parts[1].Trim();
                    if (string.IsNullOrWhiteSpace(name))
                        throw new MissingFieldException($"Line {lineNumber}: Name is missing or empty.");

                    if (!int.TryParse(parts[2].Trim(), out int score))
                        throw new InvalidScoreFormatException($"Line {lineNumber}: Score '{parts[2]}' is not a valid integer.");

                    if (score < 0 || score > 100)
                        throw new InvalidScoreFormatException($"Line {lineNumber}: Score '{score}' is out of range (0–100).");

                    students.Add(new Student(id, name, score));
                }
                catch (FormatException)
                {
                    throw new InvalidScoreFormatException($"Line {lineNumber}: ID is not in the correct numeric format.");
                }
            }
        }

        return students;
    }

    public void WriteReportToFile(List<Student> students, string outputFilePath)
    {
        using (StreamWriter writer = new StreamWriter(outputFilePath))
        {
            foreach (var student in students)
            {
                writer.WriteLine(student.ToString());
            }
        }
    }
}


class Program
{
    static void Main(string[] args)
    {
        string inputFile = "students.txt";  // Example input file
        string outputFile = "report.txt";   // Example output file

        StudentResultProcessor processor = new StudentResultProcessor();

        try
        {
            var students = processor.ReadStudentsFromFile(inputFile);
            processor.WriteReportToFile(students, outputFile);

            Console.WriteLine($"Report successfully generated in '{outputFile}':\n");
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Error: Input file not found.");
        }
        catch (InvalidScoreFormatException ex)
        {
            Console.WriteLine($"Invalid Score Format Error: {ex.Message}");
        }
        catch (MissingFieldException ex)
        {
            Console.WriteLine($"Missing Field Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected Error: {ex.Message}");
        }
    }
}
