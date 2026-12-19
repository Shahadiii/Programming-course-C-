//uppgift 2.7

public class Form
{
    public virtual double BeraknaOmkrets()
    {
        return 0;
    }
}

public class Rektangel : Form
{
    private double bredd;
    private double langd;

    public Rektangel(double bredd, double langd)
    {
        this.bredd = bredd;
        this.langd = langd;
    }

    public override double BeraknaOmkrets()
    {
        return 2 * bredd + 2 * langd;
    }
}

public class Cirkel : Form
{
    private double radie;

    public Cirkel(double radie)
    {
        this.radie = radie;
    }

    public override double BeraknaOmkrets()
    {
        return 2 * Math.PI * radie;
    }
}


public class Triangel : Form
{
    private double sida1;
    private double sida2;
    private double sida3;

    public Triangel(double sida1, double sida2, double sida3)
    {
        this.sida1 = sida1;
        this.sida2 = sida2;
        this.sida3 = sida3;
    }

    public override double BeraknaOmkrets()
    {
        return sida1 +sida2 + sida3;
    }
}

public class Kvadrat : Form
{
    private double sida;
    

    public Kvadrat(double sida)
    {
        this.sida = sida;
    }

    public override double BeraknaOmkrets()
    {
        return 4 * sida;
    }
}

public class Program
{
        static void Main(string[] args)
    {   
        Form triangel = new Triangel(3,4,5);
        Console.WriteLine("Triangelns omkrets: " + triangel.BeraknaOmkrets());

        Form cirkel = new Cirkel(7);
        Console.WriteLine("Cirkelns omkrets: " + cirkel.BeraknaOmkrets());

        Form rektangel = new Rektangel(3,4);
        Console.WriteLine("Rektangelns omkrets: " + rektangel.BeraknaOmkrets());
        
        Form kvadrat = new Kvadrat(3);
        Console.WriteLine("Kvadratens omkrets: " + kvadrat.BeraknaOmkrets());
    }
}