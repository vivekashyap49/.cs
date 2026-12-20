using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA22_IPA22
{

public class IPA22
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Associate[] associateArray = new Associate[5];
        for (int i = 0; i < associateArray.Length; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();

            associateArray[i] = new Associate(a, b, c, d);
        }
        string st = sc.nextLine();
        Associate[] ans = associatesForGivenTechnology(associateArray,st);
        if(ans!=null)
        {
            for (int i = 0; i < ans.Length; i++) {
                Console.WriteLine(ans[i].getId());
            }
        }
    }
    public static Associate[] associatesForGivenTechnology(Associate[] a, string s)
    {
        Associate[] arr = new Associate[0];
        for (int i = 0; i < a.Length; i++) {
            if(string.Equals(a[i].getTech(), s, StringComparison.OrdinalIgnoreCase) && a[i].getYear()%5==0)
            {
                arr = JavaCompat.CopyOf(arr,arr.Length+1);
                arr[arr.Length-1]=a[i];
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

public class Associate
{
    private int id;
    private string name;
    private string tech;
    private int year;

    public Associate(int id, string name, string tech, int year) {
        this.id = id;
        this.name = name;
        this.tech = tech;
        this.year = year;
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
    public string getTech() {
        return tech;
    }
    public void setTech(string tech) {
        this.tech = tech;
    }
    public int getYear() {
        return year;
    }
    public void setYear(int year) {
        this.year = year;
    }

    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
