using System.Globalization;
using System.IO;
//uppgift 1.4 

String line;

double [] x = new double[10000];
double [] y = new double[10000];
try{
StreamReader reader = new StreamReader("C:\\Users\\ponpo\\Downloads\\matdata_uppgift14.txt");

int i = 0;
int topp = 0;

Console.WriteLine("Skriv värdet på en topp: ");
double max = Convert.ToDouble(Console.ReadLine());

reader.ReadLine();
line = reader.ReadLine();

    while(line != null)
    {
        //Console.WriteLine(line);
        string [] values = line.Split(' ');
        
            x[i] = Convert.ToDouble(values[0], CultureInfo.InvariantCulture);
            y[i] = Convert.ToDouble(values[1], CultureInfo.InvariantCulture);
        i++;
        line= reader.ReadLine();

    }
    for(int j=1; j < i; j++)
    {
        if(y[j-1]< y[j]  && y[j]> y[j + 1])
        {
            if(y[j]>= max)
            {
                topp++; 
            }
           
        }
    }
    
    reader.Close();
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