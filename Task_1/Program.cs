
int[] grades = new int[5];

for (int i = 0; i < grades.Length; i++)
{
    Console.Write("Enter grade " + (i + 1) + ": ");
    grades[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Grades:");

foreach (int grade in grades)
{
    Console.WriteLine(grade);
}