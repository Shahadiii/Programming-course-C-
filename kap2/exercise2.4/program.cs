//uppgift 2.4


public class Dice
{
    int d1;
    int d2;
    int d3; 
    int antal123 = 0;
    int antal666 = 0;   
    Random random = new Random(); 

    public void Simulate(int antalKast)
    {
    
       for(int i = 0; i < antalKast; i++)
        {
            d1 = random.Next(1,7);
            d2 = random.Next(1,7);
            d3 = random.Next(1,7);

        if(d1 == 1 && d2 == 2 && d3 == 3)
            {
                antal123++;
            }
        if(d1 == 6 && d2 == 6 && d3 == 6)
            {
                antal666++;
            }
        }
        Console.WriteLine("Antalet 1-2-3 kombinationer i " +antalKast + " kast är: " + antal123
        + " och antalet 6-6-6 kombinationer är: " + antal666);
    }

static void Main(string[] args)
    {
        Console.WriteLine("Hur många kast?");
        int antalKast = int.Parse(Console.ReadLine());

        Dice dice = new Dice();
        dice.Simulate(antalKast);
    }
}