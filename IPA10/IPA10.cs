using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA10_IPA10
{

public class IPA10 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Employee[] emp = new Employee[4];
        for (int i = 0; i < emp.Length; i++) 
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();
            bool e = sc.nextBoolean();sc.nextLine();

            emp[i] = new Employee(a,b,c,d,e);
        }
        string br = sc.nextLine();
        int ans1 = CountOfEmployee(emp,br);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else{
            Console.WriteLine("No such Employees");
        }
        Employee[] ans2 = EmployeeWithSecondHighestRating(emp);
        if(ans2!=null)
        {
            for (int i = 0; i < ans2.Length; i++) {
                if(ans2[i].getRating()>ans2[i+1].getRating())
                {
                    Console.WriteLine(ans2[i+1].getId());
                    Console.WriteLine(ans2[i+1].getName());
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("All Employees using company transport");
        }
    }
    public static int CountOfEmployee(Employee[]e, string b)
    {
        int count = 0;
        for (int i = 0; i < e.Length; i++) {
            if(string.Equals(e[i].getBranch(), b, StringComparison.OrdinalIgnoreCase) && e[i].getTransport()==true)
            {
                count++;
            }
        }
        if(count>0)
        {
            return count;
        }
        else{
            return 0;
        }
    }
    public static Employee[] EmployeeWithSecondHighestRating(Employee[] e)
    {
        Employee[] sec = new Employee[0];
        Employee del;
        for (int i = 0; i < e.Length; i++) {
            if(e[i].getTransport()==false)
            {
                sec = JavaCompat.CopyOf(sec, sec.Length+1);
                sec[sec.Length-1] = e[i];
            }
        }
        for (int i = 0; i < sec.Length; i++) {
            for (int j = i; j < sec.Length; j++) {
                if(sec[i].getRating()<sec[j].getRating())
                {
                    del = sec[i];
                    sec[i]=sec[j];
                    sec[j]=del;
                }   
            }
        }
        if(sec.Length>0)
        {
            return sec;
        }
        else
        {
            return null;
        }
    }
}
class Employee
{
    private int Id;
    private string name;
    private string branch;
    private double rating;
    private bool transport;

    public Employee(int Id, string name, string branch, double rating, bool transport)
    {
        this.Id = Id;
        this.name = name;
        this.branch = branch;
        this.rating = rating;
        this.transport = transport;
    }

    public int getId()
    {
        return Id;
    }
    public void setId(int Id)
    {
        this.Id = Id;
    }
    public string getName()
    {
        return name;
    }
    public void setName(string name)
    {
        this.name = name;
    }
    public string getBranch()
    {
        return branch;
    }
    public void setBranch(string branch)
    {
        this.branch = branch;
    }
    public double getRating()
    {
        return rating;
    }
    public void setRating(double rating)
    {
        this.rating = rating;
    }
    public bool getTransport()
    {
        return transport;
    }
    public void setTransport(bool transport)
    {
        this.transport= transport;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
