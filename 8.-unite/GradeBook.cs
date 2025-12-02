using System;

class GradeBook
{
    private int[,] grades; 

    public string CourseName { get; }

    public GradeBook(string name, int[,] gradesArray)
    {
        CourseName = name;
        grades = gradesArray;
    }

    public void DisplayMessage()
    {
        Console.WriteLine($"Welcome to the grade book for\n{CourseName}!\n");
    }

    public void ProcessGrades()
    {
        OutputGrades();

        Console.WriteLine($"\nLowest grade in the grade book is {GetMinimum()}" +
                          $"\nHighest grade in the grade book is {GetMaximum()}\n");

        OutputBarChart();
    }

    public int GetMinimum()
    {
        int lowGrade = grades[0, 0];

        foreach (var grade in grades)
        {
            if (grade < lowGrade)
            {
                lowGrade = grade;
            }
        }

        return lowGrade;
    }

    public int GetMaximum()
    {
        int highGrade = grades[0, 0];

        foreach (var grade in grades)
        {
            if (grade > highGrade)
            {
                highGrade = grade;
            }
        }

        return highGrade;
    }

    public double GetAverage(int student)
    {
        int gradeCount = grades.GetLength(1);
        double total = 0.0;

        for (int exam = 0; exam < gradeCount; ++exam)
        {
            total += grades[student, exam];
        }

        return total / gradeCount;
    }

    public void OutputBarChart()
    {
        Console.WriteLine("Overall grade distribution:");

        int[] frequency = new int[11];

        foreach (var grade in grades)
        {
            ++frequency[grade / 10];
        }

        for (int i = 0; i < frequency.Length; ++i)
        {
            if (i == 10)
                Console.Write("  100: ");
            else
                Console.Write($"{i * 10:D2}-{i * 10 + 9:D2}: ");

            for (int j = 0; j < frequency[i]; ++j)
                Console.Write("*");

            Console.WriteLine();
        }
    }

    public void OutputGrades()
    {
        Console.WriteLine("The grades are:\n");
        Console.Write("            ");

        for (int test = 0; test < grades.GetLength(1); ++test)
        {
            Console.Write($"Test {test + 1}  ");
        }

        Console.WriteLine("Average");

        for (int student = 0; student < grades.GetLength(0); ++student)
        {
            Console.Write($"Student {student + 1,2}");

            for (int grade = 0; grade < grades.GetLength(1); ++grade)
            {
                Console.Write($"{grades[student, grade],8}");
            }

            Console.WriteLine($"{GetAverage(student),9:F}");
        }
    }
}
