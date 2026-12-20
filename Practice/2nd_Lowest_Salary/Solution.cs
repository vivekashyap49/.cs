using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Practice_2nd_Lowest_Salary_Solution
{

public class Solution
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        int n = sc.nextInt();sc.nextLine();
        Employee[] emp = new Employee[n];
            for(int i=0; i<n; i++)
            {
                int a = sc.nextInt();sc.nextLine();
                string b = sc.nextLine();
                int c = sc.nextInt();sc.nextLine();
                char d = sc.next()[0];sc.nextLine();
                double e = sc.nextDouble();sc.nextLine();

                emp[i] = new Employee(a,b,c,d,e);
            }
        int age = sc.nextInt();
        Employee[] ans1 = getEmployeeWithSecondLowestSalary(emp);
        if(ans1!=null)
        {
            for(int i=0; i<ans1.Length; i++)
            {
                Console.WriteLine(ans1[i].getId()+"#"+ans1[i].getName());
            }
        }
        else
        {
            Console.WriteLine("Null");
        }
        int ans2 = countEmployeesBasedOnAge(emp,age);
        if(ans2!=0)
        {
            Console.WriteLine(ans2);
        }
        else
        {
            Console.WriteLine("No employee found for the given age");
        }
    }
    public static Employee[] getEmployeeWithSecondLowestSalary(Employee[] e)
    {
        Employee[] det = new Employee[0];
        if(e.Length>1)
        {
            for(int i=0; i<e.Length; i++)
            {
                for(int j=i; j<e.Length; j++)
                {
                    if(e[i].getSalary()>e[j].getSalary())
                    {
                        Employee k = e[i];
                        e[i] = e[j];
                        e[j] = k;
                    }
                }
            }
            Employee min = e[0];
            for(int i=0; i<e.Length; i++)
            {
                if(e[i].getSalary()>e[0].getSalary())
                {
                    det = JavaCompat.CopyOf(det, det.Length+1);
                    det[det.Length-1] = e[i];
                    break;
                }
            }
            for(int i=0; i<e.Length; i++)
            {
                if(det[0].getSalary() == e[i].getSalary() && e[i].getId()!=det[0].getId())
                {
                    det = JavaCompat.CopyOf(det, det.Length+1);
                    det[det.Length-1] = e[i];
                }
            }
            return det;
        }        
        return null;    
    }
    public static int countEmployeesBasedOnAge(Employee[] e, int a)
    {
        int count = 0;
        for(int i=0; i<e.Length; i++)
        {
            if(e[i].getAge()==a)
            {
                count++;
            }
        }
        return count;
    }
}
public class Employee
{
    private int id;
    private string name;
    private int age;
    private char gender;
    private double salary;

    public Employee(int id, string name, int age, char gender, double salary)
    {
        this.id = id;
        this.name = name;
        this.age = age;
        this.gender = gender;
        this.salary = salary;
    }

    public int getId()
    {
        return this.id;
    }
    public void setId(int id)
    {
        this.id = id;
    }
    public string getName()
    {
        return this.name;
    }
    public void setName(string name)
    {
        this.name = name;
    }
    public int getAge()
    {
        return this.age;
    }
    public void setAge(int age)
    {
        this.age = age;
    }
    public char getGender()
    {
        return this.gender;
    }
    public void setGender(char gender)
    {
        this.gender = gender;
    }
    public double getSalary()
    {
        return this.salary;
    }
    public void setSalary(double salary)
    {
        this.salary = salary;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
