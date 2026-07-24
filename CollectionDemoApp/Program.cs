// namespace TFLCollections;
// using System.Collections.Generic;
// using WorldCup;
// public class Program {

//     public static void Main(string [] args)
//     {
//         int [] goals =new int[] {4,6,8,1,3,0};
//         int currentMatchGoal=goals[2];
//         Player []players=new Player[11];
//         Team argentina=new Team();

//         string playerName=argentina[0].Name;
//         argentina[0].Name="Diyago Maradona";
//         playerName=argentina[0].Name;
//         Console.WriteLine( "Player ="+ playerName);
       


//          players[0]=new Player(1, "Cristiano Ronaldo", 7, "Forward", 41, "Portugal", 3000000m);
//          players[1]=new Player(2, "Bruno Fernandes", 8, "Midfielder", 32, "Portugal", 2200000m);
//          players[2]=new Player(3, "Bernardo Silva", 10, "Midfielder", 32, "Portugal", 2100000m);
//          players[3]=new Player(4, "Rafael Leao", 17, "Winger", 27, "Portugal", 2000000m);
//          players[4]=new Player(5, "Joao Felix", 11, "Forward", 27, "Portugal", 1800000m);
//          players[5]=new Player(6, "Ruben Dias", 3, "Defender", 30, "Portugal", 1900000m);
//          players[6]=new Player(7, "Pepe", 4, "Defender", 43, "Portugal", 900000m);
//          players[7]=new Player(8, "Joao Cancelo", 20, "Right Back", 33, "Portugal", 1700000m);
//          players[8]=new Player(9, "Nuno Mendes", 19, "Left Back", 24, "Portugal", 1600000m);
//          players[9]=new Player(10, "Vitinha", 23, "Midfielder", 27, "Portugal", 1500000m);
//          players[10]=new Player(11, "Diogo Costa", 1, "Goalkeeper", 28, "Portugal", 1400000m);
//         Team Portugal = new Team(players);

//         playerName=Portugal[0].Name;
//         Console.WriteLine( "Player ="+ playerName);
       
        
//     }
// }
using  EventHandling;

class Program
{
    static void Main()
    {
        Account myAccount = new Account(15000);

        // Step 4: Subscribe to events
        myAccount.UnderBalance += PayPenalty;
        myAccount.UnderBalance += BlockBankAccount;
        myAccount.OverBalance += PayIncomeTax;
        myAccount.OverBalance += PayProfessionalTax;

        myAccount.Withdraw(15000); // Will trigger UnderBalance
    }

    static void PayPenalty()
    {
        Console.WriteLine("⚠️ Pay ₹500 penalty within 15 days.");
    }

    static void BlockBankAccount()
    {
        Console.WriteLine("🚫 Your account has been blocked.");
    }

    static void PayIncomeTax()
    {
        Console.WriteLine("💰 Please pay applicable Income Tax.");
    }

    static void PayProfessionalTax()
    {
        Console.WriteLine("🧾 Professional Tax due this quarter.");
    }
}