namespace School
{
    internal class Program
    {
        static void Main(string[] args)
        {
            School all = FileManager.Readfile("students.csv");
            foreach (Student item in all.students)
            {
                Console.WriteLine(item);
            }
        }
    }
}
