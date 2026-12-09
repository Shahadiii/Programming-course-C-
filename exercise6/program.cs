using System.IO;

int antalSlag = 0;
int[] slag = new int[21];
int tot = 0;
int ruta = 0;
int käglor = 0;
int secKäglor = 0;

while(ruta < 9)     // de första 9 rutorna
{
    Console.WriteLine("Antalet käglor som har slagits ner: ");
    käglor = Convert.ToInt32(Console.ReadLine());

    if(käglor == 10)
    {
        slag[antalSlag] = käglor;
        antalSlag++;
        ruta++;
    }
    else 
    {
        slag[antalSlag] = käglor;
        antalSlag++;

        Console.WriteLine("Antalet käglor som har slagits ner i andra slaget: ");
        secKäglor = Convert.ToInt32(Console.ReadLine());
        
        slag[antalSlag] = secKäglor;
        antalSlag++;
        ruta++;
    } 
    
}
    if(ruta == 9)          //sista rutan 
    {
        Console.WriteLine("Antalet käglor som har slagits ner: ");
        käglor = Convert.ToInt32(Console.ReadLine());

        slag[antalSlag] = käglor;
        antalSlag++;

    if(käglor == 10)
    {
        Console.WriteLine("Extra slag 1: ");
        int extra1= Convert.ToInt32(Console.ReadLine());

        slag[antalSlag] = extra1;
        antalSlag++;

        Console.WriteLine("Extra slag 2: ");
        int extra2 = Convert.ToInt32(Console.ReadLine());

        slag[antalSlag] = extra2;
        antalSlag++;

    }
        else
        {
            Console.WriteLine("Antalet käglor som har slagits ner i andra slaget: ");
            secKäglor = Convert.ToInt32(Console.ReadLine());

            slag[antalSlag] = secKäglor;
            antalSlag++;

            if(käglor + secKäglor == 10)
            {
                //spärr: ett extra slag
                Console.WriteLine("Extra slag 1: ");
                int extraSlag = Convert.ToInt32(Console.ReadLine());

                slag[antalSlag] = extraSlag;
                antalSlag++;
            }
        }
    }

    ruta = 0;
    int j = 0;  //vilken index vi är på
    while(ruta <9)
    {
        
        if(slag[j] == 10)
        {
            tot += slag[j] + slag[j+1] + slag[j+2];
            j++;
        }
        else if (slag[j] + slag[j+1] == 10)
        {
            tot += slag[j] + slag[j+1] + slag[j+2];
            j += 2;
            
        }
        else
        {
            tot += slag[j] + slag[j+1];
            j += 2;
            
        }
        ruta++;
    }
    
    for(int i = j; i < antalSlag; i++)
    {
        tot += slag[i];
    }
    Console.WriteLine("Totalt antal poäng: " +tot);

