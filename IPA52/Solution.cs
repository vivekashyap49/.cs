using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA52_Solution
{

public class Solution {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Employee[] emp = new Employee[5];
        for (int i = 0; i < emp.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            int e = sc.nextInt();sc.nextLine();

            emp[i] = new Employee(a,b,c,d,e);
        }
        int sal = sc.nextInt();sc.nextLine();
        string dept = sc.nextLine();
        string[] ans1 = findDept(emp,sal);
        if(ans1!=null)
        {
            string dep = JavaCompat.JoinArray(ans1);
            string de = dep.Substring(1,dep.Length-1);
            Console.WriteLine(de);
        }
        else
        {
            Console.WriteLine("No Department found");
        }
        int ans2 = findSecondHighestSalary(emp,dept);
        if(ans2!=0)
        {
            Console.WriteLine(ans2);
        }
        else
        {
            Console.WriteLine("No data found");
        }
    }
    public static string[] findDept(Employee[] e, int s)
    {
        string[] d = new string[0];
        for (int i = 0; i < e.Length; i++) {
            if(e[i].getSalary()==s && e[i].getRating()>=3)
            {
                d = JavaCompat.CopyOf(d,d.Length+1);
                d[d.Length-1] = e[i].getDept();
            }
        }
        if(d.Length>0)
        {
            return d;
        }
        return null;
    }
    public static int findSecondHighestSalary(Employee[] e, string d)
    {
        int[] sal = new int[0];
        for (int i = 0; i < e.Length; i++) {
            if(string.Equals(e[i].getDept(), d, StringComparison.OrdinalIgnoreCase))
            {
                sal = JavaCompat.CopyOf(sal, sal.Length+1);
                sal[sal.Length-1] = e[i].getSalary();
                Array.Sort(sal);
            }
        }
        if(sal.Length>0)
        {
            for (int i = 0; i < sal.Length; i++) {
                if(sal[i]<sal[i+1])
                {
                    return sal[i];
                }
            }
        }
        return 0;
    }
}
class Employee
{
    public int id, rating, salary;
    public string name, dept;
    public Employee(int id, string name, string dept, int rating, int salary) {
        this.id = id;
        this.rating = rating;
        this.salary = salary;
        this.name = name;
        this.dept = dept;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public int getRating() {
        return rating;
    }
    public void setRating(int rating) {
        this.rating = rating;
    }
    public int getSalary() {
        return salary;
    }
    public void setSalary(int salary) {
        this.salary = salary;
    }
    public string getName() {
        return name;
    }
    public void setName(string name) {
        this.name = name;
    }
    public string getDept() {
        return dept;
    }
    public void setDept(string dept) {
        this.dept = dept;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
