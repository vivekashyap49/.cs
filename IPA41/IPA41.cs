using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA41_IPA41
{

public class IPA41 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        BankAccount[] bnk = new BankAccount[3];
        for(int i=0; i<3; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            double c = sc.nextDouble();

            bnk[i] = new BankAccount(a,b,c);
        }
        int wa = sc.nextInt();sc.nextLine();
        double ans1 = Withdraw(bnk,wa);
        if(ans1 == -2)
        {
            Console.WriteLine("Sorry - Account not found");
        }
        int da = sc.nextInt();sc.nextLine();
        double ans2 = Deposit(bnk,da);

        if(ans1>0)
        {
            Console.WriteLine(ans1);
        }
        else if(ans1==-1)
        {
            Console.WriteLine("Sorry - Insufficient balance");
        }

        if(ans2 == -1)
        {
            Console.WriteLine("Sorry - Account not found");
        }
        else
        {
            Console.WriteLine(ans2);
        }
        
    }
    public static double Withdraw(BankAccount[] b, int w)
    {
        Scanner sc = new Scanner();
        for(int i=0; i<b.Length; i++)
        {
            if(b[i].getAcNo() == w)
            {
                double wd = sc.nextDouble();sc.nextLine();
                if(b[i].getBalance()>=wd)
                {
                    double up = b[i].getBalance() - wd;
                    return up;
                }
                else
                {
                    return -1;
                }
            }
        }
        return -2;
    }

    public static double Deposit(BankAccount[] b, int d)
    {
        Scanner sc = new Scanner();
        for(int i=0; i<b.Length; i++)
        {
            if(b[i].getAcNo() == d)
            {
                double dp = sc.nextDouble();
                double bal = b[i].getBalance()+dp;
                return bal;
            }
        }
        return -1;
    }
}
class BankAccount
{
    private int acno;
    private string acname;
    private double balance;
    public BankAccount(int acno, string acname, double balance)
    {
        this.acno = acno;
        this.acname = acname;
        this.balance = balance;
    }
    public int getAcNo()
    {
        return acno;
    }
    public void setAcNo(int acno)
    {
        this.acno = acno;
    }
    public string getAcName()
    {
        return acname;
    }
    public void setAcName(string acname)
    {
        this.acname = acname;
    }
    public double getBalance()
    {
        return balance;
    }
    public void setBalance(double balance)
    {
        this.balance = balance;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
