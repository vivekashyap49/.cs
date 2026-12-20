using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA14_IPA14
{

public class IPA14 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Movie[] m = new Movie[4];
        for (int i = 0; i < m.Length; i++) {
            string a = sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();

            m[i] = new Movie(a,b,c,d);
        }
        string Search = sc.nextLine();
        string[] ans1 = getMovieByGenre(m, Search);
        for (int i = 0; i < ans1.Length; i++) {
            Console.WriteLine(ans1[i]);
        }
    }
    public static string[] getMovieByGenre(Movie[] m, string s)
    {
        string[] arr = new string[0];
        for (int i = 0; i < m.Length; i++) {
            if(string.Equals(m[i].getGenre(), s, StringComparison.OrdinalIgnoreCase))
            {
                if(m[i].getBudget()>80000000)
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1]="High Budget Movie";
                }
                else
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1]="Low Budget Movie";
                }
            }
        }
        return arr;
    }
}

public class Movie
{
    public string mname, company, genre;
    public int budget;

    public Movie(string mname, string company, string genre, int budget)
    {
        this.mname = mname;
        this.company = company;
        this.genre = genre;
        this.budget = budget;
    }

    public string getMname() {
        return mname;
    }

    public void setMname(string mname) {
        this.mname = mname;
    }

    public string getCompany() {
        return company;
    }

    public void setCompany(string company) {
        this.company = company;
    }

    public string getGenre() {
        return genre;
    }

    public void setGenre(string genre) {
        this.genre = genre;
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
