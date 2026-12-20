using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA23_IPA23
{

public class IPA23 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Institution[] institutes = new Institution[4];
        for (int j = 0; j < institutes.Length; j++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            string e = sc.nextLine();

            institutes[j] = new Institution(a, b, c, d, e);
        }
        string loc = sc.nextLine();
        string n = sc.nextLine();
        int ans1 = FindNumClearancedByLoc(institutes,loc);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else
        {
            Console.WriteLine("There are no cleared students in this particular location");
        }
        Institution[] ans2 = UpdateInstitutionGrade(institutes,n);
        if(ans2!=null)
        {
            for (int i = 0; i < ans2.Length; i++) 
            {
                double rating = ans2[i].getPlaced()*100/ans2[i].getClear();
                if(rating>=80)
                {
                    Console.WriteLine(ans2[i].getName()+"::A");
                }
                else
                {
                    Console.WriteLine(ans2[i].getName()+"::B");
                }
            }
        }
        else
        {
            Console.WriteLine("No Institution is available with the specified name");
        }
    }
    public static int FindNumClearancedByLoc(Institution[] institutes, string l)
    {
        int sum = 0;
        for (int i = 0; i < institutes.Length; i++) {
            if(string.Equals(institutes[i].getLocation(), l, StringComparison.OrdinalIgnoreCase))
            {
                sum += institutes[i].getClear();
            }
        }
        return sum;
    }
    public static Institution UpdateInstitutionGrade(Institution[] institutes, string n)
    {
        foreach (Institution institution in institutes)
        {
            if (string.Equals(institution.getName(), n, StringComparison.OrdinalIgnoreCase))
            {
                double rating = institution.getPlaced() * 100.0 / institution.getClear();
                institution.setGrade(rating >= 80 ? "A" : "B");
                return institution;
            }
        }

        return null;
    }
}
public class Institution
{
    private int id,placed,clear;
    private string name, location, grade;
    public Institution(int id, string name, int placed, int clear, string location) {
        this.id = id;
        this.clear = clear;
        this.name = name;
        this.placed = placed;
        this.location = location;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public int getClear() {
        return clear;
    }
    public void setClear(int clear) {
        this.clear = clear;
    }
    public string getName() {
        return name;
    }
    public void setName(string name) {
        this.name = name;
    }
    public int getPlaced() {
        return placed;
    }
    public void setPlaced(int placed) {
        this.placed = placed;
    }
    public string getLocation() {
        return location;
    }
    public void setLocation(string location) {
        this.location = location;
    }
    public string getGrade() {
        return grade;
    }
    public void setGrade(string grade) {
        this.grade = grade;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
