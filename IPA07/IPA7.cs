using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA7_IPA7
{

public class IPA7 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Sim[] s = new Sim[5];
        for (int i = 0; i < s.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            double c = sc.nextDouble();
            double d = sc.nextDouble();sc.nextLine();
            string e = sc.nextLine();

            s[i]=new Sim(a,b,c,d,e);
        }
        string circle1 = sc.nextLine();
        string circle2 = sc.nextLine();
        Sim[] arr = transfer(s,circle1,circle2);
        if(arr!=null)
        {
            for (int i = arr.Length-1; i >=0; i--) {
                Console.WriteLine(arr[i].getSimId()+" "+arr[i].getCustomerName()+" "+arr[i].circle+" "+arr[i].getRatePerSecond());
            }
        }
    }
    public static Sim[] transfer(Sim[]s, string c1, string c2)
    {
        Sim[] details = new Sim[0];
        for(int i=0; i<s.Length; i++)
        {
            if(string.Equals(s[i].getCircle(), c1, StringComparison.OrdinalIgnoreCase))
            {
                details = JavaCompat.CopyOf(details,details.Length+1);
                s[i].circle=c2;
                details[details.Length-1]=s[i];
            }
        }
        for (int i = 0; i < details.Length; i++) {
            for (int j = i+1; j < details.Length; j++) {
                if(details[i].getRatePerSecond()>details[j].getRatePerSecond())
                {
                    Sim k = details[i];
                    details[i]=details[j];
                    details[j]=k;
                }
            }
        }
        if(details.Length>0)
        {
            return details;
        }
        else
        {
            return null;
        }
    }
}
public class Sim
{
    public int simId;
    public string customerName, circle;
    public double balance, ratePerSecond;

    public Sim(int simId, string customerName, double balance, double ratePerSecond, string circle)
    {
        this.simId = simId;
        this.customerName = customerName;
        this.balance = balance;
        this.ratePerSecond = ratePerSecond;
        this.circle = circle;
    }

    public int getSimId()
    {
        return simId;
    }
    public void setSimId(int simId)
    {
        this.simId = simId;
    }
    public string getCustomerName()
    {
        return customerName;
    }
    public void setCustomerName(string customerName)
    {
        this.customerName = customerName;
    }
    public double getBalance()
    {
        return balance;
    }
    public void setBalance(double balance)
    {
        this.balance = balance;
    }
    public double getRatePerSecond()
    {
        return ratePerSecond;
    }
    public void setRatePerSecond(double ratePerSecond)
    {
        this.ratePerSecond = ratePerSecond;
    }
    public string getCircle()
    {
        return circle;
    }
    public void setCircle(string circle)
    {
        this.circle = circle;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
