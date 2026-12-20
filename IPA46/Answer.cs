using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA46_Answer
{

public class Answer
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Player[] p = new Player[4];
        for (int i = 0; i < p.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();    
            string c = sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();
            
            p[i] = new Player(a,b,c,d);
        }
        string s = sc.nextLine();
        int[] ans = searchPlayerForMatch(p,s);
        if(ans!=null)
        {
            for (int i = 0; i < ans.Length; i++) {
                Console.WriteLine(ans[i]);
            }
        }
        else
        {
            Console.WriteLine("NA");
        }
    }
    public static int[] searchPlayerForMatch(Player[] p, string s)
    {
        int[] id = new int[0];
        for (int i = 0; i < p.Length; i++) {
            if(string.Equals(p[i].getSide(), s, StringComparison.OrdinalIgnoreCase))
            {
                id = JavaCompat.CopyOf(id,id.Length+1);
                id[id.Length-1] = p[i].getId();
                Array.Sort(id);
            }
        }
        if(id.Length>0)
        {
            return id;
        }
        else
        {
            return null;
        }
    }
}
public class Player
{
    public int id;
    public string country,side;
    public double price;
    public Player(int id, string country, string side, double price) {
        this.id = id;
        this.country = country;
        this.side = side;
        this.price = price;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public string getCountry() {
        return country;
    }
    public void setCountry(string country) {
        this.country = country;
    }
    public string getSide() {
        return side;
    }
    public void setSide(string side) {
        this.side = side;
    }
    public double getPrice() {
        return price;
    }
    public void setPrice(double price) {
        this.price = price;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
