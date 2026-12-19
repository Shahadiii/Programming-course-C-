//romerska och arabiska siffror


Console.WriteLine("Skriv dina romerska tal: ");
string input = Console.ReadLine();

char[] romerska = ['I', 'V', 'X', 'L', 'C', 'D', 'M'];
int [] arabiska = [1, 5, 10, 50, 100, 500, 1000];
int [] num = new int[input.Length];

for(int i = 0; i < input.Length; i++)
{
    char bokstav = input[i];

    for(int j = 0; j < romerska.Length; j++)
    {
        if(bokstav == romerska[j])
        {
            num[i] = arabiska[j];
            
        }
    }
}
int tal = 0;
for(int s = 0; s < num.Length - 1; s++)
{
    if(num[s] < num[s + 1])
    {
        tal -= num[s];

    }else
    {
        tal += num[s];
    }
}

// lägg till sista värdet
tal += num[num.Length - 1];   

Console.WriteLine(tal);
int orginalTal = tal;

int[] arabiska2 = {1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1};
string[] romerska2 = {"M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I"};

Console.WriteLine("Skriv den arabiska siffran du fick: ");
tal = int.Parse(Console.ReadLine());
string result = "";
for(int i = 0; i < arabiska2.Length; i++)
{
    while(tal >= arabiska2[i])
    {
        result += romerska2[i];
        tal -= arabiska2[i];
    }
}

Console.WriteLine("Romerska talet: " + result + " Arabiska talet " + orginalTal);
