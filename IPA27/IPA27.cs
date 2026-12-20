using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA27_IPA27
{

public class IPA27 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Sim2[] s = new Sim2[4];
        for (int i = 0; i < s.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();
            string e = sc.nextLine();

            s[i] = new Sim2(a,b,c,d,e);
        }
        string cir = sc.nextLine();
        double rate = sc.nextDouble();sc.nextLine();
        Sim2[] ans = matchAndSort(s,cir,rate);
        if(ans!=null)
        {
            for (int i = 0; i < ans.Length; i++) {
                Console.WriteLine(ans[i].getId());
            }
        }
        else
        {
            Console.WriteLine();
        }
    }
    public static Sim2[] matchAndSort(Sim2[] s, string c, double r)
    {
        Sim2[] id = new Sim2[0];
        for (int i = 0; i < s.Length; i++) {
            if(string.Equals(s[i].getCircle(), c, StringComparison.OrdinalIgnoreCase) && r>s[i].getRps())
            {
                id = JavaCompat.CopyOf(id, id.Length+1);
                id[id.Length-1] = s[i];
            }
        }
        if(id.Length>0)
        {
            for (int i = 0; i < id.Length-1; i++) 
            {
                for (int j = i+1; j < id.Length; j++)
                {
                    if(id[i].getBalance()<id[j].getBalance())
                    {
                        Sim2 bal = id[i];
                        id[i] = id[j];
                        id[j] = bal;
                    }
                }   
            }

            return id;
        }
        else
        {
            return null;
        }
    }
}
public class Sim2
{
    private int id;
    private string company;
    private int balance;
    private double rps;
    private string circle;
    public Sim2(int id, string company, int balance, double rps, string circle) {
        this.id = id;
        this.company = company;
        this.balance = balance;
        this.rps = rps;
        this.circle = circle;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public string getCompany() {
        return company;
    }
    public void setCompany(string company) {
        this.company = company;
    }
    public int getBalance() {
        return balance;
    }
    public void setBalance(int balance) {
        this.balance = balance;
    }
    public double getRps() {
        return rps;
    }
    public void setRps(double rps) {
        this.rps = rps;
    }
    public string getCircle() {
        return circle;
    }
    public void setCircle(string circle) {
        this.circle = circle;
    }

    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
