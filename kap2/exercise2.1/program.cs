
public class Fraction
{
    public int [] fields;
    public int wholeNumber;
    public int numerator;
    public int denominator;  

    public Fraction( int wholeNumber,int numerator, int denominator)
    {
        this.wholeNumber = wholeNumber;
        this.numerator = numerator;
        this.denominator = denominator;
    }
    public Fraction(int numerator, int denominator)
    {
        this.wholeNumber = 0;
        this.numerator = numerator;
        this.denominator = denominator;
    } 
    public Fraction()
    {
        this.wholeNumber = 0;
        this.numerator = 0;
        this.denominator = 1;
    }


    public void Reduce()
    {
        int gcd = 1;

        for(int i = 1; i  <= numerator; i++)
        {
           if(numerator % i == 0 && denominator % i == 0 )
            {
                gcd = i;
            }
        }

        numerator /= gcd;
        denominator /= gcd;
    }

    public static Fraction operator +(Fraction a, Fraction b)
    {
        int numeratorA = a.wholeNumber * a.denominator + a.numerator;
        int numeratorB = b.wholeNumber * b.denominator + b.numerator;

        int commonDenominator = a.denominator * b.denominator;
        int resNum = numeratorA * b.denominator + numeratorB * a.denominator;
        int resDen = commonDenominator;
        
        
        Fraction result = new Fraction(resNum, resDen);
        result.Reduce();
        //omvandla från vanlig till blandad form
        result.wholeNumber = result.numerator / result.denominator;
        result.numerator = result.numerator % result.denominator;
        return result;

    }

    public string Text()
    {
        if(wholeNumber == 0)
        {
            return numerator + "/" + denominator;
        }
        else if(numerator == 0)
        {
            return wholeNumber.ToString();
        }
        else
        {
            return  wholeNumber+ " " + numerator + "/" + denominator;
        }
        
    }

    public static Fraction operator *(Fraction a , Fraction b)
    {
        int numeratorA = a.wholeNumber * a.denominator + a.numerator;
        int numeratorB = b.wholeNumber * b.denominator + b.numerator;

        int n = numeratorA * numeratorB;
        int d = a.denominator * b.denominator;
        Fraction result = new Fraction(n, d);
        result.Reduce();

        result.wholeNumber = result.numerator / result.denominator;
        result.numerator = result.numerator % result.denominator;
        return result;
        
    }
     
}


public class FractionDemo
{
     static void Main(string[] args )
    {
        Fraction f1 = new Fraction(1, 2);
        Fraction f2 = new Fraction(2, 3);

        // Addition
        Fraction sum = f1 + f2;
        Console.WriteLine(sum.Text());

        // Förkortning
        Fraction f3 = new Fraction(2, 4);
        f3.Reduce();
        Console.WriteLine(f3.Text());

        // Blandad form
        Fraction f4 = new Fraction(2, 1, 4);
        Console.WriteLine(f4.Text());

    }
}