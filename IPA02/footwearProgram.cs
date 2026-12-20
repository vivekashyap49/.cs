using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace IPA2_footwearProgram
{

public class footwearProgram
{
	public static void Main(string[] args)
	{
		Scanner sc = new Scanner();
		Footwear[] ft = new Footwear[5];
		for(int i=0; i<5; i++)
		{
			int a = sc.nextInt();sc.nextLine();
			string b = sc.nextLine();
			string c = sc.nextLine();
			int d = sc.nextInt();sc.nextLine();

			ft[i]=new Footwear(a,b,c,d);
		}
	
		string ftType = sc.nextLine();
		string ftName = sc.nextLine();
		int count = getCountByType(ft,ftType);
		if(count>0)
		{
			Console.WriteLine(count);
		}
		else
		{
			Console.WriteLine("Footwear not available");
		}

		Footwear obj = getSecondHighestPriceByBrand(ft, ftName);
		if(obj!=null)
		{
			Console.WriteLine(obj.getId());
			Console.WriteLine(obj.getName());
			Console.WriteLine(obj.getPrice());
		}
		else
		{
			Console.WriteLine("Brand not available");
		}
	
	}

	public static int getCountByType(Footwear[] ft, string t)
	{
		int count = 0;
		for(int i=0; i<ft.Length; i++)
		{
			if(string.Equals(ft[i].getType(), t, StringComparison.OrdinalIgnoreCase))
			{
				count++;
			}
		}
		if (count>0)
		{
			return count;
		}
		else
		{
			return 0;
		}
	}
	
	public static Footwear getSecondHighestPriceByBrand(Footwear[] ft, string name)
	{
		Footwear[] matching = ft
			.Where(x => string.Equals(x.getName(), name, StringComparison.OrdinalIgnoreCase))
			.OrderByDescending(x => x.getPrice())
			.ToArray();

		return matching.Length >= 2 ? matching[1] : null;
	}
}

public class Footwear
{
	private int id;
	private string name;
	private string type;
	private int price;

	public Footwear(int id, string name, string type, int price)
	{
		this.id=id;
		this.name = name;
		this.type = type;
		this.price = price;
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
		this.name=name;
	}
	public string getType()
	{
		return type;
	}
	public void setType(string type)
	{
		this.type = type;
	}
	public int getPrice()
	{
		return price;
	}
	public void setPrice(int price)
	{
		this.price = price;
	}
}


internal class Scanner
{
    private readonly string input = Console.In.ReadToEnd();
    private int position = 0;
    private void SkipWhiteSpace() { while (position < input.Length && char.IsWhiteSpace(input[position])) position++; }
    public string next() { SkipWhiteSpace(); int start = position; while (position < input.Length && !char.IsWhiteSpace(input[position])) position++; return input.Substring(start, position - start); }
    public string nextLine() { if (position >= input.Length) return ""; if (input[position] == '\r' || input[position] == '\n') { if (input[position++] == '\r' && position < input.Length && input[position] == '\n') position++; else if (position < input.Length && input[position] == '\n') position++; return ""; } int start = position; while (position < input.Length && input[position] != '\r' && input[position] != '\n') position++; string value = input.Substring(start, position - start); if (position < input.Length && input[position] == '\r') position++; if (position < input.Length && input[position] == '\n') position++; return value; }
    public int nextInt() => int.Parse(next(), CultureInfo.InvariantCulture);
    public long nextLong() => long.Parse(next(), CultureInfo.InvariantCulture);
    public double nextDouble() => double.Parse(next(), CultureInfo.InvariantCulture);
    public bool nextBoolean() => bool.Parse(next());
    public string nextToken() => next();
    public void close() { }
}
internal static class JavaCompat
{
    public static T[] CopyOf<T>(T[] source, int length) { Array.Resize(ref source, length); return source; }
    public static string JoinArray<T>(T[] source) => "[" + string.Join(", ", source) + "]";
    public static string Format(string format, params object[] args) { return PrintFormat(format, args); }
    public static void Printf(string format, params object[] args) { Console.Write(PrintFormat(format, args)); }
    private static string PrintFormat(string format, object[] args) {
        int index = 0;
        return Regex.Replace(format, @"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])", m => {
            string spec = m.Value; if (spec == "%%") return "%"; if (spec == "%n") return Environment.NewLine;
            if (index >= args.Length) return spec;
            object value = args[index++]; char conv = spec[spec.Length - 1];
            if (conv == 'd' || conv == 'i') return Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            if (conv == 'f' || conv == 'F') { Match p = Regex.Match(spec, @"\.(\d+)"); int digits = p.Success ? int.Parse(p.Groups[1].Value) : 6; return Convert.ToDouble(value, CultureInfo.InvariantCulture).ToString("F" + digits, CultureInfo.InvariantCulture); }
            if (conv == 's') return Convert.ToString(value, CultureInfo.InvariantCulture);
            if (conv == 'c') return Convert.ToChar(value, CultureInfo.InvariantCulture).ToString();
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        });
    }
}

}
