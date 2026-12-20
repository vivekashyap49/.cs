using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA19_IPA19
{

public class IPA19
{
	public static void Main(string[] args)
	{
		Scanner sc = new Scanner();
		Flower[] fl = new Flower[4];
		for(int i=0; i<4; i++)
		{
			int a = sc.nextInt();sc.nextLine();
			string b = sc.nextLine();
			int c = sc.nextInt();sc.nextLine();
			int d = sc.nextInt();sc.nextLine();
			string e = sc.nextLine();
			
			fl[i] = new Flower(a,b,c,d,e);
		}
		string f = sc.nextLine();
		int id = findMinPriceByType(fl,f);
		if(id!=0)
		{
			Console.WriteLine(id);
		}
		else
		{
			Console.WriteLine("There is no flower with given type.");
		}
	}
	public static int findMinPriceByType(Flower[] fl, string s)
	{
		Flower[] arr = new Flower[0];
		for(int i =0; i<fl.Length; i++)
		{
			if(string.Equals(fl[i].getType(), s, StringComparison.OrdinalIgnoreCase) && fl[i].getRating()>3)
			{
				arr = JavaCompat.CopyOf(arr,arr.Length+1);
				arr[arr.Length-1] = fl[i];
			}
		}
		if(arr.Length>0)
		{
			Flower mini = arr[0];
			for (int j = 1; j < arr.Length; j++) 
			{
				if(mini.getPrice()>arr[j].getPrice())
				{
					mini = arr[j];
				}
			}
			return mini.getFlowerId();
		} 
		return 0;
	}
}
public class Flower
{
	private int flowerId;
	private string flowerName;
	private int price;
	private int rating;
	private string type;
	
	public Flower(int flowerId, string flowerName, int price, int rating, string type)
	{
		this.flowerId = flowerId;
		this.flowerName= flowerName;
		this.price = price;
		this.rating = rating;
		this.type = type;
	}
	
	public int getFlowerId()
	{
		return flowerId;
	}
	public void setFlowerId(int flowerId)
	{
		this.flowerId = flowerId;
	}
	public string getFlowerName()
	{
		return flowerName;
	}
	public void setFlowerName(string flowerName)
	{
		this.flowerName = flowerName;
	}
	public int getPrice()
	{
		return price;
	}
	public void setPrice(int price)
	{
		this.price = price;
	}
	public int getRating()
	{
		return rating;
	}
	public void setRating(int rating)
	{
		this.rating = rating;
	}
	public string getType()
	{
		return type;
	}
	public void setType(string type)
	{
		this.type = type;
	}
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
