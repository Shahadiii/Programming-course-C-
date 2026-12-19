

public class idNummer
{
    
    private static int antalObj = 0;                
    public readonly int id;



public idNummer()
    {
        antalObj++;
        id = antalObj;
    }
//destruktor, kör när objekt städas bort
    ~idNummer()
    {
        antalObj--;
    }
public  static int HamtaAntalObj()
    {
        return antalObj;
    }

    static void Main(string[] args)
    {
        
        idNummer id = new idNummer();
        idNummer id2 = new idNummer();
        idNummer person = new idNummer();


        Console.WriteLine(id.id);
        Console.WriteLine(id2.id);
        Console.WriteLine(person.id);
        Console.WriteLine(idNummer.HamtaAntalObj());
    }
}

