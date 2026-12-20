using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Practice_PlayerIPA
{

public class PlayerIPA {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Player[] pl = new Player[4];
        for(int i =0; i<4; i++)
        {
            int a = sc.nextInt(); sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            string d = sc.nextLine();
            string e = sc.nextLine();

            pl[i] = new Player(a,b,c,d,e);
        }
        string playerType = sc.nextLine();
        string matchType = sc.nextLine();

        int run = LowestRuns(pl,playerType);
        if(run!=0)
        {
            Console.WriteLine(run);
        }
        else
        {
            Console.WriteLine("No such player");
        }

        int[] ids = AssId(pl, matchType);
        if(ids==null)
        {
            Console.WriteLine("No Player with given match Type");
        }
        else{
            for (int i = ids.Length-1; i >=0; i--) {
                Console.WriteLine(ids[i]);
            }
        }
    }
    public static int LowestRuns(Player[] pl, string t)
    {
        int[] runs = new int[0];
        for(int i =0; i<pl.Length; i++)
        {
            if(string.Equals(pl[i].getPType(), t, StringComparison.OrdinalIgnoreCase))
            {
                runs = JavaCompat.CopyOf(runs, runs.Length+1);
                runs[runs.Length-1]=pl[i].getRuns();
            }
        }
        if(runs.Length>0)
        {
            Array.Sort(runs);
            return runs[0];
        }
        else{
            return 0;
        }
    }
    public static int[] AssId(Player[] pl, string m)
    {
        int[] id = new int[0];
        for (int i = 0; i < pl.Length; i++) {
            if(string.Equals(pl[i].getMType(), m, StringComparison.OrdinalIgnoreCase))
            {
                id = JavaCompat.CopyOf(id,id.Length+1);
                id[id.Length-1]=pl[i].getId();
                Array.Sort(id);
            }
        }
        if(id.Length>0)
        {
            return id;
        }
        else{
            return null;
        }
    }
}
public class Player
{
    private int id, runs;
    private string name, pType, mType;

    public Player(int id, string name, int runs, string pType, string mType)
    {
        this.id = id;
        this.name = name;
        this.runs = runs;
        this.pType = pType;
        this.mType = mType;
    }

    public int getId()
    {
        return id;
    }
    public void setId(int id)
    {
        this.id = id;
    }
    public string getName()
    {
        return name;
    }
    public void setName(string name)
    {
        this.name = name;
    }
    public int getRuns()
    {
        return runs;
    }
    public  void setRuns(int runs)
    {
        this.runs = runs;
    }
    public string getPType()
    {
        return pType;
    }
    public void setPType(string pType)
    {
        this.pType = pType;
    }
    public string getMType()
    {
        return mType;
    }
    public void setMType(string mType)
    {
        this.mType = mType;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
