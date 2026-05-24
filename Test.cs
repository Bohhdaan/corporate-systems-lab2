using System;

public class Test : IDateAndCopy
{
    public string Subject { get; set; }

    public bool IsPassed { get; set; }

    public DateTime TestDate { get; set; }

    public DateTime Date
    {
        get => TestDate;
        init => TestDate = value;
    }

    public Test()
    {
        Subject = "Programming";
        IsPassed = true;
        TestDate = DateTime.Now;
    }

    public Test(
        string subject,
        bool isPassed
    )
    {
        Subject = subject;
        IsPassed = isPassed;
        TestDate = DateTime.Now;
    }

    public object DeepCopy()
    {
        return new Test(
            Subject,
            IsPassed
        )
        {
            TestDate = TestDate
        };
    }

    public override string ToString()
    {
        return $"Subject: {Subject}, " +
               $"Passed: {IsPassed}";
    }
}