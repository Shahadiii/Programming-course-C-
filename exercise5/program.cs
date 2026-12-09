using System.Globalization;
using System.IO;
//uppgift 1.4 

String line;

double [] x = new double[10000];  //position
double [] y = new double[10000];  //intensitet
try{
StreamReader reader = new StreamReader("C:\\Users\\ponpo\\Downloads\\matdata_uppgift14.txt");

int i = 0;
int topp = 0;

Console.WriteLine("Skriv värdet på en topp: ");
double max = Convert.ToDouble(Console.ReadLine());

reader.ReadLine();  // vi läser en rad i taget
line = reader.ReadLine();

    while(line != null)
    {
        
        string [] values = line.Split(' ');
        
            x[i] = Convert.ToDouble(values[0], CultureInfo.InvariantCulture);
            y[i] = Convert.ToDouble(values[1], CultureInfo.InvariantCulture);
        i++;
        line= reader.ReadLine();

    }
    for(int j=1; j < i -1; j++) 
    {
        if(y[j-1]< y[j]  && y[j]> y[j + 1])         // här hittar vi vår topp
        {
            if(y[j]>= max)
            {
                topp++; 
            }
           
        }
    }
    
    reader.Close();                                 // stäng filen
    Console.WriteLine("Antalet toppar = " +topp);


}
catch(Exception e)
{
    Console.WriteLine("Exception: " + e.Message);
}
finally 
{
    Console.WriteLine("Executing finally block.");
}