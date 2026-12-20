using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace test
{

class test
{
    public static void Main(string[] args)
    {
        Scanner sc = new Scanner();
        Footwear[] ff= new Footwear[5];
        for(int i=0;i<5;i++)
        {
            int id= sc.nextInt();
            sc.nextLine();
            string name= sc.nextLine();
            string type= sc.nextLine();
            int price= sc.nextInt();
            sc.nextLine();
            ff[i]=new Footwear(id,name,type,price);
        }
        string gg= sc.nextLine();
        string hh =sc.nextLine();
        int count =getcount( ff, gg);
        if(count>0)
        {
            Console.WriteLine(count);
        }
        else
        {
            Console.WriteLine("Footwear not available");
        }
        
        Footwear temp= getSecondHighestPriceByBrand( ff, hh);
        if(temp==null)
        {
            Console.WriteLine("Brand not available");
        }
        else
        {
            Console.WriteLine(temp.price);
        }
    }
    public static int getcount(Footwear[] ff,string gg)
    {
        int count=0;
        for(Footwear data:ff)
        {
            if(data.string.Equals(type, gg, StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }
        return count;
    }
    
    public static   Footwear getSecondHighestPriceByBrand(Footwear[] ff,string hh)
    {
         int count1=0;
        for(int i=0;i<ff.Length;i++)
        {
            if(ff[i].string.Equals(name, hh, StringComparison.OrdinalIgnoreCase))
            {
                count1++;
            }
        }
        int[] vv= new int[count1];
        int count2=0;
        for(int i=0;i<ff.Length;i++)
        {
            if(ff[i].string.Equals(name, hh, StringComparison.OrdinalIgnoreCase))
            {
                vv[count2]=ff[i].price;
                count2++;
            }
        }
        Array.Sort(vv);
        int hhh = vv[vv.Length-2];
        for(int i=0;i<ff.Length;i++)
        {
            if(ff[i].price==hhh)
            {
                return ff[i];
            }
        }
        return null;
    }
}
class Footwear
{
    public int id;
    public string name;
    public string type;
    public int price;
    Footwear(int id,string name,string type,int price)
    {
        this.id=id;
        this.name=name;
        this.type=type;
        this.price=price;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
