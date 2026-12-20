using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace IPA1_courseProgram
{

public class courseProgram
{
	public static void Main(string[] args)
	{
		Scanner sc = new Scanner();
		Course[] course = new Course[4];
		for(int i=0; i<4; i++)
		{
			int a = sc.nextInt();sc.nextLine();
			string b = sc.nextLine();
			string c = sc.nextLine();
			int d = sc.nextInt();sc.nextLine();
			int e = sc.nextInt();sc.nextLine();

			course[i] = new Course(a,b,c,d,e);	
		}
		string admin = sc.nextLine();
		int hand = sc.nextInt();
		
		int ans1 = findAvgOfQuizByAdmin(course, admin);
		if(ans1!=0)
		{
			Console.WriteLine(ans1);
		}
		else
		{
			Console.WriteLine("No Course found");
		}
		
		Course[] ans2 = sortCourseByHandsOn(course, hand);
		if(ans2!=null)
		{
			for(int i=0; i<ans2.Length; i++)
			{
				Console.WriteLine(ans2[i].getCname());
			}
		}
		else
		{
			Console.WriteLine("No Course found with mentioned attributes.");
		}
	}
	public static int findAvgOfQuizByAdmin(Course[]course, string ad)
	{
		int sum=0, count=0;
		for(int i=0; i<course.Length; i++)
		{
			if(string.Equals(course[i].getCadmin(), ad, StringComparison.OrdinalIgnoreCase))
			{
				sum = sum+course[i].getQuiz();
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
	
	public static Course[] sortCourseByHandsOn(Course[] course, int h)
	{
		Course[] obj = new Course[0];
		for(int i=0; i<course.Length; i++)
		{
			if(course[i].getHandson()<h)
			{
				obj = JavaCompat.CopyOf(obj, obj.Length+1);
				obj[obj.Length-1] = course[i];
			}		
		}
		Course val;
		for(int i=0;i<obj.Length;i++)
		{
			for(int j=i+1; j<obj.Length; j++)
			{
				if(obj[i].getHandson()>obj[j].getHandson())
				{
					val = obj[i];
					obj[i] = obj[j];
					obj[j] = val;
				}
			}	
		}
		if(obj.Length>0)
		{
			return obj;
		}
		else
		{
			return null;
		}
	}
}
public class Course
{
	private int cid, quiz, handson;
	private string cname, cadmin;
	
	public Course(int cid, string cname, string cadmin, int quiz, int handson)
	{
		this.cid = cid;
		this.cname = cname;
		this.cadmin = cadmin;
		this.quiz = quiz;
		this.handson = handson;
	}
	
	public int getCid()
	{
		return cid;
	}
	public void setCid(int cid)
	{
		this.cid = cid;
	}
	public string getCname()
	{
		return cname;
	}
	public void setCname(string cname)
	{
		this.cname = cname;
	}
	public string getCadmin()
	{
		return cadmin;
	}
	public void setCadmin(string cadmin)
	{
		this.cadmin = cadmin;
	}
	public int getQuiz()
	{
		return quiz;
	}
	public void setQuiz(int quiz)
	{
		this.quiz = quiz;
	}
	public int getHandson()
	{
		return handson;
	}
	public void setHandson(int handson)
	{
		this.handson = handson;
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
