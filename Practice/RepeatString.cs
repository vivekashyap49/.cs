using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Practice_RepeatString
{
/* Input: "Hello@123World456"

Process:
Array: ["Hello", "@", "123", "World", "456"]
Now you should concatenate all the strings in the array and multiply it with the sum of the position of that array where 
numbers are stored.
Sum of positions of numbers in the array = 3 + 5 = 8
Concatenated string = "Hello@123World456"
Result = 8 * "Hello@123World456" = "Hello@123World456Hello@123World456Hello@123World456Hello@123World456Hello@123World456
Hello@123World456Hello@123World456Hello@123World456"

Output:
"Hello@123World456Hello@123World456Hello@123World456Hello@123World456Hello@123World456Hello@123World456Hello@123World456
Hello@123World456"

*/

public class RepeatString 
{
    public static void Main(string[] args) 
    {
        Scanner sc = new Scanner();
        string s = sc.nextLine();
        string[] arr = new string[0];
        string ch = "";
        string num = "";
        string sign = "";
        for (int i = 0; i < s.Length; i++) 
        {
            if(char.isAlphabetic(s[i])==true)
            {
                ch = ch + s[i];
                if(num!="")
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1] = num;
                    num = "";
                }
                else if(sign!="")
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1] = sign;
                    sign = "";
                }
            }
            else if(char.IsDigit(s[i])==true)
            {
                num += s[i];
                if(ch!="")
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1] = ch;
                    ch = "";
                }
                else if(sign!="")
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1] = sign;
                    sign = "";
                }
            }
            else
            {
                sign += s[i];
                if(ch!="")
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1] = ch;
                    ch = "";
                }
                else if(num!="")
                {
                    arr = JavaCompat.CopyOf(arr,arr.Length+1);
                    arr[arr.Length-1] = num;
                    num = "";
                }

            }
        }
        if(num!="")
        {
            arr = JavaCompat.CopyOf(arr,arr.Length+1);
            arr[arr.Length-1] = num;
            num = "";
        }
        else if(ch!="")
        {
            arr = JavaCompat.CopyOf(arr,arr.Length+1);
            arr[arr.Length-1] = ch;
            ch = "";
        }
        else
        {
            arr = JavaCompat.CopyOf(arr,arr.Length+1);
            arr[arr.Length-1] = sign;
            sign = "";
        }
        string ar = JavaCompat.JoinArray(arr);
        Console.WriteLine("The array conversion: "+ar);
        int pos = 0;
        for (int j = 0; j < arr.Length; j++) {
            if(char.IsDigit(arr[j][0]))
            {
                pos += j;
            }
        }
        /*
        string res = s.repeat(pos);
        Console.WriteLine(res);
        */
        for (int j = 0; j < pos; j++) {
            Console.Write(s);
        }
    }
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
