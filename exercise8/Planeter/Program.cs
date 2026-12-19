// uppgift 1,9
using System.IO;

Console.WriteLine("Hur många dagar är det i planetens år ? ");
double dagar = Convert.ToDouble(Console.ReadLine());

int helaDagar = (int)dagar;
double decimalDel = dagar - helaDagar;

int toppCykel = 1;
int toppSkottar = 0;
double toppSkillnad = double.MaxValue;

for(int cykel = 1; cykel <= 10000; cykel++)
{
    int skottAr = (int)Math.Round(decimalDel * cykel);

    double kalenderAr  = helaDagar + (double)skottAr / cykel;

    double skillnad = Math.Abs(dagar - kalenderAr);

    if(skillnad < toppSkillnad)
    {
        toppSkillnad = skillnad;
        toppCykel = cykel;
        toppSkottar = skottAr;
    }
}

int antalSkottar = (10000 / toppCykel) * toppSkottar;

double planetTid = dagar * 10000;
double kalenderTid = helaDagar * 10000+ antalSkottar;

double diff =  Math.Abs(planetTid - kalenderTid);

Console.WriteLine("Antal vanliga år i cykeln: " + (toppCykel - toppSkottar));

Console.WriteLine("Antal skottår i cykeln : " +toppSkottar);

Console.WriteLine("Cykelns längd: "+ toppCykel + " år");

Console.WriteLine("Skillnaden efter 10 000 år : " + diff + " dagar");

