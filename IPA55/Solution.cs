using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA55_Solution
{

public class Solution {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Resort[] rs = new Resort[4];
        for (int i = 0; i < rs.Length; i++) {
            int a = int.Parse(sc.nextLine());
            string b = sc.nextLine();
            string c = sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();
            double e = sc.nextDouble();sc.nextLine();

            rs[i] = new Resort(a,b,c,d,e);
        }
        string cat = sc.nextLine();
        double ans = findAvgPrice(rs,cat);
        if(ans!=0)
        {
            Console.WriteLine("The average price of "+cat+":"+(int)ans);
        }
        else
        {
            Console.WriteLine("No resorts are available");
        }
    }
    public static double findAvgPrice(Resort[] r, string s)
    {
        double sum = 0;
        int n = 0;
        for (int i = 0; i < r.Length; i++) {
            if(string.Equals(r[i].getCat(), s, StringComparison.OrdinalIgnoreCase) && r[i].getRate()>4)
            {
                sum += r[i].getPrice();
                n++;
            }
        }
        if(n>0)
        {
            double avg = sum/n;
            return avg;
        }
        return 0;
    }
}
public class Resort
{
    private int id;
    private string name;
    private string cat;
    private double price;
    private double rate;
    public Resort(int id, string name, string cat, double price, double rate) {
        this.id = id;
        this.name = name;
        this.cat = cat;
        this.price = price;
        this.rate = rate;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public string getName() {
        return name;
    }
    public void setName(string name) {
        this.name = name;
    }
    public string getCat() {
        return cat;
    }
    public void setCat(string cat) {
        this.cat = cat;
    }
    public double getPrice() {
        return price;
    }
    public void setPrice(double price) {
        this.price = price;
    }
    public double getRate() {
        return rate;
    }
    public void setRate(double rate) {
        this.rate = rate;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
