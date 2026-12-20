using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA32_MyClass
{

public class MyClass {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        TravelAgencies[] ta = new TravelAgencies[4];
        for(int i =0; i<ta.Length; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            bool e = sc.nextBoolean();

            ta[i] = new TravelAgencies(a,b,c,d,e);
        }

        int res1 = findAgencyWithHighestPackagePrice(ta);
        Console.WriteLine(res1);
        int regNo = sc.nextInt();sc.nextLine();
        string packageType = sc.nextLine();
        TravelAgencies res2 = agencyDetailsForGivenIdAndType(ta,regNo,packageType);
        if(res2!=null)
        {
            Console.WriteLine(res2.getAgencyName()+":"+res2.getPrice());
        }
        
    }
    public static int findAgencyWithHighestPackagePrice(TravelAgencies[] ta)
    {
        int max = 0;
        for(int i=0; i<ta.Length; i++)
        {
            if(ta[i].getPrice()>max)
            {
                max = ta[i].getPrice();
            }
        }
        if(max>0)
        {
            return max;
        }
        else
        {
            return 0;
        }
    }
    public static TravelAgencies agencyDetailsForGivenIdAndType(TravelAgencies[] ta, int reg, string pt)
    {
        for(int i=0; i<ta.Length; i++)
        {
            if(ta[i].getFlightFacility()==true && ta[i].getRegno()==reg && string.Equals(ta[i].getPackageType(), pt, StringComparison.OrdinalIgnoreCase))
            {
                return ta[i];
            }
        }
        return null;
    }
}
public class TravelAgencies
{
    public int regno;
    public string agencyName;
    public string packageType;
    public int price;
    public bool flightFacility;
// constructor
    public TravelAgencies(int regno, string agencyName, string packageType, int price, bool flightFacility)
    {
        this.regno = regno;
        this.agencyName = agencyName;
        this.packageType = packageType;
        this.price = price;
        this.flightFacility = flightFacility;
    }
// getter method, setter method
    public int getRegno()
    {
        return regno;
    }
    public void setRegno(int regno)
    {
        this.regno = regno;
    }
    public string getAgencyName()
    {
        return agencyName;
    }
    public void setAgencyName(string agencyName)
    {
        this.agencyName = agencyName;
    }
    public string getPackageType()
    {
        return packageType;
    }
    public void setPackageType(string packageType)
    {
        this.packageType = packageType;
    }
    public int getPrice()
    {
        return price;
    }
    public void setPrice(int price)
    {
        this.price = price;
    }
    public bool getFlightFacility()
    {
        return flightFacility;
    }
    public void setFlightFacility(bool flightFacility)
    {
        this.flightFacility = flightFacility;
    }
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
