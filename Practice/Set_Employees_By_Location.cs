using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Practice_Set_Employees_By_Location
{
/* Group the employees by city 

 * Input:
 * ----------------
 * Employee |      City
 * ---------------------
 * Arijit       Kolkata
 * Minaz        Mumbai
 * Rahul        Chennai
 * Rajesh       Kolkata
 * Sekhar       Chennai
 * Kasim        Chennai

 * Output:
 * ----------------
 * Kolkata: Arijit,Rajesh
 * Mumbai: Minaz
 * Chennai: Rahul,Sekhar,Kasim
 */

public class Set_Employees_By_Location {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        LinkedHashMap<string,string> emp = new LinkedHashMap<>();
        Console.Write("Number of Employee: ");
        int n = sc.nextInt();sc.nextLine();
        for (int i = 0; i < n; i++) {
            Console.Write((i+1)+"> Enter name: ");
            string name = sc.nextLine();
            Console.Write("Enter city: ");
            string city = sc.nextLine();
            emp[name] = city;
        }
        Console.WriteLine();
        // Show my data set
        for(Dictionary.Entry<string,string> data : emp.entrySet())
        {
            Console.WriteLine(data.getKey()+": "+data.getValue());
        }
        Console.WriteLine();

        LinkedHashMap<string,string> update = new LinkedHashMap<>();
        for(Dictionary.Entry<string,string> data : emp.entrySet())
        {
            if(!update.containsKey(data.getValue()))
            {
                update[data.getValue()] = data.getKey();
            }
            else
            {
                update[data.getValue()] = update.get(data.getValue()+","+data.getKey());
            }
        }
        // List data
        for(Dictionary.Entry<string,string> ans : update.entrySet())
        {
            Console.WriteLine(ans.getKey()+": "+ans.getValue());
        }
    }    
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
