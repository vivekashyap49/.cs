using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Practice_MaximumPrimeInDiagMatrix
{
/* 12 4 8
    5 7 6
    4 8 13
    
    Maxumum prime of the 2 diagonals 13
*/ 

public class MaximumPrimeInDiagMatrix
{
    public static void Main(string[] args)
    {
        Scanner sc = new Scanner();
        int i,j;
        Console.Write("Enter number of row/column :");
        int n = sc.nextInt();
        int[][] arr = new int[n][];
        int[] dia1 = new int[n];
        int[] dia2 = new int[n];
        for(i=0; i<n; i++)
        {
            arr[i] = new int[n];
            for(j=0; j<n; j++)
            {
                arr[i][j]=sc.nextInt();
                if(i==j)
                {
                    dia1[i]=arr[i][j];
                }
            }  
        }
        for(i=0; i<n; i++)
        {
            for(j=n-1; j>=0; j--)
            {
                if(i == (n-1-j))
                {

                    dia2[i]=arr[i][j];
                }
            }
        }
        Console.WriteLine(JavaCompat.JoinArray(dia2));

        int[] result = new int[dia1.Length+dia2.Length];
        Array.Copy(dia1, 0, result, 0, dia1.Length);
        Array.Copy(dia2, 0, result, dia1.Length, dia2.Length);
        Console.WriteLine(JavaCompat.JoinArray(result));
        int[] prime = new int[0];
        for(i=0; i<result.Length; i++)
        {
            int check =0;
            for(j=2; j<result[i]; j++)
            {
                if(result[i]%j==0)
                {
                    check++;
                }
            }
            if(check==0)
            {
                prime = JavaCompat.CopyOf(prime,prime.Length+1);
                prime[prime.Length-1]=result[i];
            }
        }
        Console.WriteLine(JavaCompat.JoinArray(prime));
        int max = 0;
        for (i=0; i<prime.Length; i++)
        {
            if(prime[i]>max)
            {
                max = prime[i];
            }
        }
        Console.WriteLine("The maximum prime : "+max);
    }
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
