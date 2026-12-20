using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA42_IPA42
{

public class IPA42 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Student[] st = new Student[2];
        Faculty[] fa = new Faculty[2];
        for (int i = 0; i < st.Length; i++) {
            string a = sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            char d = sc.nextLine()[0];
            string e = sc.nextLine();
            string f = sc.nextLine();
            int g = sc.nextInt();sc.nextLine();
            double h = sc.nextDouble();sc.nextLine();

            st[i] = new Student(a,b,c,d,e,f,g,h);
        }
        for (int j = 0; j < fa.Length; j++) {
            string a = sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            char d = sc.nextLine()[0];
            string e = sc.nextLine();
            string f = sc.nextLine();
            string g = sc.nextLine();
            double h = sc.nextDouble();sc.nextLine();

            fa[j] = new Faculty(a,b,c,d,e,f,g,h);
        }
        Student ans1 = findHighestGPAStudent(st);
        if(ans1!=null)
        {
            Console.WriteLine(ans1.getRoll());
            Console.WriteLine(ans1.getCourse());
            Console.WriteLine(ans1.getGpa());
        }
        else
        {
            Console.WriteLine("Sorry - No student is available");
        }

        Faculty ans2 = findHighestPaidFaculty(fa);
        if(ans2!=null)
        {
            Console.WriteLine(ans2.getId());
            Console.WriteLine(ans2.getDept());
            Console.WriteLine(ans2.getSal().ToString("0.0################", CultureInfo.InvariantCulture));
        }
        else
        {
            Console.WriteLine("Sorry - No faculty is available");
        }
    }
    public static Student findHighestGPAStudent(Student[] s)
    {
        Student h = s[0];
        for (int i = 0; i < s.Length; i++) {
            if(s[i].getGpa()>h.getGpa())
            {
                h = s[i];
            }
        }
        if(h!=null)
        {
            return h;
        }
        return null;
    }
    public static Faculty findHighestPaidFaculty(Faculty[] f)
    {
        Faculty h = f[0];
        for (int i = 0; i < f.Length; i++) {
            if(f[i].getSal()>h.getSal())
            {
                h = f[i];
            }
        }
        if(h !=null)
        {
            return h;
        }
        return null;
    }
}
public class Person
{
    public string fn, ln;
    public int age;
    public char gen;
    public Person(string fn, string ln, int age, char gen) {
        this.fn = fn;
        this.ln = ln;
        this.age = age;
        this.gen = gen;
    }
    public string getFn() {
        return fn;
    }
    public void setFn(string fn) {
        this.fn = fn;
    }
    public string getLn() {
        return ln;
    }
    public void setLn(string ln) {
        this.ln = ln;
    }
    public int getAge() {
        return age;
    }
    public void setAge(int age) {
        this.age = age;
    }
    public char getGen() {
        return gen;
    }
    public void setGen(char gen) {
        this.gen = gen;
    }   
}
public class Student : Person
{
    public string roll, course;
    public int sem;
    public double gpa;
    public Student(string fn, string ln, int age, char gen, string roll, string course, int sem, double gpa) : base(fn, ln, age, gen) {
        this.roll = roll;
        this.course = course;
        this.sem = sem;
        this.gpa = gpa;
    }
    public string getRoll() {
        return roll;
    }
    public void setRoll(string roll) {
        this.roll = roll;
    }
    public string getCourse() {
        return course;
    }
    public void setCourse(string course) {
        this.course = course;
    }
    public int getSem() {
        return sem;
    }
    public void setSem(int sem) {
        this.sem = sem;
    }
    public double getGpa() {
        return gpa;
    }
    public void setGpa(double gpa) {
        this.gpa = gpa;
    }
}
public class Faculty : Person
{
    public string id, dept, des;
    public double sal;
    public Faculty(string fn, string ln, int age, char gen, string id, string dept, string des, double sal) : base(fn, ln, age, gen) {
        this.id = id;
        this.dept = dept;
        this.des = des;
        this.sal = sal;
    }
    public string getId() {
        return id;
    }
    public void setId(string id) {
        this.id = id;
    }
    public string getDept() {
        return dept;
    }
    public void setDept(string dept) {
        this.dept = dept;
    }
    public string getDes() {
        return des;
    }
    public void setDes(string des) {
        this.des = des;
    }
    public double getSal() {
        return sal;
    }
    public void setSal(double sal) {
        this.sal = sal;
    }  
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
