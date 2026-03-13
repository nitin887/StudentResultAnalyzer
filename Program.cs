/*
🔥 LINQ MINI PROJECT

Student Result Analyzer

Filter toppers

Group by grade

Calculate averages

Display formatted result
*/
using System.Data;

class Student
{
    public int Id;
    public string ? Name ;
    public  double Grade;

    public Student(int id,string? name,double grade)
    {
        Id=id;
        Name=name;
        Grade=grade;
    }
}
class Program
{ 
 
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>
        {
            new Student(1,"nitin",98),
            new Student(2,"rakesh",99),
            new Student(3,"premanand",78),
            new Student(4,"riyal",45)
            
        };
        var topper=students.Where(s=>s.Grade>90);
        foreach(var result in topper)
        {
            Console.WriteLine($"topper:{result.Name}");
        }
        var groupByGrade = students.GroupBy(s =>
        {
            if(s.Grade>=90) return "Distinction";
            if(s.Grade>=70) return "pass";
            return "fail"; 
            
        }
        );
        foreach(var result in groupByGrade)
        {
            Console.WriteLine($"{result.Key}");
            foreach (var data in result)
            {
             Console.WriteLine($"{data.Name}-{data.Grade}");
                
            }
        }
        double avg=students.Average(s=>s.Grade);
        Console.WriteLine($"average:{avg}");
        var top=students.OrderByDescending(s=>s.Grade).Take(2);
        foreach(var result in top)
        {
            Console.WriteLine($"{result.Name}");
        }
        

        
    }
}
