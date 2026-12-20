using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA34_PlayerDetails
{

public class PlayerDetails 
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        int n = sc.nextInt();
        Player3[] pl = new Player3[n];
        for (int i = 0; i < pl.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            int e = sc.nextInt();sc.nextLine();

            pl[i] = new Player3(a,b,c,d,e);
        }
        string con = sc.nextLine();
        int r = sc.nextInt(); 
        Player3[] ans = findPlayerName(pl, con, r);
        if(ans!=null)
        {
            for (int i = 0; i < ans.Length-1; i++) 
            {
                for (int j = i+1; j < ans.Length; j++) 
                {
                    if(ans[i].getName().CompareTo(ans[j].getName())>0)
                    {
                        Player3 name = ans[i];
                        ans[i] = ans[j];
                        ans[j] = name;
                    }
                }
            }
            for (int i = 0; i < ans.Length; i++) {
                Console.WriteLine(ans[i].getId()+":"+ans[i].getName());
            }
        }
        else
        {
            Console.WriteLine("No player found");
        }
    }    
    public static Player3[] findPlayerName(Player3[] p, string c, int r)
    {
        Player3[] arr = new Player3[0];
        for (int i = 0; i < p.Length; i++) {
            if(string.Equals(p[i].getCountry(), c, StringComparison.OrdinalIgnoreCase) && p[i].getRun()>r)
            {
                arr = JavaCompat.CopyOf(arr, arr.Length+1);
                arr[arr.Length-1] = p[i];
            }
        }
        if(arr.Length>0)
        {
            return arr;
        }
        else
        {
            return null;
        }
    }
}
public class Player3
{
    private int id;
    private string name;
    private string country;
    private int match;
    private int run;
    public Player3(int id, string name, string country, int match, int run) {
        this.id = id;
        this.name = name;
        this.country = country;
        this.match = match;
        this.run = run;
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
    public string getCountry() {
        return country;
    }
    public void setCountry(string country) {
        this.country = country;
    }
    public int getMatch() {
        return match;
    }
    public void setMatch(int match) {
        this.match = match;
    }
    public int getRun() {
        return run;
    }
    public void setRun(int run) {
        this.run = run;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
