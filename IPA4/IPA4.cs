using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace IPA4_IPA4
{

public class IPA4 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        int n = sc.nextInt();sc.nextLine();
        College[] college = new College[n];

        for (int i=0; i<n; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();sc.nextLine();
            string d = sc.nextLine();
            int e = sc.nextInt();sc.nextLine();

            college[i]= new College(a,b,c,d,e);
        }

        string address = sc.nextLine();
        College pin = findCollegeWithMaximumPincode(college);
        if(pin!=null)
        {
            Console.WriteLine("ID : "+pin.getId());
            Console.WriteLine("Name : "+pin.getName());
            Console.WriteLine("Contact No : "+pin.getContactNo());
            Console.WriteLine("Address : "+pin.getAddress());
            Console.WriteLine("Pin : "+pin.getPin());
        }
        else{
            Console.WriteLine("No college found with mentioned attribute");
        }

        College add = searchCollegeByAddress(college,address);
        if(add!=null)
        {
            Console.WriteLine("ID : "+add.getId());
            Console.WriteLine("Name : "+add.getName());
            Console.WriteLine("Contact No : "+add.getContactNo());
            Console.WriteLine("Address : "+add.getAddress());
            Console.WriteLine("Pin : "+add.getPin());
        }
        else{
            Console.WriteLine("No college found with mentioned attribute");
        }
    }
    public static College findCollegeWithMaximumPincode(College[] college)
    {
        int max = 0;
        for(int i =0; i<college.Length; i++)
        {
            if(college[i].getPin()>max)
            {
                max = college[i].getPin();
            }
        }
        for(int i=0; i<college.Length; i++)
        {
            if(college[i].getPin()==max)
            {
                return college[i];
            }
        }
        return null;
    }
    public static College searchCollegeByAddress(College[] college,string add)
    {
        for(int i=0; i<college.Length; i++)
        {
            if(string.Equals(college[i].getAddress(), add, StringComparison.OrdinalIgnoreCase))
            {
                return college[i];
            }
        }
        return null;
    }
}
public class College
{
    public int id, contactNo, pin;
    public string name, address;

    public College(int id, string name, int contactNo, string address, int pin)
    {
        this.id = id;
        this.name = name;
        this.contactNo = contactNo;
        this.address = address;
        this.pin = pin;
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
    public int getContactNo()
    {
        return contactNo;
    }
    public void setContactNo(int contactNo)
    {
        this.contactNo = contactNo;
    }
    public string getAddress()
    {
        return address;
    }
    public void setAddress(string address)
    {
        this.address = address;
    }
    public int getPin()
    {
        return pin;
    }
    public void setPin(int pin)
    {
        this.pin= pin;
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
