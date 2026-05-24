using System;
using System.Collections;

public class StudentEnumerator : IEnumerator
{
    private ArrayList subjects;
    private int position = -1;

    public StudentEnumerator(
        ArrayList tests,
        ArrayList exams
    )
    {
        subjects = new ArrayList();

        foreach (Test test in tests)
        {
            foreach (Exam exam in exams)
            {
                if (test.Subject == exam.Subject &&
                    !subjects.Contains(test.Subject))
                {
                    subjects.Add(test.Subject);
                }
            }
        }
    }

    public object Current => subjects[position]!;

    public bool MoveNext()
    {
        position++;

        return position < subjects.Count;
    }

    public void Reset()
    {
        position = -1;
    }
}