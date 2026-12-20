using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA33_NewspaperIPA
{

public class NewspaperIPA {
    public static void Main(string[] args)
    {
        Scanner sc = new Scanner();
        Newspaper[] np = new Newspaper[4];

        for(int i=0; i<np.Length; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            int c = sc.nextInt();
            int d = sc.nextInt();

            np[i] = new Newspaper(a,b,c,d);
        }

        int pubyear = sc.nextInt();sc.nextLine();
        string name = sc.nextLine();

        int totalprice = findTotalPriceByPublicationYear(np,pubyear);
        if(totalprice!=0)
        {
            Console.WriteLine(totalprice);
        }
        else{
            Console.WriteLine("No Newspaper found with the mentioned attribute");
        }

        Newspaper obj = searchNewspaperByName(np,name);
        if(obj!=null)
        {
            Console.WriteLine("regNo-"+obj.getRegNo());
            Console.WriteLine("name-"+obj.getName());
            Console.WriteLine("publicationYear-"+obj.getPublicationYear());
            Console.WriteLine("price-"+obj.getPrice()); 
        }
        else{
            Console.WriteLine("No Newspaper found with the given name");
        }

    }
    public static int findTotalPriceByPublicationYear(Newspaper[] np, int pubyear)
    {
        int total = 0;
        for(int i=0; i<np.Length; i++)
        {
            if(np[i].getPublicationYear()==pubyear)
            {
                total = total + np[i].getPrice();
            }
        }
        if(total>0)
        {
            return total;
        }
        return 0;
    }
    public static Newspaper searchNewspaperByName(Newspaper[] np, string name)
    {
        for(int i=0; i<4; i++)
        {
            if(string.Equals(np[i].getName(), name, StringComparison.OrdinalIgnoreCase))
            {
                return np[i];
            }
        }
        return null;
    }
}
public class Newspaper{
    public int regNo;
    public string name;
    public int publicationYear;
    public int price;

    public Newspaper(int regNo, string name, int publicationYear, int price)
    {
        this.regNo = regNo;
        this.name = name;
        this.publicationYear = publicationYear;
        this.price = price;
    }

    public int getRegNo()
    {
        return regNo;
    }
    public void setRegno(int regNo)
    {
        this.regNo=regNo;
    }
    public string getName()
    {
        return name;
    }
    public void setName(string name)
    {
        this.name = name;
    }
    public int getPublicationYear()
    {
        return publicationYear;
    }
    public void setPublicationYear(int publicationYear)
    {
        this.publicationYear = publicationYear;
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

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
