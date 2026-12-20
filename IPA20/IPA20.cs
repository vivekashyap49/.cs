using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA20_IPA20
{

public class IPA20 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Engine[] eng = new Engine[4];
        for (int i = 0; i < eng.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();

            eng[i]=new Engine(a, b, c, d);
        }
        string t = sc.nextLine();
        string n = sc.nextLine();
        double ans1 = findAvgEnginePriceByType(eng,t);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else
        {
            Console.WriteLine("There are no engine with given type");
        }

        Engine[] ans2 = searchEngineByName(eng,n);
        if(ans2!=null)
        {
            for (int i = 0; i < ans2.Length; i++) {
                Console.WriteLine(ans2[i].getId());
            }
        }
    }
    public static double findAvgEnginePriceByType(Engine[]e, string t)
    {
        double sum=0; int count=0;
        for (int i = 0; i < e.Length; i++) {
            if(string.Equals(e[i].getType(), t, StringComparison.OrdinalIgnoreCase))
            {
                sum+=e[i].getPrice();
                count++;
            }
        }
        if(count>0)
        {
            double avg = sum/count;
            return avg;
        }
        else
        {
            return 0;
        }
    }

    public static Engine[] searchEngineByName(Engine[]e, string n)
    {
        Engine[] arr = new Engine[0];
        for (int i = 0; i < e.Length; i++) {
            if(string.Equals(e[i].getName(), n, StringComparison.OrdinalIgnoreCase))
            {
                arr = JavaCompat.CopyOf(arr,arr.Length+1);
                arr[arr.Length-1]=e[i];
            }
        }
        Engine data;
        for (int i = 0; i < arr.Length-1; i++) 
        {
            for (int j = i+1; j < arr.Length; j++) 
            {
                if(arr[i].getId()>arr[j].getId())
                {
                    data = arr[i];
                    arr[i] = arr[j];
                    arr[j] = data;
                }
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
public class Engine
{
    private int id;
    private string name;
    private string type;
    private double price;
    public Engine(int id, string name, string type, double price) {
        this.id = id;
        this.name = name;
        this.type = type;
        this.price = price;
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
    public string getType() {
        return type;
    }
    public void setType(string type) {
        this.type = type;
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
