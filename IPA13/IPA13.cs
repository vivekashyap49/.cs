using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA13_IPA13
{

public class IPA13 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        AutonomousCar[] au = new AutonomousCar[4];
        for (int i = 0; i < au.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            string e = sc.nextLine();

            au[i] = new AutonomousCar(a,b,c,d,e);
        }
        string en = sc.nextLine();
        string br = sc.nextLine();
        int ans1 = findTestPassedByEnv(au,en);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else
        {
            Console.WriteLine("There are no tests passed in this particular environment");
        }
        AutonomousCar[] ans2 = updateCarGrade(au,br);
        if(ans2!=null)
        {
            for (int i = 0; i < ans2.Length; i++) {
                int grade = ans2[i].getPass()*100/ans2[i].getCon();
                if(grade>=80)
                {
                    Console.WriteLine(ans2[i].getBrand()+"::A1");
                }
                else
                {
                    Console.WriteLine(ans2[i].getBrand()+"::B2");
                }
            }
        }
        else
        {
            Console.WriteLine("No Car is available with the specified brand");
        }
    }
    public static int findTestPassedByEnv(AutonomousCar[] au, string en)
    {
        int sum = 0;
        for (int i = 0; i < au.Length; i++) {
            if(string.Equals(au[i].getEnv(), en, StringComparison.OrdinalIgnoreCase))
            {
                sum = sum+au[i].getPass();
            }
        }
        if(sum>0)
        {
            return sum;
        }
        else
        {
            return 0;
        }
    }
    public static AutonomousCar[] updateCarGrade(AutonomousCar[] au, string br)
    {
        AutonomousCar[] arr = new AutonomousCar[0];
        for (int i = 0; i < au.Length; i++) {
            if(string.Equals(au[i].getBrand(), br, StringComparison.OrdinalIgnoreCase))
            {
                arr = JavaCompat.CopyOf(arr, arr.Length+1);
                arr[arr.Length-1]=au[i];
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
class AutonomousCar
{
    private int id;
    private string brand;
    private int con;
    private int pass;
    private string env;

    public AutonomousCar(int id, string brand, int con, int pass, string env)
    {
        this.id = id;
        this.brand = brand;
        this.con = con;
        this.pass = pass;
        this.env = env;
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public string getBrand() {
        return brand;
    }

    public void setBrand(string brand) {
        this.brand = brand;
    }

    public int getCon() {
        return con;
    }

    public void setCon(int con) {
        this.con = con;
    }

    public int getPass() {
        return pass;
    }

    public void setPass(int pass) {
        this.pass = pass;
    }

    public string getEnv() {
        return env;
    }

    public void setEnv(string env) {
        this.env = env;
    }
    
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
