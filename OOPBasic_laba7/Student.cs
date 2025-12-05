internal class Student
{
    string? name;
    int age;
    string? group;


    public Student() { name = "Неизвестно"; age = 18; group = "Неизвестно"; }
    public Student(string yorName) { name = yorName; age = 18; group = "Неизвестно"; }
    public Student(string yorName, int yourAge) { name = yorName; age = yourAge; group = "Неизвестно"; }
    public Student(string yorName, int yourAge, string yourGroup) { name = yorName; age = yourAge; group = yourGroup; }


    //    public Student() {
    //        Console.WriteLine("Создание объкта Студент");
    //        name = "Неизвестно";
    //        age = 18;
    //        group = "Неизвестно";
    //}
    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {name}, Возраст: {age}, Группа: {group}");
    }
    public bool IsAdult()
    {
        return age >= 18;
    }
    static void Main(string[] args)
    {
        Console.WriteLine("Hello world!");
        Student denis = new Student();
        denis.name = "Denis";
        denis.age = 18;
        denis.group = "ISP-232";
        denis.PrintInfo();
        Console.WriteLine(denis);
        Console.WriteLine($"Студент {denis.name} совершеннолетний - {denis.IsAdult()}");

        Student student = new();
        Student anton = student;
        anton.PrintInfo();



    }
}