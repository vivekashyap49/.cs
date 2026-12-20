using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA15_IPA15
{

public class IPA15 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Phone[] ph = new Phone[4];
        for (int i = 0; i < ph.Length; i++) 
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();

            ph[i] = new Phone(a,b,c,d);
        }
        string br = sc.nextLine();
        string os = sc.nextLine();
        int ans1 = findPriceForGivenBrand(ph,br);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else{
            Console.WriteLine("The given Brand is not available");
        }

        int ans2 = getPhoneIdBasedOnOs(ph,os);
        if(ans2!=0)
        {
            Console.WriteLine(ans2);
        }
        else
        {
            Console.WriteLine("No phones are available with specified os and price range");
        }
    }
    public static int findPriceForGivenBrand(Phone[] p, string br)
    {
        int sum = 0;
        for (int i = 0; i < p.Length; i++) {
            if(string.Equals(p[i].getBrand(), br, StringComparison.OrdinalIgnoreCase))
            {
                sum += p[i].getPrice();
            }
        }
        return sum;   
    }
    public static int getPhoneIdBasedOnOs(Phone[] p,string os)
    {
        for (int i = 0; i < p.Length; i++) {
            if(string.Equals(p[i].getOs(), os, StringComparison.OrdinalIgnoreCase) && p[i].getPrice()>=50000)
            {
                return p[i].getId();
            }
        }
        return 0;
    }
}
public class Phone
{
    public int id,price;
    public string os,brand;

    public Phone(int id, string os, string brand, int price)
    {
        this.id = id;
        this.os = os;
        this.brand=brand;
        this.price = price;
    }

    public int getId()
    {
        return id;
    }
    public void setId(int id)
    {
        this.id = id;
    }
    public string getOs()
    {
        return os;
    }
    public void setOs(string os)
    {
        this.os = os;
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
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
