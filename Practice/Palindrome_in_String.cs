using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Practice_Palindrome_in_String
{
/* Find the palindrome words from the sentence and print them and also count
 * 
 * Input:
 * ----------------
 * My name is nitin and I can speak malayalam
 * 
 * Output:
 * ----------------
 * nitin
 * I
 * malayalam
 * 3
 */

public class Palindrome_in_String
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Console.WriteLine("Enter a string: ");
        string s = sc.nextLine();
        string[] pal = findPalindrome(s);
        if(pal!=null)
        {
            Console.WriteLine("The palindroms are :");
            for (int i = 0; i < pal.Length; i++) {
                Console.WriteLine(pal[i]);
            }
            Console.WriteLine("The number of palindrom words: "+pal.Length);
        }
        else
        {
            Console.WriteLine("No such palindrom words");
        }

    }
    public static bool isPalindrome(string n)
    {
        for (int i = 0; i < n.Length; i++) 
        {
            if(n[i] != n[n.Length-i-1])
            {
                return false;
            }
        }
        return true;
    }
    public static string[] findPalindrome(string s)
    {
        string[] arr = s.Split(" ");
        string[] pal = new string[0];
        for (int i = 0; i < arr.Length; i++) {
            if(isPalindrome(arr[i]))
            {
                pal = JavaCompat.CopyOf(pal, pal.Length+1);
                pal[pal.Length-1] = arr[i];
            }
        }
        if(pal.Length>0)
        {
            return pal;
        }
        return null;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
