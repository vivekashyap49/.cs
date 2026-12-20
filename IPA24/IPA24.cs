using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA24_IPA24
{

public class IPA24
{
    public static void Main(string[] args) {
        Scanner sc= new Scanner();
        Inventory[] inventory = new Inventory[4];
        for (int i = 0; i < inventory.Length; i++) {
            string a = sc.nextLine();
            int b = sc.nextInt();sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            int d = sc.nextInt();sc.nextLine();

            inventory[i] = new Inventory(a, b, c, d);
        }
        int lim = sc.nextInt();
        Inventory[] ans = Replenish(inventory,lim);
        if(ans!=null)
        {
            for (int i = 0; i < ans.Length; i++) {
                if(ans[i].getTh()>75)
                {
                    Console.WriteLine(ans[i].getId()+" Critical Falling");
                }
                else if(ans[i].getTh()>=50 && ans[i].getTh()<=75)
                {
                    Console.WriteLine(ans[i].getId()+" Moderate Filling");
                }
                else
                {
                    Console.WriteLine(ans[i].getId()+" Non-Critical Filling");
                }
            }
        }
    }
    public static Inventory[] Replenish(Inventory[] inventory, int lim)
    {
        Inventory[] arr = new Inventory[0];
        for (int i = 0; i < inventory.Length; i++) {
            if(lim>=inventory[i].getTh())
            {
                arr = JavaCompat.CopyOf(arr,arr.Length+1);
                arr[arr.Length-1] = inventory[i];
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

public class Inventory
{
    private string id;
    private int max, cur, th;
    public Inventory(string id, int max, int cur, int th) {
        this.id = id;
        this.max = max;
        this.cur = cur;
        this.th = th;
    }
    public string getId() {
        return id;
    }
    public void setId(string id) {
        this.id = id;
    }
    public int getMax() {
        return max;
    }
    public void setMax(int max) {
        this.max = max;
    }
    public int getCur() {
        return cur;
    }
    public void setCur(int cur) {
        this.cur = cur;
    }
    public int getTh() {
        return th;
    }
    public void setTh(int th) {
        this.th = th;
    }

    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
