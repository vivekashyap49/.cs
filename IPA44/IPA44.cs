using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA44_IPA44
{

public class IPA44 {
    public static void Main(string[] args) {
        Scanner sc= new Scanner();
        Rectangle[] r = new Rectangle[2];
        for (int i = 0; i < r.Length; i++) {
            double a = sc.nextDouble();sc.nextLine();
            double b= sc.nextDouble();sc.nextLine();

            r[i] = new Rectangle(a, b);
        }
        double[] area = calculateArea(r);
        double[] per = calculatePerimeter(r);
        if(area != null && per != null)
        {
            for (int i = 0; i < 2; i++) {
                Console.WriteLine(area[i].ToString("0.0################", CultureInfo.InvariantCulture));
                Console.WriteLine(per[i].ToString("0.0################", CultureInfo.InvariantCulture));
            }
        }
        else
        {
            Console.WriteLine("Data not found");
        }
    }
    public static double[] calculateArea(Rectangle[]r)
    {
        double[] arr = new double[0];
        for (int i = 0; i < r.Length; i++) {
            double area = r[i].getL() * r[i].getB();
            arr = JavaCompat.CopyOf(arr, arr.Length+1);
            arr[arr.Length-1] = area;
        }
        if(arr.Length!=0)
        {
            return arr;
        }
        return null;
    }
    public static double[] calculatePerimeter(Rectangle[]r)
    {
        double[] ar = new double[0];
        for (int i = 0; i < r.Length; i++) {
            double per = 2 * (r[i].getL() + r[i].getB());
            ar = JavaCompat.CopyOf(ar, ar.Length+1);
            ar[ar.Length-1] = per;
        }
        if(ar.Length>0)
        {
            return ar;
        }
        return null;
    }
}
public class Rectangle
{
    private double l;
    private double b;
    public Rectangle(double l, double b) {
        this.l = l;
        this.b = b;
    }
    public double getL() {
        return l;
    }
    public void setL(double l) {
        this.l = l;
    }
    public double getB() {
        return b;
    }
    public void setB(double b) {
        this.b = b;
    } 
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
