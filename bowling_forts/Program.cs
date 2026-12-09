using System;

Random slump =  new Random();

Console.WriteLine("Välkommen till bowling!");
Console.WriteLine("Hur många spelare ska spela? (1-3)");

int antalSpelare= Convert.ToInt32(Console.ReadLine());

int [][] allaSlag = new int[antalSpelare][];
int [] antalSlag = new int[antalSpelare];
int[] totalPoang = new int[antalSpelare];



for(int s = 0; s < antalSpelare; s++)
{
    allaSlag[s]  = new int[21];
}

for(int spelare = 0; spelare < antalSpelare; spelare++)
{
    Console.WriteLine();
    Console.WriteLine("spelare " + (spelare + 1) + " Börjar!");

    int ruta = 0;

    while(ruta < 9)
    {
        Console.WriteLine();
        Console.WriteLine("Ruta " + (ruta + 1));
        Console.WriteLine("Tryck Enter för att kasta.");
        Console.ReadLine();

        int forstaSlag = slump.Next(0, 11);

        allaSlag[spelare][antalSlag[spelare]] = forstaSlag;
        antalSlag[spelare]++;

        Console.WriteLine("Du slog ner " + forstaSlag + " käglor.");

        if(forstaSlag != 10)
        {
            Console.WriteLine("Tryck Enter för andra kastet.");
            Console.ReadLine();

            int andraSlag = slump.Next(0, 11 - forstaSlag);

            allaSlag[spelare][antalSlag[spelare]] = andraSlag;
            Console.WriteLine("Du slog ner " + andraSlag + " käglor");
            antalSlag[spelare]++;
        }
        ruta++;
    }
        if(ruta == 9)
        {
            Console.WriteLine();
            Console.WriteLine("Ruta " + (ruta + 1));
            Console.WriteLine("Tryck Enter för att kasta.");
            Console.ReadLine();

            int forstaSlag = slump.Next(0, 11);
            
            allaSlag[spelare][antalSlag[spelare]] = forstaSlag;
            antalSlag[spelare]++;

            Console.WriteLine("Första kastet i ruta 10: " + forstaSlag);  //tabort

            if(forstaSlag == 10)
            {
                Console.WriteLine("STRIKE!");
                Console.WriteLine("Tryck Enter för extra slag 1: ");
                Console.ReadLine();
                int extra1= slump.Next(0, 11);


                allaSlag[spelare][antalSlag[spelare]] = extra1;
                Console.WriteLine("Du slog ner " + extra1 + " käglor ");
                antalSlag[spelare]++;

            int extra2;
            if(extra1 == 10)
            {  
                Console.WriteLine("Tryck Enter för extra slag 2: ");
                Console.ReadLine();
                extra2 = slump.Next(0, 11);

                allaSlag[spelare][antalSlag[spelare]] = extra2;
                Console.WriteLine("Du slog ner " + extra2+ " käglor ");
                antalSlag[spelare]++;
            }
            else
            {
                Console.WriteLine("Tryck Enter för extra slag 2: ");
                Console.ReadLine();
                extra2 = slump.Next(0, 11 - extra1);

                allaSlag[spelare][antalSlag[spelare]] = extra2;
                antalSlag[spelare]++;
            }
                

            }
            else
            {
              
                Console.WriteLine("Tryck Enter för andra slaget: ");
                Console.ReadLine();
                int secKäglor = slump.Next(0, 11 - forstaSlag);

                allaSlag[spelare][antalSlag[spelare]] = secKäglor;
                Console.WriteLine("Du slog ner " + secKäglor + " käglor");
                antalSlag[spelare]++;

                if(forstaSlag + secKäglor == 10)
                {
                    //spärr: ett extra slag
                    Console.WriteLine("Extra slag 1: ");
                    Console.ReadLine();
                    int extraSlag = slump.Next(0, 11);

                    allaSlag[spelare][antalSlag[spelare]] = extraSlag;
                    Console.WriteLine("Du slog ner " + extraSlag + " käglor");
                    antalSlag[spelare]++;
            
                }
            }
        }
}
    for(int spelaren = 0; spelaren < antalSpelare; spelaren++)
    {
    int rutan = 0;
    int j = 0;  //vilken index vi är på
    int tot = 0;        
    
    while(rutan <9) 
    {
        
        if(allaSlag[spelaren][j] == 10)
        {
            tot += allaSlag[spelaren][j] + allaSlag[spelaren][j+1]  + allaSlag[spelaren][j+2];
            j++;
        }
        else if (allaSlag[spelaren][j] + allaSlag[spelaren][j+1] == 10)
        {
            tot += allaSlag[spelaren][j]  + allaSlag[spelaren][j+1]+ allaSlag[spelaren][j+2];
            j += 2;
            
        }
        else
        {
            tot += allaSlag[spelaren][j]  + allaSlag[spelaren][j+1] ;
            j += 2;
            
        }
        rutan++;
    }
    
    for(int i = j; i < antalSlag[spelaren]; i++)
    {
        tot += allaSlag[spelaren][i];

    }
    totalPoang[spelaren] = tot;
    
    
    Console.WriteLine("spelare " + (spelaren +1)+ " fick" + totalPoang[spelaren]+ " poäng. ");
    }


    


