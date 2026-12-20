using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA12_IPA12
{
import java.util.*;;
public class IPA12 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Medicine[] m = new Medicine[4];
        for (int i = 0; i < m.Length; i++) 
        {
            string a = sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int d = sc.nextInt();sc.nextLine();

            m[i] = new Medicine(a,b,c,d);
        }
        string dis = sc.nextLine();
        int[] ans = getPriceByDisease(m,dis);
        if(ans!=null)
        {
            for (int i = 0; i < ans.Length; i++) {
                Console.WriteLine(ans[i]);
            }
        }
        else{
            Console.WriteLine("No medicine found");
        }
    }
    public static int[] getPriceByDisease(Medicine[] m, string dis)
    {
        int[] p = new int[0];
        for (int i = 0; i < m.Length; i++) {
            if(string.Equals(m[i].getDisease(), dis, StringComparison.OrdinalIgnoreCase))
            {
                p = JavaCompat.CopyOf(p, p.Length+1);
                p[p.Length-1]=m[i].getPrice();
                Array.Sort(p);
            }
        }
        if(p.Length>0)
        {
            return p;
        }
        else{
            return null;
        }
    }
}
class Medicine
{
    public string name;
    public string batch;
    public string disease;
    public int price;

    public Medicine(string name, string batch, string disease, int price)
    {
        this.name = name;
        this.batch = batch;
        this.disease = disease;
        this.price = price;
    }

    public string getName()
    {
        return name;
    }
    public void setName(string name)
    {
        this.name = name;
    }
    public string getBatch()
    {
        return batch;
    }
    public void setBatch(string batch)
    {
        this.batch = batch;
    }
    public string getDisease()
    {
        return disease;
    }
    public void setDisease(string disease)
    {
        this.disease = disease;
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
