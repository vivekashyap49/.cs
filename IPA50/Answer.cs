using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA50_Answer
{



public class Answer {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        BankAccount[] ac = new BankAccount[2];
        for (int i = 0; i < ac.Length; i++) {
            Console.WriteLine("Account "+(i+1)+":");
            Console.Write("Account Number: ");
            string a = sc.nextLine();
            Console.Write("Account Holder Name: ");
            string b = sc.nextLine();
            Console.Write("Balance: ");
            double c = sc.nextDouble();sc.nextLine();
            ac[i] = new BankAccount(a,b,c);
            Console.WriteLine();
        }
        Console.WriteLine("Transfer Details:");
        Console.Write("Amount: ");
        double amount = sc.nextDouble();sc.nextLine();
        Console.Write("Transaction Code: ");
        string tran = sc.nextLine();
        Console.WriteLine();
        BankUtils bu = new BankUtils(ac[0], ac[1], amount, tran);
        Console.WriteLine("Before Transfer:");
        for (int i = 0; i < ac.Length; i++) 
        {
            Console.WriteLine("Account "+(i+1)+": "+ac[i].getAcname()+" - "+ac[i].getAcno()+" - "+ac[i].getBalance());
        }
        double[] ans = transferFunds(bu);
        Timestamp timestamp = new Timestamp(System.currentTimeMillis());
        SimpleDateFormat sdf = new SimpleDateFormat("yyyy-MM-dd HH:mm:ss");
        string fTimestamp = sdf.format(timestamp);    
        Transaction t = new Transaction(tran,amount,fTimestamp);
        Console.WriteLine();

        if(ans!=null)
        {
            Console.WriteLine("After Transfer:");
            for (int i = 0; i < ans.Length; i++) 
            {
                Console.WriteLine("Account "+(i+1)+": "+ac[i].getAcname()+" - "+ac[i].getAcno()+" - "+ans[i]);
            }
            Console.WriteLine();
            Console.WriteLine("Transaction Details:");
            Console.WriteLine("Transaction Code: "+t.getTransactionCode());
            Console.WriteLine("Amount Transferred: "+t.getAmount());
            Console.WriteLine("Timestamp: "+t.getTimestamp());
        }
        else
        {
            Console.WriteLine("Insufficient Balance in Account 1");
            Console.WriteLine("Transaction Code: "+t.getTransactionCode());
            Console.WriteLine("Timestamp: "+t.getTimestamp());
        }

    }   
    public static double[] transferFunds(BankUtils b)
    {
        if(b.fromAccount.getBalance()>b.getAmount())
        {
            double amount1 = b.fromAccount.getBalance()-b.getAmount();
            double amount2 = b.toAccount.getBalance()+b.getAmount();
            double[] amount = {amount1,amount2};
            return amount;
        }
        return null;
    }
}
class BankAccount
{
    private string acno;
    private string acname;
    private double balance;
    public BankAccount(string acno, string acname, double balance) {
        this.acno = acno;
        this.acname = acname;
        this.balance = balance;
    }
    public string getAcno() {
        return acno;
    }
    public void setAcno(string acno) {
        this.acno = acno;
    }
    public string getAcname() {
        return acname;
    }
    public void setAcname(string acname) {
        this.acname = acname;
    }
    public double getBalance() {
        return balance;
    }
    public void setBalance(double balance) {
        this.balance = balance;
    }
}
class BankUtils
{
    BankAccount fromAccount;
    BankAccount toAccount;
    public double amount;
    public string transactionCode;
    public BankUtils(BankAccount fromAccount, BankAccount toAccount, double amount, string transactionCode) {
        this.fromAccount = fromAccount;
        this.toAccount = toAccount;
        this.amount = amount;
        this.transactionCode = transactionCode;
    }
    public double getAmount() {
        return amount;
    }
    public void setAmount(double amount) {
        this.amount = amount;
    }
    public string getTransactionCode() {
        return transactionCode;
    }
    public void setTransactionCode(string transactionCode) {
        this.transactionCode = transactionCode;
    } 
}
class Transaction
{
    public string transactionCode;
    public double amount;
    public string timestamp;
    public Transaction(string transactionCode, double amount, string timestamp) {
        this.transactionCode = transactionCode;
        this.amount = amount;
        this.timestamp = timestamp;
    }
    public string getTransactionCode() {
        return transactionCode;
    }
    public double getAmount() {
        return amount;
    }
    public string getTimestamp() {
        return timestamp;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
