using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA48_IPA48
{

public class IPA48 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        int n = sc.nextInt();sc.nextLine();
        double[] arr = new double[n];
        for (int i = 0; i < arr.Length; i++) {
            arr[i] = sc.nextDouble();
        }
        string ans = findValidScores(arr);
        if(ans!=null)
        {
            Console.WriteLine("Valid scores are = "+ans);
        }
        else
        {
            Console.WriteLine("No valid score found.");
        }
    }
    public static bool ValidateScore(double n)
    {
        if(n>0 && n<=100 && (int)n==n)
        {
            return true;
        }
        return false;
    }
    public static string findValidScores(double[] a)
    {
        int[] ar = new int[0];
        for (int i = 0; i < a.Length; i++) {
            if(ValidateScore(a[i])==true)
            {
                ar = JavaCompat.CopyOf(ar,ar.Length+1);
                ar[ar.Length-1] = (int)a[i];
            }
        }
        if(ar.Length>0)
        {
            string arr = JavaCompat.JoinArray(ar);
            return arr;
        }
        return null;
    }
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
