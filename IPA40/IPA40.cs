using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA40_IPA40
{

public class IPA40 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Car[] car = new Car[4];
        for (int i = 0; i < car.Length; i++) {
            string a = sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();

            car[i] = new Car(a,b,c,d);
        }
        string make = sc.nextLine();
        string model = sc.nextLine();

        Car ans1 = findMostExpensiveCar(car);
        if(ans1 != null)
        {
            Console.WriteLine(ans1.getMake());
            Console.WriteLine(ans1.getModel());
            Console.WriteLine(ans1.getPrice().ToString("0.0################", CultureInfo.InvariantCulture));
            Console.WriteLine(ans1.getYear());
        }
        else
        {
            Console.WriteLine("Sorry - No car is available");
        }

        Car ans2 = getCarByMakeAndModel(car,make,model);
        if(ans2 != null)
        {
            Console.WriteLine(ans2.getYear());
            Console.WriteLine(ans2.getPrice().ToString("0.0################", CultureInfo.InvariantCulture));
        }
        else
        {
            Console.WriteLine("Sorry - No car is available");
        }
    }
    public static Car findMostExpensiveCar(Car[] c)
    {
        for (int i = 0; i < c.Length; i++) {
            for (int j = i; j < c.Length; j++) {
                if(c[i].getPrice()>c[j].getPrice())
                {
                    Car h = c[i];
                    c[i] = c[j];
                    c[j] = h;
                }
            }
        }
        if(c.Length>0)
        {
            return c[c.Length-1];
        }
        return null;
    }
    public static Car getCarByMakeAndModel(Car[] c,string m, string n)
    {
        for (int i = 0; i < c.Length; i++) {
            if(string.Equals(c[i].getMake(), m, StringComparison.OrdinalIgnoreCase) && string.Equals(c[i].getModel(), n, StringComparison.OrdinalIgnoreCase))
            {
                return c[i];
            }
        }
        return null;
    }
}
public class Car
{
    private string make;
    private string model;
    private int year;
    private double price;
    public Car(string make, string model, int year, double price) {
        this.make = make;
        this.model = model;
        this.year = year;
        this.price = price;
    }
    public string getMake() {
        return make;
    }
    public void setMake(string make) {
        this.make = make;
    }
    public string getModel() {
        return model;
    }
    public void setModel(string model) {
        this.model = model;
    }
    public int getYear() {
        return year;
    }
    public void setYear(int year) {
        this.year = year;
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
