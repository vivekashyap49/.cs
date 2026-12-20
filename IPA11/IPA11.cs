using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA11_IPA11
{

public class IPA11
{
	public static void Main(string[] args)
	{
		Scanner sc = new Scanner();
		PlayerIPA[] p = new PlayerIPA[4];
		for(int i=0; i<4; i++)
		{
			int a = sc.nextInt();sc.nextLine();
			string b = sc.nextLine();
			string c = sc.nextLine();
			int d = sc.nextInt();sc.nextLine();
		
			p[i] = new PlayerIPA(a,b,c,d);
		}
		string s = sc.nextLine();
		string l = sc.nextLine();

		int ans1 = findPointsForGivenSkill(p,s);
		if(ans1!=0)
		{
			Console.WriteLine(ans1);
		}
		else
		{
			Console.WriteLine("The given Skill is not available");
		}

		int ans2 = getPlayerBasedOnLevel(p,s,l);
		if(ans2!=0)
		{
			Console.WriteLine(ans2);
		}
		else
		{
			Console.WriteLine("No player is available with specified level, skill and eligibility points");
		}
		
	}
	public static int findPointsForGivenSkill(PlayerIPA[]p,string s)
	{
		int sum = 0;
		for(int i=0; i<p.Length; i++)
		{
			if(string.Equals(p[i].getSkill(), s, StringComparison.OrdinalIgnoreCase))
			{
				sum = sum+p[i].getPoints();
			}
		}
		if(sum>0)
		{
			return sum;
		}
		else
		{
			return 0;
		}
	}
	public static int getPlayerBasedOnLevel(PlayerIPA[]p,string s, string l)
	{
		for(int i=0; i<p.Length; i++)
		{
			if(string.Equals(p[i].getSkill(), s, StringComparison.OrdinalIgnoreCase) && string.Equals(p[i].getLevel(), l, StringComparison.OrdinalIgnoreCase) && p[i].getPoints()>=20)
			{
				return p[i].getPlayerId();
			}
		}
		return 0;
	}

}
class PlayerIPA
{
	private int playerId;
	private string skill;
	private string level;
	private int points;

	public PlayerIPA(int playerId, string skill, string level, int points)
	{
		this.playerId = playerId;
		this.skill = skill;
		this.level = level;
		this.points = points;
	}	
	
	public int getPlayerId()
	{
		return playerId;
	}
	public void setPlayerId(int playerId)
	{
		this.playerId = playerId;
	}
	public string getSkill()
	{
		return skill;
	}
	public void setSkill(string skill)
	{
		this.skill = skill;
	}
	public string getLevel()
	{
		return level;
	}
	public void setLevel(string level)
	{
		this.level = level;
	}
	public int getPoints()
	{
		return points;
	}
	public void setPoints(int points)
	{
		this.points = points;
	}
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
