//matriser

Console.WriteLine("Obs! första matrisens kolumner måste vara lika med andra matrisens rader!");
Console.WriteLine("Ange dimension för matris 1 (ex.  2x3): ");
string dimension1  = Console.ReadLine().ToLower();

Console.WriteLine("Ange dimension för matris 2 (ex.  2x3): ");
string dimension2 = Console.ReadLine().ToLower();

string[] delar1 = dimension1.Split('x');

string[] delar2 = dimension2.Split('x');

int rader = int.Parse(delar1[0]);
int kolumner = int.Parse(delar1[1]);

int rader2 = int.Parse(delar2[0]);
int kolumner2 = int.Parse(delar2[1]);

int[,] matris1 = new int[rader, kolumner];
int[,] matris2 = new int[rader2, kolumner2];
int[,] res = new int[rader, kolumner2];

//villkoret
if(kolumner == rader2)
{
//sparar värden i matris1
for(int i = 0; i <matris1.GetLength(0); i++)
{
    for(int j = 0; j <matris1.GetLength(1); j++)
    {
        Console.WriteLine($"Ange Värde för matris 1, rad {i + 1}, kolumn{j+1}: ");
        matris1[i,j] = int.Parse(Console.ReadLine());
    }
}

//sparar värden i matris2
for(int i = 0; i <matris2.GetLength(0); i++)
{
    for(int j = 0; j <matris2.GetLength(1); j++)
    {
        Console.WriteLine($"Ange Värde för matris 2, rad {i + 1}, kolumn{j+1}: "); 
        matris2[i,j] = int.Parse(Console.ReadLine());
    }
}

    for(int i = 0; i < res.GetLength(0); i++)
    {
        for(int j = 0; j <res.GetLength(1); j++)
        {
            int sum = 0;
            for(int k = 0; k < matris1.GetLength(1); k++)
            {
                sum += matris1[i, k]* matris2[k, j];                    // vi multiplicerar ett värde från rad i matris 1 med kolumn från matris 2  
            }
                res[i,j] = sum;
        }
    }
        
    for(int i = 0; i < res.GetLength(0); i++)
    {
        for(int j = 0; j <res.GetLength(1); j++)
        {
            Console.Write(res[i,j]+ "\t");
        }
        Console.WriteLine();
    }
}
else
{
    Console.WriteLine("Kolumner i matris 1 måste vara lika med rader i matris 2!");
}

