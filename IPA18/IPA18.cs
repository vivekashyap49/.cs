using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA18_IPA18
{

public class IPA18
{
	public static void Main(string[] args)
	{
		Scanner sc = new Scanner();
		Antenna[] an = new Antenna[4];
		for(int i=0; i<4; i++)
		{
			int a = sc.nextInt();sc.nextLine();
			string b = sc.nextLine();
			string c = sc.nextLine();
			double d = sc.nextDouble();sc.nextLine();
			
			an[i]=new Antenna(a,b,c,d);
		}	
		string str = sc.nextLine();
		double num = sc.nextDouble();
		int res1 = search(an,str);
		if(res1==0)
		{
			Console.WriteLine("There is no antenna with the given parameter");
		}
		else
		{
			Console.WriteLine(res1);
		}
		Antenna[] res2 = sortAntenna(an, num);
		if(res2 == null)
		{
			Console.WriteLine("No Antenna found");
		}
		else
		{
			for(int i=0; i<res2.Length; i++)
			{
				Console.WriteLine(res2[i].getLead());
			}
		}
	}
	public static int search(Antenna[]an,string s)
	{
		for(int i=0; i<an.Length; i++)
		{
			if(string.Equals(an[i].getName(), s, StringComparison.OrdinalIgnoreCase))
			{
				return an[i].getId();
			}
		}
		return 0;
	}
	public static Antenna[] sortAntenna(Antenna[]an, double num)
	{
		Antenna[] a = new Antenna[0];
		for(int i=0; i<an.Length; i++)
		{
			if(an[i].getVSWR()<num)
			{
				a = JavaCompat.CopyOf(a, a.Length+1);
				a[a.Length-1]=an[i];
			}
		}
		for(int i=0; i<a.Length; i++)
		{
			for(int j=0; j<a.Length-i-1; j++)
			{
				if(a[i].getVSWR()>a[i+1].getVSWR())
				{
					Antenna temp = a[i];
					a[i] = a[i+1];
					a[i+1] = temp;
				}		
			}
		}
		if(a.Length>0)
		{
			return a;
		}	
		else
		{
			return null;
		}
	}
}

public class Antenna
{
	private int id;
	private string name,lead;
	private double VSWR;
	public Antenna(int id, string name, string lead, double VSWR)
	{
		this.id = id;
		this.name = name;
		this.lead = lead;
		this.VSWR = VSWR;
	}
	public int getId()
	{
		return id;
	}
	public void setId(int id)
	{
		this.id = id;
	}
	public string getName()
	{
		return name;
	}
	public void setName(string name)
	{
		this.name = name;
	}
	public string getLead()
	{
		return lead;
	}
	public void setLead(string lead)
	{
		this.lead = lead;
	}
	public double getVSWR()
	{
		return VSWR;
	}
	public void setVSWR(double VSWR)
	{
		this.VSWR = VSWR;
	}
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
