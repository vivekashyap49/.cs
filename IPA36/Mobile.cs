using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA36_Mobile
{

public class Mobile {
    public static void Main(string[] args) 
    {
        Scanner sc = new Scanner();
        MobileDetails[] mb = new MobileDetails[5];
        for (int i = 0; i < mb.Length; i++) 
        {
            int a = sc.nextInt();sc.nextLine();
            int b = sc.nextInt();sc.nextLine();
            string c = sc.nextLine();
            bool d = sc.nextBoolean();sc.nextLine();

            mb[i] = new MobileDetails(a, b, c, d);
        }
        string br = sc.nextLine();
        int ans1 = getTotalPrice(mb,br);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else
        {
            Console.WriteLine("There are no mobile with given brand");
        }
        MobileDetails[] ans2 = getSecondMin(mb);
        if(ans2!=null)
        {
            for (int i = 0; i < ans2.Length; i++) {
                Console.WriteLine(ans2[i].getBrand()+" : "+ans2[i].getPrice());
            }
        }
        else
        {
            Console.WriteLine("Prices are same");
        }
    }
    public static int getTotalPrice(MobileDetails[] m, string b)
    {
        int sum = 0;
        for (int i = 0; i < m.Length; i++) {
            if(string.Equals(m[i].getBrand(), b, StringComparison.OrdinalIgnoreCase))
            {
                sum += m[i].getPrice();
            }
        }
        if(sum>0)
        {
            return sum;
        }
        return 0;
    }
    public static MobileDetails[] getSecondMin(MobileDetails[] m)
    {
        MobileDetails[] arr = new MobileDetails[0];
        
        for (int i = 0; i < m.Length-1; i++) 
        {
            for (int j = i+1; j < m.Length; j++) 
            {
                if(m[i].getPrice() > m[j].getPrice())
                {
                    MobileDetails k = m[i];
                    m[i] = m[j];
                    m[j] = k;
                }
            }
        }
        
        for (int i = 1; i < m.Length; i++) {
            if(m[0].getPrice()<m[i].getPrice())
            {
                arr = JavaCompat.CopyOf(arr,arr.Length+1);
                arr[arr.Length-1] = m[i];
                break;
            }
        }
        for (int j = 0; j < m.Length; j++) 
        {
            if(arr[0].getPrice()==m[j].getPrice() && arr[0].getId()!=m[j].getId()) 
            {
                arr = JavaCompat.CopyOf(arr,arr.Length+1);
                arr[arr.Length-1] = m[j];
            }
        }
        if(arr.Length>0)
        {
            return arr;
        }
        return null;
    } 
}
public class MobileDetails
{
    private int id;
    private int price;
    private string brand;
    private bool flagShip;
    
    public MobileDetails(int id, int price, string brand, bool isFlagShip) {
        this.id = id;
        this.price = price;
        this.brand = brand;
        this.flagShip = isFlagShip;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public int getPrice() {
        return price;
    }
    public void setPrice(int price) {
        this.price = price;
    }
    public string getBrand() {
        return brand;
    }
    public void setBrand(string brand) {
        this.brand = brand;
    }
    public bool isFlagShip() {
        return flagShip;
    }
    public void setFlagShip(bool isFlagShip) {
        this.flagShip = isFlagShip;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
