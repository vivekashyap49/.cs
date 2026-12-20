using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA25_IPA25
{

public class IPA25 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Cinema[] cn = new Cinema[4];
        for (int i = 0; i < cn.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            int d = sc.nextInt();sc.nextLine();

            cn[i] = new Cinema(a, b, c, d);
        }
        string dir = sc.nextLine();
        int rate = sc.nextInt();sc.nextLine();
        int bud = sc.nextInt();sc.nextLine();

        int ans1 = findAvgBudgetByDirector(cn,dir);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else{
            Console.WriteLine("Sorry - The given director has not yet directed any movie");
        }

        int ans2 =  getMovieByRatingBudget(cn, rate, bud);
        if(ans2!=0)
        {
            Console.WriteLine(ans2);
        }
        else
        {
            Console.WriteLine("Sorry - No movie is available with the specified rating and budget requirement");
        }
    }
    public static int findAvgBudgetByDirector(Cinema[] cn, string dir)
    {
        int sum = 0, count = 0;
        for (int i = 0; i < cn.Length; i++) {
            if(string.Equals(cn[i].getDirector(), dir, StringComparison.OrdinalIgnoreCase))
            {
                sum += cn[i].getBudget();
                count++;
            }
        }
        if(count>0)
        {
            int avg = sum/count;
            return avg;
        }
        else
        {
            return 0;
        }
    }
    public static int getMovieByRatingBudget(Cinema[] cn, int r, int b)
    {
        for (int i = 0; i < cn.Length; i++) {
            if(cn[i].getBudget()==b && cn[i].getRating()==r && b%r==0)
            {
                return cn[i].getId();
            }
        }
        return 0;
    }
}
public class Cinema
{
    private int id;
    private string director;
    private int rating, budget;

    public Cinema(int id, string director, int rating, int budget) {
        this.id = id;
        this.director = director;
        this.rating = rating;
        this.budget = budget;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public string getDirector() {
        return director;
    }
    public void setDirector(string director) {
        this.director = director;
    }
    public int getRating() {
        return rating;
    }
    public void setRating(int rating) {
        this.rating = rating;
    }
    public int getBudget() {
        return budget;
    }
    public void setBudget(int budget) {
        this.budget = budget;
    }

    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
