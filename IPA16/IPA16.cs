using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA16_IPA16
{

public class IPA16
{
    public static void Main(string[] args) 
    {
        Scanner sc = new Scanner();
        NavalVessel[] n = new NavalVessel[4];
        for (int i = 0; i < n.Length; i++) 
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            string e = sc.nextLine();

            n[i] = new NavalVessel(a,b,c,d,e);
        }
        int perc = sc.nextInt();sc.nextLine();
        string pur = sc.nextLine();
        int ans1 = findAvgVoyagesByPct(n,perc);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        NavalVessel[] ans2 = findVesselByGrade(n,pur);
        if(ans2!=null)
        {
            for (int i = 0; i < ans2.Length; i++) 
            {
                int per = ans2[i].getComp()*100/ans2[i].getPlan();
                if(per == 100)
                {
                    Console.WriteLine(ans2[i].getName()+"%Star");
                }
                else if(per>=80 && per<=99)
                {
                    Console.WriteLine(ans2[i].getName()+"%Leader");
                }
                else if(per<=79 && per>=55)
                {
                    Console.WriteLine(ans2[i].getName()+"%Inspirer");
                }
                else
                {
                    Console.WriteLine(ans2[i].getName()+"%Striver");
                }
            }
        }
        else
        {
            Console.WriteLine("No Naval Vessel is available with the specified purpose");
        }
    }
    public static int findAvgVoyagesByPct(NavalVessel[]n, int p)
    {
        int count=0, sum=0;
        for (int i = 0; i < n.Length; i++) {
            if(n[i].getComp()*100/n[i].getPlan()>=p)
            {
                sum+=n[i].getComp();
                count++;
            }
        }
        if(count>0)
        {
            int avg = sum/count;
            return avg;
        }
        else
        {
            return 0;
        }
    }
    public static NavalVessel[] findVesselByGrade(NavalVessel[]n, string p)
    {
        NavalVessel[] arr = new NavalVessel[0];
        for (int i = 0; i < n.Length; i++) 
        {
            if(string.Equals(n[i].getPurpose(), p, StringComparison.OrdinalIgnoreCase))
            {
                arr = JavaCompat.CopyOf(arr, arr.Length+1);
                arr[arr.Length-1]=n[i];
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
public class NavalVessel
{
    public int id, plan, comp;
    public string name, purpose;

    public NavalVessel(int id, string name, int plan, int comp, string purpose)
    {
      this.name=name;
        this.plan = plan;
        this.comp = comp;
        this.purpose = purpose;
    }

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public int getPlan() {
        return plan;
    }

    public void setPlan(int plan) {
        this.plan = plan;
    }

    public int getComp() {
        return comp;
    }

    public void setComp(int comp) {
        this.comp = comp;
    }

    public string getName() {
        return name;
    }

    public void setName(string name) {
        this.name = name;
    }

    public string getPurpose() {
        return purpose;
    }

    public void setPurpose(string purpose) {
        this.purpose = purpose;
    
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
