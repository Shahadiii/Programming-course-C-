using System;
using System.IO;
using System.Collections.Generic;

Dictionary<string, int> frekvens = new Dictionary<string, int>();
StreamReader reader = new StreamReader("C:\\Users\\ponpo\\Downloads\\Tenta_uppgift17 (1).csv");

string? line;               // den kan innehålla string eller null (?)

while((line = reader.ReadLine()) != null)
{
    string [] res = line.Split(',');
    
    foreach(string value in res)
    {
        string values = value.Trim();

        if (frekvens.ContainsKey(values))
        {
            frekvens[values]++;
        }
        else
        {
            frekvens.Add(values, 1);
        }  
    }
}
reader.Close();
Console.WriteLine("Frekvenstabell: ");
foreach(var post in frekvens)
{
    Console.WriteLine(post.Key + ": " + post.Value);
}

