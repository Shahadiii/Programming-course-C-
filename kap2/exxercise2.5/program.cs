using System.Collections.Generic;
using System;
//uppgift 2.5
class Student : IComparable<Student>{

    private string name;
    private int age;
    //IComparable<Student> ;
    public string Name
    {
        get{return name;}
        set{name = value;}
    }

    public int Age
    {
        get{return age;}
        set{age = value;}
    }
    public Student(string name, int age)
    {
        this.name = name;
        this.age = age;
    } 

//metoden bestämmer  hur jämförelsen går till
    public int CompareTo(Student another)
    {
        int res = this.Name.CompareTo(another.Name);

        if(res == 0)
        {
            return this.Age.CompareTo(another.Age);
        }

        return res;
    }
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();
        students.Add(new Student("Anna", 19)); 
        students.Add(new Student("Linn", 29)); 
        students.Add(new Student("John", 25));
        students.Add(new Student("Erik", 35));  
    
    Console.WriteLine("Ursprunglig ordning: ");

    foreach(Student s in students)
    {
        Console.WriteLine(s.Name + " " + s.Age);
    }
    students.Sort();

    Console.WriteLine("\nSorterad efter namn:");

    foreach(Student s in students)
        {
            Console.WriteLine(s.Name + " " + s.Age);
        }
        students.Sort(new SortByAge());

        Console.WriteLine("\nSorterad efter ålder:");
        foreach(Student s in students)
        {
            Console.WriteLine(s.Name + " " + s.Age);
        }
    }

    

}


class SortByAge : IComparer<Student>
{
    public int Compare(Student x, Student y)
    {
        return x.Age.CompareTo(y.Age);
    }
}
