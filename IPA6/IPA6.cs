using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA6_IPA6
{

public class IPA6 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        RRT[] r = new RRT[4];
        for(int i=0; i<4; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            string e = sc.nextLine();

            r[i]=new RRT(a,b,c,d,e);
        }
        string pro = sc.nextLine();
        RRT ans = getHighestPriorityTicket(r,pro);
        if(ans!=null)
        {
            Console.WriteLine(ans.getTicketNo());
            Console.WriteLine(ans.getRaisedBy());
            Console.WriteLine(ans.getAssignedTo());
        }
        else
        {
            Console.WriteLine("No such ticket.");
        }
    }
    public static RRT getHighestPriorityTicket(RRT[]rt, string p)
    {
        RRT[] r = new RRT[0];
        for (int i = 0; i < rt.Length; i++) {
            if(string.Equals(rt[i].getProject(), p, StringComparison.OrdinalIgnoreCase))
            {
                r = JavaCompat.CopyOf(r,r.Length+1);
                r[r.Length-1]=rt[i];
            }
        }
        for(int i=0; i<r.Length; i++)
        {
            {
                for (int j = i+1; j < r.Length; j++) {
                    if(r[i].getPriority()>r[j].getPriority())
                    {
                        RRT max = r[i];
                        r[i]=r[j];
                        r[j]=max;
                    }
                }
            }
        }
        if(r.Length>0)
        {
            return r[0];
        }
        else{
            return null;
        }
    }
}
public class RRT
{
    private int ticketNo, priority;
    private string raisedBy, assignedTo, project;
    public RRT(int ticketNo, string raisedBy, string assignedTo, int priority, string project)
    {
        this.ticketNo = ticketNo;
        this.raisedBy = raisedBy;
        this.assignedTo = assignedTo;
        this.priority = priority;
        this.project = project;
    }
    public int getTicketNo()
    {
        return ticketNo;
    }
    public void setTicketNo(int ticketNo)
    {
        this.ticketNo = ticketNo;
    }
    public string getRaisedBy()
    {
        return raisedBy;
    }
    public void setRaisedBy(string raisedBy)
    {
        this.raisedBy = raisedBy;
    }
    public string getAssignedTo()
    {
        return assignedTo;
    }
    public void setAssignedTo(string assignedTo)
    {
        this.assignedTo = assignedTo;
    }
    public int getPriority()
    {
        return priority;
    }
    public void setPriority(int priority)
    {
        this.priority = priority;
    }
    public string getProject()
    {
        return project;
    }
    public void setProject(string project)
    {
        this.project = project;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
