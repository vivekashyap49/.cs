using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA9_IPA9
{

public class IPA9 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Book[] bk = new Book[4];
        for (int i = 0; i < bk.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            int b = sc.nextInt();sc.nextLine();
            string c = sc.nextLine();
            string d = sc.nextLine();
            double e = sc.nextDouble();sc.nextLine();

            bk[i] = new Book(a,b,c,d,e);
        }
        string name = sc.nextLine();

        Book[] ans1 = findBookWithMaximumPrice(bk);
        if(ans1!=null)
        {
            for (int i = 0; i < ans1.Length; i++) {
                Console.WriteLine(ans1[i].getId()+" "+ans1[i].getTitle());
            }
        }
        else
        {
            Console.WriteLine("No Book found with mentioned attribute.");
        }
        Book ans2 = searchBookByTitle(bk, name);
        if(ans2!=null)
        {
            Console.WriteLine(ans2.getId());
            Console.WriteLine(ans2.getPages());
        }
    }
    public static Book[] findBookWithMaximumPrice(Book[] b)
    {
        Book[] details = new Book[0];
        double max = 0;
        for (int i = 0; i < b.Length; i++)
        {
            if(b[i].getPrice()>=max)
            {
                max = b[i].getPrice();
            }
        }
        for (int i = 0; i < b.Length; i++) {
            if(b[i].getPrice()==max)
            {
                details = JavaCompat.CopyOf(details, details.Length+1);
                details[details.Length-1]=b[i];
            }
        }
        if(details.Length>0)
        {
            return details;
        }
        else{
            return null;
        }
    }
    public static Book searchBookByTitle(Book[] b, string n)
    {
        for (int i = 0; i < b.Length; i++) {
            if(string.Equals(b[i].getTitle(), n, StringComparison.OrdinalIgnoreCase))
            {
                return b[i];
            }
        }
        return null;
    }
}
public class Book
{
    private int id, pages;
    private string title, author;
    private double price;

    public Book(int id, int pages, string title, string author, double price)
    {
        this.id = id;
        this.pages = pages;
        this.title = title;
        this.author = author;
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
    public int getPages()
    {
        return pages;
    }
    public void setPages(int pages)
    {
        this.pages = pages;
    }
    public string getTitle()
    {
        return title;
    }
    public void setTitle(string title)
    {
        this.title = title;
    }
    public string getAuthor()
    {
        return author;
    }
    public void setAuthor(string author)
    {
        this.author = author;
    }
    public double getPrice()
    {
        return price;
    }
    public void setPrice(double price)
    {
        this.price = price;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
