using System;

class Program
{
    static void Main(string[] args)
    {
        // person objects
        Person p1 = new Person(
            "Bohdan",
            "Iliuk",
            new DateTime(2006, 3, 25)
        );

        Person p2 = new Person(
            "Bohdan",
            "Iliuk",
            new DateTime(2006, 3, 25)
        );

        Console.WriteLine("PERSON CHECK");
        Console.WriteLine(
            $"ReferenceEquals: " +
            $"{ReferenceEquals(p1, p2)}"
        );

        Console.WriteLine(
            $"Equals: {p1.Equals(p2)}"
        );

        Console.WriteLine(
            $"== : {p1 == p2}"
        );

        Console.WriteLine(
            $"!= : {p1 != p2}"
        );

        Console.WriteLine(
            $"Hash1: {p1.GetHashCode()}"
        );

        Console.WriteLine(
            $"Hash2: {p2.GetHashCode()}"
        );

        Console.WriteLine();

        // create student
        Student student = new Student(
            p1,
            Education.Bachelor,
            311
        );

        // add tests
        student.AddTests(
            new Test("Algorithms", true),
            new Test("Databases", true),
            new Test("Physics", false)
        );

        // add exams
        student.AddExams(
            new Exam(
                "Algorithms",
                5,
                new DateTime(2025, 5, 10)
            ),

            new Exam(
                "Databases",
                4,
                new DateTime(2025, 5, 12)
            ),

            new Exam(
                "Math",
                2,
                new DateTime(2025, 5, 15)
            )
        );

        Console.WriteLine("FULL INFO");
        Console.WriteLine(student);

        Console.WriteLine();

        // deep copy
        Student copiedStudent =
            (Student)student.DeepCopy();

        student.AddTests(
            new Test("Programming", true)
        );

        Console.WriteLine("ORIGINAL");
        Console.WriteLine(student);

        Console.WriteLine();

        Console.WriteLine("COPY");
        Console.WriteLine(copiedStudent);

        Console.WriteLine();

        // exception check
        try
        {
            Student invalidStudent =
                new Student(
                    p1,
                    Education.Master,
                    99
                );
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("EXCEPTION");
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine();

        // indexer check
        Console.WriteLine("INDEXER");

        Console.WriteLine(
            $"Master: " +
            $"{student[Education.Master]}"
        );

        Console.WriteLine(
            $"Bachelor: " +
            $"{student[Education.Bachelor]}"
        );

        Console.WriteLine(
            $"SecondEducation: " +
            $"{student[Education.SecondEducation]}"
        );

        Console.WriteLine();

        // exams with grade > value
        Console.WriteLine("EXAMS > 3");

        foreach (
            Exam exam
            in student.GetExamsWithGradeHigher(3)
        )
        {
            Console.WriteLine(exam);
        }

        Console.WriteLine();

        // passed tests and exams
        Console.WriteLine(
            "PASSED TESTS AND EXAMS"
        );

        foreach (
            object item
            in student.GetPassedExamsAndTests()
        )
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();

        // passed tests with exams
        Console.WriteLine(
            "PASSED TESTS WITH PASSED EXAMS"
        );

        foreach (
            Test test
            in student.GetPassedTestsWithExams()
        )
        {
            Console.WriteLine(test);
        }

        Console.WriteLine();

        // subjects in tests and exams
        Console.WriteLine(
            "SUBJECTS IN TESTS AND EXAMS"
        );

        foreach (string subject in student)
        {
            Console.WriteLine(subject);
        }

        Console.WriteLine();

        // all tests and exams
        Console.WriteLine(
            "ALL TESTS AND EXAMS"
        );

        foreach (
            object item
            in student.GetAllExamsAndTests()
        )
        {
            Console.WriteLine(item);
        }
    }
}