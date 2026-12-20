using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA8_IPA8
{

public class IPA8
{
    public static void Main(string[] args) {
        Scanner sc= new Scanner();
        Hotel[] h = new Hotel[4];
        for (int i = 0; i < h.Length; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();
            string e = sc.nextLine();
            double f = sc.nextDouble();sc.nextLine();

            h[i]=new Hotel(a,b,c,d,e,f);
        }
        string month = sc.nextLine();
        string wf = sc.nextLine();
        int ans1 = noOfRoomsBookedInGivenMonth(h, month);
        if(ans1!=0)
        {
            Console.WriteLine(ans1);
        }
        else{
            Console.WriteLine("No rooms booked in the given month");
        }
        int ans2 = searchHotelByWifiOption(h, wf);
        if(ans2!=0)
        {
            Console.WriteLine(ans2);
        }
        else{
            Console.WriteLine("No such option available");
        }
    }
    public static int noOfRoomsBookedInGivenMonth(Hotel[] h, string m)
    {
        int count = 0;
        for (int i = 0; i < h.Length; i++) 
        {
            if(h[i].getDate().Contains(m))
            {
                count = count + h[i].getRoom();
                return count;
            }
        }
        return 0;
    }

    public static int searchHotelByWifiOption(Hotel[] h, string w)
    {
        int[] id = new int[0];
        for (int i = 0; i < h.Length; i++) {
            if(string.Equals(h[i].getWifi(), w, StringComparison.OrdinalIgnoreCase))
            {
                id = JavaCompat.CopyOf(id, id.Length+1);
                id[id.Length-1]=h[i].getId();
                Array.Sort(id);
            }
        }
        if(id.Length>0)
        {
            return id[id.Length-2];
        }
        else
        {
            return 0;
        }
    }
}  
class Hotel{
    private int id;
    private string name;
    private string date;
    private int room;
    private string wifi;
    private double bill;

    public Hotel(int id, string name, string date, int room, string wifi, double bill)
    {
        this.id = id;
        this.name = name;
        this.date = date;
        this.room = room;
        this.wifi = wifi;
        this.bill = bill;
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
    public string getDate()
    {
        return date;
    }
    public void setDate(string date)
    {
        this.date = date;
    }
    public int getRoom()
    {
        return room;
    }
    public void setRoom(int room)
    {
        this.room = room;
    }
    public string getWifi()
    {
        return wifi;
    }
    public void setWifi(string wifi)
    {
        this.wifi = wifi;
    }
    public double getBill()
    {
        return bill;
    }
    public void setBill(double bill)
    {
        this.bill = bill;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
