using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA28_IPA28
{

public class IPA28 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        int n = sc.nextInt();sc.nextLine();
        Team[] t = new Team[n];
        for (int i = 0; i < t.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();

            t[i] = new Team(a,b,c,d);
        }
        int r = sc.nextInt();sc.nextLine();
        string con = sc.nextLine();
        Team ans = findPlayer(t,r,con);
        if(ans!=null)
        {
            Console.WriteLine(ans.gettId());
            Console.WriteLine(ans.gettName());
            Console.WriteLine(ans.gettCountry());
            Console.WriteLine(ans.gettRun());
        }
        else
        {
            Console.WriteLine("No team is found from the given country and run");
        }
    }
    public static Team findPlayer(Team[] t, int r, string c)
    {
        for (int i = 0; i < t.Length; i++) {
            if(string.Equals(t[i].gettCountry(), c, StringComparison.OrdinalIgnoreCase) && t[i].gettRun()>r)
            {
                return t[i];
            }
        }
        return null;
    }
}
public class Team
{
    private int tId;
    private string tName;
    private string tCountry;
    private int tRun;
    public Team(int tId, string tName, string tCountry, int tRun) {
        this.tId = tId;
        this.tName = tName;
        this.tCountry = tCountry;
        this.tRun = tRun;
    }
    public int gettId() {
        return tId;
    }
    public void settId(int tId) {
        this.tId = tId;
    }
    public string gettName() {
        return tName;
    }
    public void settName(string tName) {
        this.tName = tName;
    }
    public string gettCountry() {
        return tCountry;
    }
    public void settCountry(string tCountry) {
        this.tCountry = tCountry;
    }
    public int gettRun() {
        return tRun;
    }
    public void settRun(int tRun) {
        this.tRun = tRun;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
