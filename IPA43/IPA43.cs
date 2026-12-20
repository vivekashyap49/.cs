using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA43_IPA43
{

public class IPA43 {
    public static void Main(string[] args) {
        Scanner sc= new Scanner();
        Student[] s = new Student[4];
        for (int i = 0; i < s.Length; i++) {
            string a = sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            char d = sc.nextLine()[0];
            string e = sc.nextLine();
            int f = sc.nextInt();sc.nextLine();
            double g = sc.nextDouble();sc.nextLine();

            s[i] = new Student(a,b,c,d,e,f,g);
        }
        string course = sc.nextLine();
        double ans1 = calculateAverageGPA(s);
        if(ans1 != 0)
        {
            JavaCompat.Printf("%.1f",ans1);
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Sorry - No students are available");
        }
        Student[] ans2 = getStudentsByCourse(s, course);
        if(ans2 != null)
        {
            for (int i = 0; i < ans2.Length; i++) {
                Console.WriteLine(ans2[i].getN());
                Console.WriteLine(ans2[i].getR());
                Console.WriteLine(ans2[i].getGpa());
            }
        }
        else
        {
            Console.WriteLine("Sorry - No students are available for the given course");
        }
    }
    public static double calculateAverageGPA(Student[] s)
    {
        double sum = 0;
        int c=0;
        for (int i = 0; i < s.Length; i++) {
            sum += s[i].getGpa();
            c++;
        }
        if(c>0)
        {
            double avg = sum/c;
            return avg;
        }
        return 0;
    }
    public static Student[] getStudentsByCourse(Student[] s, string c)
    {
        Student[] arr = new Student[0];
        for (int i = 0; i < s.Length; i++) 
        {
            if(string.Equals(s[i].getC(), c, StringComparison.OrdinalIgnoreCase))
            {
                arr = JavaCompat.CopyOf(arr, arr.Length+1);
                arr[arr.Length-1] = s[i];
            }    
        }
        if(arr.Length>0)
        {
            return arr;
        }
        return null;
    }
}
public class Student
{
    public string n, r;
    public int a;
    public char g;
    public string c;
    public int s;
    public double gpa;
    public Student(string n, string r, int a, char g, string c, int s, double gpa) {
        this.n = n;
        this.r = r;
        this.a = a;
        this.g = g;
        this.c = c;
        this.s = s;
        this.gpa = gpa;
    }
    public string getN() {
        return n;
    }
    public void setN(string n) {
        this.n = n;
    }
    public string getR() {
        return r;
    }
    public void setR(string r) {
        this.r = r;
    }
    public int getA() {
        return a;
    }
    public void setA(int a) {
        this.a = a;
    }
    public char getG() {
        return g;
    }
    public void setG(char g) {
        this.g = g;
    }
    public string getC() {
        return c;
    }
    public void setC(string c) {
        this.c = c;
    }
    public int getS() {
        return s;
    }
    public void setS(int s) {
        this.s = s;
    }
    public double getGpa() {
        return gpa;
    }
    public void setGpa(double gpa) {
        this.gpa = gpa;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
