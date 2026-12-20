using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA17_IPA17
{

public class IPA17 
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Stu[] s = new Stu[4];
        for (int i = 0; i < s.Length; i++) 
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            char d = sc.nextLine()[0];
            string e = sc.nextLine();
            string t="",m="",y="";
            for(int j=0; j<e.Length; j++)
            {
                if(j<2)
                {
                    t = t+e[j];
                }
                else if(j>2 && j<5)
                {
                    m = m+e[j];
                }
                else if(j>5)
                {
                    y = y+e[j];
                }
            }

            s[i] = new Stu(a,b,c,d,t,m,y);
        }
        char g = sc.nextLine()[0];
        int monthInput = sc.nextInt();sc.nextLine();
        Stu[] ans1 = findStudentByGradeAndMonth(s,g,monthInput);
        if(ans1!=null)
        {
            for (int i = 0; i < ans1.Length; i++) 
            {
                Console.WriteLine(ans1[i].getName());
                Console.WriteLine(ans1[i].getSub());
            }
            Console.WriteLine(ans1.Length);
        }
        else
        {
            Console.WriteLine("No student found");
        }
    }
    public static Stu[] findStudentByGradeAndMonth(Stu[]s, char g, int m)
    {
        Stu[] arr = new Stu[0];
        for (int i = 0; i < s.Length; i++) {
            int mon = int.Parse(s[i].getMonth());
            if(s[i].getGrade()==g && mon == m)
            {
                arr = JavaCompat.CopyOf(arr,arr.Length+1);
                arr[arr.Length-1] = s[i];
            }
        }
        Stu data;
        for (int i = 0; i < arr.Length-1; i++) 
        {
            for (int j = i+1; j < arr.Length; j++) 
            {
                if(arr[i].getRoll()>arr[j].getRoll())
                {
                    data = arr[i];
                    arr[i]=arr[j];
                    arr[j]=data;
                }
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
public class Stu
{
    private int roll;
    private string name;
    private string sub;
    private string day;
    private string month;
    private string year;
    private char grade;

    public Stu(int roll, string name, string sub, char grade, string day, string month, string year)
    {
        this.roll = roll;
        this.name = name;
        this.sub = sub;
        this.grade = grade;
        this.day = day;
        this.month = month;
        this.year =year;
    }

    public int getRoll() {
        return roll;
    }

    public void setRoll(int roll) {
        this.roll = roll;
    }

    public string getName() {
        return name;
    }

    public void setName(string name) {
        this.name = name;
    }

    public string getSub() {
        return sub;
    }

    public void setSub(string sub) {
        this.sub = sub;
    }

    public string getDay() {
        return day;
    }

    public void setDay(string day) {
        this.day = day;
    }

    public string getMonth()
    {
        return month;
    }
    public void setMonth(string month)
    {
        this.month = month;
    }
    public string getYear() {
        return year;
    }

    public void setYear(string year) {
        this.year = year;
    }

    public char getGrade() {
        return grade;
    }

    public void setGrade(char grade) {
        this.grade = grade;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
