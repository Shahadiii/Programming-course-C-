


public class ChangePassword
{
    string password;
    string OldPassword = "T90gT?rs4$H";


    public ChangePassword(string password)
    {
        this.password = password;
    }

    public void Method()
    {
        if(OldPassword == password)
        {
            Console.WriteLine("Lösenordet skall vara minst 8 tecken långt och innehåller versaler och gemener, minst en siffra och ett specialtecken");
            Console.WriteLine("Skriv ditt nya lösenord: ");
            string newPassword1 = Console.ReadLine();

            Console.WriteLine("Skriv ditt nya lösenord igen: ");
            string newPassword2 = Console.ReadLine();

            if(newPassword1 == newPassword2)
            {
                bool hasDigit = false;
                bool hasUpper = false;
                bool hasLower = false;
                bool hasSpecial = false;            

                if(newPassword1.Length >= 8)
                {

                    for(int i = 0; i< newPassword1.Length; i++)
                    {
                        if(char.IsDigit(newPassword1[i]))
                        {
                            hasDigit = true;                            
                        }

                        if(char.IsUpper(newPassword1[i]))
                        {
                            hasUpper = true;                            
                        }

                        if(char.IsLower(newPassword1[i]))
                        {
                            hasLower = true;                            
                        }

                        if(!char.IsLetterOrDigit(newPassword1[i]))
                        {
                            hasSpecial = true;                            
                        }                      
                    }
                    if(hasDigit && hasLower && hasUpper && hasSpecial)
                    {
                        Console.WriteLine("Lösenordet uppfyller kraven!");
                        this.password = newPassword1;
                        Console.WriteLine("Ditt lösenord har nu ändrats!");
                    }else   
                    {   
                        Console.WriteLine("Lösenordet uppfyller inte kraven!");
                    }                      
                }else
                {
                    Console.WriteLine("Lösenordet uppfyller inte kraven!");            
                }
            }else
            {
                Console.WriteLine("Lösenorden stämmer inte överens!"); 
            }

        }else
        {
            Console.WriteLine("Felaktigt gammalt lösenord!");
        }
    }

    static void Main(string[] args)
    {
        ChangePassword change = new ChangePassword("T90gT?rs4$H");
        change.Method();
    }
}
// mitt nya lösenord som uppfyller kraven : S80gM?rsm3$YR
// mitt nya lösenord som INTE uppfyller kraven : sgm?rsm$yr