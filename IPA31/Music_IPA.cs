using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA31_Music_IPA
{

public class Music_IPA{

     public static void Main(string[] args){
        Scanner sc = new Scanner();
        Music[] m = new Music[4];
        for(int i=0; i<4; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();
            m[i] = new Music(a,b,c,d);
        }
        int num = sc.nextInt();sc.nextLine();
        double dur = sc.nextDouble(); sc.nextLine();
        int ans1 = findAvg(m,num);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else
        {
            Console.WriteLine("No playlist found.");
        }
        string[] ans2 = SortDur(m, dur);
        if(ans2!=null)
        {
            for(int i=0; i<ans2.Length; i++)
            {
                Console.WriteLine(ans2[i]);
            }
        }
        else
        {
            Console.WriteLine("No playlist found with mentioned attribute.");
        }
     }
     public static int findAvg(Music[] m, int num)
     {
         int k =0, sum=0;
         for(int i=0; i<m.Length; i++)
         {
             if(m[i].getCount()>num)
             {
                 sum = sum+m[i].getCount();
                 k++;
             }
         }
         if(k>0)
         {
             int avg = sum/k;
             return avg;
         }
         else
         {
             return 0;
         }
     }
     public static string[] SortDur(Music[] m, double d)
     {
         string[] t = new string[0];
         double[] du = new double[0]; 
         for(int i=0; i<m.Length; i++)
         {
             if(m[i].getDuration()>d)
             {
                 du = JavaCompat.CopyOf(du, du.Length+1);
                 du[du.Length-1] = m[i].getDuration();
                 Array.Sort(du);
             }
         }
         for(int i=0; i<du.Length; i++)
         {
            for (int j = 0; j < m.Length; j++)
            {
                if(m[j].getDuration()==du[i])
                {
                    t = JavaCompat.CopyOf(t, t.Length+1);
                    t[t.Length-1]=m[j].getType();
                }
            }
         }
         if(t.Length>0)
         {
             return t;
         }
         else
         {
             return null;
         }
     }
}
public class Music
{
    public int pNo, count;
    public string type;
    public double duration;
    
    public Music(int pNo, string type, int count, double duration)
    {
        this.pNo = pNo;
        this.type = type;
        this.count = count;
        this.duration = duration;
    }
    
    public int getPNo()
    {
        return pNo;
    }
    public void setPNo(int pNo)
    {
        this.pNo = pNo;
    }
    public string getType()
    {
        return type;
    }
    public void setType(string type)
    {
        this.type = type;
    }
    public int getCount()
    {
        return count;
    }
    public void setCount(int count)
    {
        this.count = count;
    }
    public double getDuration()
    {
        return duration;
    }
    public void setDuration(double duration)
    {
        this.duration = duration;
    }
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
