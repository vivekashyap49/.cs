using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA53_Solution
{

public class Solution {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Course[] co = new Course[4];
        for (int i = 0; i < co.Length; i++) {
            string a = sc.nextLine();
            int b = int.Parse(sc.nextLine());
            string c = sc.nextLine();
            bool d = sc.nextBoolean();sc.nextLine();

            co[i] = new Course(a,b,c,d);
        }
        string name = sc.nextLine();
        string status = findCourseStatus(co,name);
        if(status!=null)
        {
            Console.WriteLine(status);
        }
        else
        {
            Console.WriteLine("No course found");
        }
    }
    public static string findCourseStatus(Course[] c, string n)
    {
        for (int i = 0; i < c.Length; i++) {
            if(string.Equals(c[i].getName(), n, StringComparison.OrdinalIgnoreCase))
            {
                if(c[i].getNumber()>=1000)
                {
                    return "High";
                }
                else if(c[i].getNumber()>=500 && c[i].getNumber()<1000)
                {
                    return "Medium";
                }
                else
                {
                    return "Low";
                }
            }
        }
        return null;
    }
}
public class Course
{
    public string name, mode;
    public int number;
    public bool data;
    public Course(string name, int number,string mode, bool data) {
        this.name = name;
        this.mode = mode;
        this.number = number;
        this.data = data;
    }
    public string getName() {
        return name;
    }
    public void setName(string name) {
        this.name = name;
    }
    public string getMode() {
        return mode;
    }
    public void setMode(string mode) {
        this.mode = mode;
    }
    public int getNumber() {
        return number;
    }
    public void setNumber(int number) {
        this.number = number;
    }
    public bool isData() {
        return data;
    }
    public void setData(bool data) {
        this.data = data;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
