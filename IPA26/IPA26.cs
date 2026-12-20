using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA26_IPA26
{

public class IPA26 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Player2[] pl = new Player2[4];
        for(int i=0; i<4; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            int e = sc.nextInt();sc.nextLine();

            pl[i] = new Player2(a,b,c,d,e);
        }
        int target = sc.nextInt();sc.nextLine();
        double[] ans = findAverageOfRuns(pl,target);
        if(ans!=null)
        {
            for (int i = 0; i < ans.Length; i++) {
                if(ans[i]>=80 && ans[i]<=100)
                {
                    Console.WriteLine("Grade A");
                }
                else if(ans[i]>=50 && ans[i]<=79)
                {
                    Console.WriteLine("Grade B");
                }
                else
                {
                    Console.WriteLine("Grade C");
                }
            }
        }
    }
    public static double[] findAverageOfRuns(Player2[]p, int t)
    {
        double[] arr = new double[0];
        for(int i=0; i<p.Length; i++)
        {
            if(t<=p[i].getMatch())
            {
                arr = JavaCompat.CopyOf(arr, arr.Length+1);
                arr[arr.Length-1] = (p[i].getRun()/p[i].getMatch());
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
public class Player2
{
    private int id;
    private string name;
    private int rank, match, run;

    public Player2(int id, string name, int rank, int match, int run)
    {
        this.id = id;
        this.name = name;
        this.rank = rank;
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

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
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
