using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA45_Solution
{

    public class Solution {
        
        public static void Main(string[] args) {
            
            Scanner sc = new Scanner();
            
            string n = sc.nextLine();
            int a = sc.nextInt();
            double s = sc.nextDouble();

            Employee e = new Employee(n,a,s);

            double yearlySalary = calculateYearlySalary(e);
            double tax = calculateTax(e);
            
            if(yearlySalary != 0 && tax != 0)
            {
                Console.WriteLine("Yearly salary of "+e.getName()+": "+yearlySalary.ToString("0.0################", CultureInfo.InvariantCulture));
                Console.WriteLine("Tax to be paid by "+e.getName()+": "+tax.ToString("0.0################", CultureInfo.InvariantCulture));
            }
        }
        
        public static double calculateYearlySalary(Employee emp) 
        {
            if (emp.getSalary() > 0) 
            {
                return emp.getSalary() * 12;
            }
            return 0;
        }
        
        public static double calculateTax(Employee emp) 
        {
            double yearlySalary = calculateYearlySalary(emp);
            double tax = 0;
            if (yearlySalary > 0) {
                if (yearlySalary <= 50000) 
                {
                    tax = yearlySalary * 0.10;
                } 
                else if (yearlySalary <= 100000 && yearlySalary>50000) 
                {
                    tax = (50000 * 0.10) + ((yearlySalary - 50000) * 0.20);
                } 
                else 
                {
                    tax = (50000 * 0.10) + (50000 * 0.20) + ((yearlySalary - 100000) * 0.30);
                }
            }
            return tax;
        }
    }

    public class Employee {
        
        private string name;
        private int age;
        private double salary;
        
        public Employee(string name, int age, double salary) {
            this.name = name;
            this.age = age;
            this.salary = salary;
        }

        public string getName() {
            return name;
        }

        public void setName(string name) {
            this.name = name;
        }

        public int getAge() {
            return age;
        }

        public void setAge(int age) {
            this.age = age;
        }

        public double getSalary() {
            return salary;
        }

        public void setSalary(double salary) {
            this.salary = salary;
        }
        
    }


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
