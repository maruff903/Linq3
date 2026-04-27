var students = new List<Student>
{
    new Student { Id = 1, Name = "Ali", Group = "A", Age = 18, Grade = 91, IsActive = true },
    new Student { Id = 2, Name = "Sara", Group = "B", Age = 20, Grade = 85, IsActive = true },
    new Student { Id = 3, Name = "John", Group = "A", Age = 19, Grade = 73, IsActive = false },
    new Student { Id = 4, Name = "Anna", Group = "C", Age = 22, Grade = 95, IsActive = true },
    new Student { Id = 5, Name = "Mike", Group = "B", Age = 17, Grade = 60, IsActive = false },
    new Student { Id = 6, Name = "Ibrohim", Group = "A", Age = 21, Grade = 88, IsActive = true }
};

//1.
var result1 = students
    .OrderBy(s => s.Name)
    .ToList();

//2.
var result2 = students
    .OrderByDescending(s => s.Grade)
    .ToList();

//3.
 var result3 = students
    .OrderBy(s => s.Group)
    .ThenBy(s => s.Age)
    .ToList();

//4.

var result4 = students
    .GroupBy(s => s.Group)
    .Select(g => new
    {
        Group = g.Key,
        Students = g.ToList()
    });

//5.
var result5 = students
    .GroupBy(s => s.Group)
    .Select(g => new
    {
        Group = g.Key,
        AverageGrade = g.Average(s => s.Grade)
    });

//6.
var result6 = students
    .MaxBy(s => s.Grade);

//7.

var result7 = students
    .MinBy(s => s.Age);

//8.
var result8 = students
    .Any(s => s.Grade < 50);

//9.
var result9 = students
    .All(s => s.Age >= 16);

//10.
var result10 = students
    .OrderByDescending(s => s.Grade)
    .Skip(1)
    .Take(3)
    .ToList();



