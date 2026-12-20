using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace IPA5_IPA5
{

public class IPA5 {
    public static void Main(string[] args)
    {
        Scanner sc = new Scanner();
        Motel[] m = new Motel[4];
        for(int i=0; i<4; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            string e = sc.nextLine();
            double f = sc.nextDouble();sc.nextLine();

            m[i] = new Motel(a,b,c,d,e,f);
        }
        string cf = sc.nextLine();
        int total = totalNoOfRoomsBooked(m, cf);
        if(total!=0)
        {
            Console.WriteLine(total);
        }
        else{
            Console.WriteLine("No such rooms booked");
        }

    }
    public static int totalNoOfRoomsBooked(Motel[] m,string check)
    {
        int total = 0;
        for(int i = 0; i<m.Length; i++)
        {
            if(string.Equals(m[i].getCabFacility(), check, StringComparison.OrdinalIgnoreCase) && m[i].getNoOfRoomsBooked()>5)
            {
                total = total +  m[i].getNoOfRoomsBooked();
            }
        }
        if(total>0)
        {
            return total;
        }
        else{
            return 0;
        }
    }
}
public class Motel
{
    private int motelId;
    private string motelName;
    private string dateOfBooking;
    private int noOfRoomsBooked;
    private string cabFacility;
    private double totalBill;

    public Motel(int motelId, string motelName, string dateOfBooking, int noOfRoomsBooked, string cabFacility, double totalBill)
    {
        this.motelId = motelId;
        this.motelName = motelName;
        this.dateOfBooking = dateOfBooking;
        this.noOfRoomsBooked = noOfRoomsBooked;
        this.cabFacility = cabFacility;
        this.totalBill = totalBill;
    }

    public int getMotelId()
    {
        return motelId;
    }
    public void setMotelId(int motelId)
    {
        this.motelId = motelId;
    }
    public string getMotelName()
    {
        return motelName;
    }
    public void setMotelName(string motelName)
    {
        this.motelName = motelName;
    }
    public string getDateOfBooking()
    {
        return dateOfBooking;
    }
    public void setDateOfBooking(string dateOfBooking)
    {
        this.dateOfBooking= dateOfBooking;
    }
    public int getNoOfRoomsBooked()
    {
        return noOfRoomsBooked;
    }
    public void setNoOfRoomBooked(int noOfRoomsBooked)
    {
        this.noOfRoomsBooked = noOfRoomsBooked;
    }
    public string getCabFacility()
    {
        return cabFacility;
    }
    public void setCabFacility(string cabFacility)
    {
        this.cabFacility = cabFacility;
    }
    public double getTotalBill()
    {
        return totalBill;
    }
    public void setTotalBill(double totalBill)
    {
        this.totalBill = totalBill;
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
