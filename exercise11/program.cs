//lördagar


Console.WriteLine("Skriv året : ");
int year = int.Parse(Console.ReadLine());


for(int month = 1; month <=12; month++)
{
    string monthName = new DateTime(year, month, 1).ToString("MMMM");
    int antalDagar = DateTime.DaysInMonth(year, month);
    DateTime date = new DateTime(year, month, antalDagar);

    while(date.DayOfWeek != DayOfWeek.Saturday)
    {
        date = date.AddDays(-1);
    }
    
    Console.WriteLine("sista lördagen i "+ monthName + " är: "+ date);        
}

