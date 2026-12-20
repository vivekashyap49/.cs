using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA38_IPA38
{

public class IPA38 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        HeadSets[] hs = new HeadSets[4];
        for (int i = 0; i < hs.Length; i++) {
            string a = sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            bool d = sc.nextBoolean();sc.nextLine();

            hs[i] = new HeadSets(a,b,c,d);
        }
        string br = sc.nextLine();
        int ans1 = findTotalPriceForGivenBrand(hs,br);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else
        {
            Console.WriteLine("No Headsets available with the given brand");
        }
        HeadSets ans2 = findAvailableHeadsetWithSecondMinPrice(hs);
        if(ans2!=null)
        {
            Console.WriteLine(ans2.getHname());
            Console.WriteLine(ans2.getPrice());
        }
        else
        {
            Console.WriteLine("No Headsets available");
        }
    }

    public static int findTotalPriceForGivenBrand(HeadSets[]h, string b)
    {
        int sum = 0;
        for (int i = 0; i < h.Length; i++) {
            if(string.Equals(h[i].getBrand(), b, StringComparison.OrdinalIgnoreCase))
            {
                sum += h[i].getPrice();
            }
        }
        return sum;
    }

    public static HeadSets findAvailableHeadsetWithSecondMinPrice(HeadSets[] h)
    {
        for (int i = 0; i < h.Length-1; i++) {
            for (int j = i+1; j < h.Length; j++) {
                if(h[i].getPrice()>h[j].getPrice())
                {
                    HeadSets k = h[i];
                    h[i] = h[j];
                    h[j] = k;
                }
            }
        }
        if(h[1].getAvailable()==true)
        {
            return h[1];
        }
        else
        {
            return null;
        }
    }
}
public class HeadSets
{
    private string hname;
    private string brand;
    private int price;
    private bool available;
    public HeadSets(string hname, string brand, int price,bool available)
    {
        this.hname = hname;
        this.brand = brand;
        this.price = price;
        this.available = available;
    }
    public string getHname()
    {
        return hname;
    }
    public void setHname(string hname)
    {
        this.hname = hname;
    }
    public string getBrand()
    {
        return brand;
    }
    public void setBrand(string brand)
    {
        this.brand = brand;
    }
    public int getPrice()
    {
        return price;
    }
    public void setPrice(int price)
    {
        this.price = price;
    }
    public bool getAvailable()
    {
        return available;
    }
    public void setAvailable(bool available)
    {
        this.available = available;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
