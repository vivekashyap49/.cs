using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA54_Solution
{

public class Solution
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Course[] course = new Course[4];
        for (int i = 0; i < course.Length; i++) {
            int a = int.Parse(sc.nextLine());
            string b = sc.nextLine();
            double c = sc.nextDouble();sc.nextLine();
            string d = sc.nextLine();
            bool e = sc.nextBoolean();sc.nextLine();
            course[i] = new Course(a, b, c, d, e);
        }
        double g = sc.nextDouble();sc.nextLine();
        string f = sc.nextLine();
        int ans = CountCourse(course,f,g);
        if(ans>0)
        {
            Console.WriteLine(ans);
        }
        else
        {
            Console.WriteLine("No course found");
        }
    }
    public static int CountCourse(Course[] c, string f, double g)
    {
        int count=0;
        for (int i = 0; i < c.Length; i++) {
            if(c[i].isCertificate()==true && c[i].getRating()>=g && string.Equals(c[i].getMode(), f, StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }
        return count;
    }
}
public class Course
{
    private int id;
    private string name;
    private double rating;
    private string mode;
    private bool certificate;
    public Course(int id, string name, double rating, string mode, bool certificate) {
        this.id = id;
        this.name = name;
        this.rating = rating;
        this.mode = mode;
        this.certificate = certificate;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public string getName() {
        return name;
    }
    public void setName(string name) {
        this.name = name;
    }
    public double getRating() {
        return rating;
    }
    public void setRating(double rating) {
        this.rating = rating;
    }
    public string getMode() {
        return mode;
    }
    public void setMode(string mode) {
        this.mode = mode;
    }
    public bool isCertificate() {
        return certificate;
    }
    public void setCertificate(bool certificate) {
        this.certificate = certificate;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
