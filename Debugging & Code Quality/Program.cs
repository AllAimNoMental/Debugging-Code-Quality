class program
{
    static void Main(string[] args)
    {
        List<student_data> DATA = new List<student_data>()
        {
            new student_data("alice", new List<int> { 90, 80, 70 }),
            new student_data("bob", new List<int> { 60, 75, 85 }),
            new student_data("charlie", new List<int> { 100, 90, 95 }),
            new student_data("daisy", new List<int> { 50, 40, 30 })
        };

        printStuff(DATA);
    }

    static void printStuff(List<student_data> studentList)
    {
        Console.WriteLine("avg: " + doCalc(studentList));
        Console.WriteLine("top: " + HighestGrade(studentList).StudentName);
        Console.WriteLine("pass: " + howManyPass(studentList));

        Console.WriteLine("\ninfo:");
        foreach (var student in studentList)
        {
            Console.WriteLine(student.StudentName + " -> " + student.Average() + " (" + grade(student.Average()) + ")");
        }
    }

    static double doCalc(List<student_data> calcAverageList)
    {
        double average = 0;

        foreach (var Student in calcAverageList)
        {
            average += Student.Average();
        }

        return average / calcAverageList.Count;
    }
    // double problem again becasue the average could be a decimal and also we were casting the student average as a int and the student average needs to be double

    static student_data HighestGrade(List<student_data> list)
    {
        student_data bestOne = list[0];

        foreach (var student in list)
        {
            //double student1 = student.Average();
            //double student2 = bestOne.Average();
            if (student.Average() > bestOne.Average()) 
            {
                bestOne = student;
            }
        }

        return bestOne;
    }
    //the semicolon was making the if statement to dont work becasue it was ending the condition on there and just aaplying the bestOne = student without taking in consideration the condition
    static int howManyPass(List<student_data> list)
    {
        int tracker = 0;

        foreach (var student in list)
        {
            if (IfPass(student.Average()))
            {
                tracker++;
            }
        }

        return tracker;
    }

    static bool IfPass(double grade)
    {
        if (grade > 60)
        {
            return true;
        }

        return false;
    }

    static string grade(double grade)
    {
        if (grade >= 90) return "A";
        if (grade >= 80) return "B";
        if (grade >= 70) return "C";
        if (grade >= 60) return "D";
        return "F";
    }
}

class student_data
{
    public string StudentName;
    public List<int> Grade;

    public student_data(string name, List<int> scores)
    {
        StudentName = name;
        Grade = scores;
    }

    public double Average()
    {
        double total = 0;

        for (int i = 0; i < Grade.Count; i++)
        {
            total += Grade[i];
        }

        return total / Grade.Count;
    }
    // -1 causing problem because it was make the addtion wrong
    // also the total variable when u were saving the total was wrong because it was int and the division and the final result could be a decimal so we need something to handle it and that is the double
}

// Changing the names help to undestand better what is the point of the method and what are those variables for , so having descriptives name is important also the break point help to see what going inside the logic of the code that also help you a lot to undestand everything 