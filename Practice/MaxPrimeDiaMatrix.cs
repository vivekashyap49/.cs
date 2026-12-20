using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace Practice_MaxPrimeDiaMatrix
{
/* Find maximum prime from diagonals of a matrix
 * 7 8 9
 * 4 5 6
 * 1 2 3
 * Max prime of two diagonal = 7
 */

public class MaxPrimeDiaMatrix {
    public static void Main(string[] args)
    {
        Scanner sc = new Scanner();
        Console.WriteLine("Enter number of rows : ");
        int row = sc.nextInt();
        Console.WriteLine("Enter number of columns : ");
        int col = sc.nextInt();
        int[][] arr = new int[row][];
        for(int i =0 ; i<row; i++)
        {
            arr[i] = new int[col];
            for(int j=0; j<col; j++)
            {
                arr[i][j]=sc.nextInt();
            }
        }
        int p = Math.Max(row,col);
        int[] dia1 = new int[p];
        int[] dia2 = new int[p];
        int[] dia = new int[p+p];
        for(int i = 0; i<row; i++)
        {
            for(int j=0; j<col; j++)
            {
                if(i==j)
                {
                    dia1[i]=arr[i][j];
                }
            }
        }
        for(int i = row-1; i>-1; i++)
        {
            for(int j=0; j<col; j++)
            {
                if(i==j)
                {
                    dia2[i]=arr[i][j];
                }
            }
        }
        int count = 0, loop, num2=0;
        int num=0;
        for(int i=0; i<p; i++)
        {
            dia[i]=dia1[i];
            count++;
        }
        for(int i=0; i<p; i++)
        {
            dia[count++]=dia2[i];
        }
        for(int k = 0; k<(p+p); k++)
        {
            loop=0;
            for(int i=2; i<dia[k]; i++)
            {
                if(dia[k]%i==0)
                {
                    loop++;
                }
            }
            if(loop==0)
            {
                num = dia[k];
            }
            if( num > num2)
            {
                num2 = num;
            }
        }
        Console.WriteLine("Max Prime : "+num2);
    }
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
