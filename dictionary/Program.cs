using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        Dictionary<int, string> studentDictionary = new Dictionary<int, string>();

        studentDictionary.Add(1, "Alice");
        studentDictionary.Add(2, "Bob");
        studentDictionary.Add(3, "Charlie");

        Console.WriteLine("student with ID 1:"+ studentDictionary[1]);
        Console.WriteLine("student with ID 2:"+ studentDictionary[2]);
        Console.WriteLine("student with ID 3:"+ studentDictionary[3]);
        /*
        foreach(string student in studentDictionary.Values)
        {
        
            Console.WriteLine(student);
        }

        foreach (int key in studentDictionary.Keys)
        {
            Console.WriteLine(key);
        }*/
        foreach(KeyValuePair<int,string>student in studentDictionary)
        {
            Console.WriteLine($"ID:{student.Key},Name:{student.Value}");
        }

        bool hasKey=studentDictionary.ContainsKey(2);
        Console.WriteLine("Dictionary has key 2:"+hasKey);

        bool hasValue=studentDictionary.ContainsValue("David");
        Console.WriteLine("Dictionary has value David:"+hasValue);

        studentDictionary.Remove(2);
        foreach(string name in studentDictionary.Values)
        {
            Console.WriteLine(name);
        }

        int count = studentDictionary.Count;
        Console.WriteLine("Number of key/value pairs is " + count);

        studentDictionary.Clear();
        Console.WriteLine("the key value pairs in dictionary are: ");
        foreach(KeyValuePair<int,string> student in studentDictionary)
        {
            Console.WriteLine($"ID:{student.Key},Name:{student.Value}");
        }
    }
}
