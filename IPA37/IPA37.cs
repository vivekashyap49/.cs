using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA37_IPA37
{

public class IPA37 {
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        Song[] s = new Song[5];
        for (int i = 0; i < s.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();

            s[i] = new Song(a,b,c,d);
        }
        string ar = sc.nextLine();
        string arr = sc.nextLine();
        double ans1 = findSongDurationForArtist(s,ar);
        if(ans1!=0)
        {
            Console.WriteLine(ans1.ToString("0.0################", CultureInfo.InvariantCulture));
        }
        else
        {
            Console.WriteLine("There are no songs with given artist");
        }
        Song[] ans2 = getSongsInAscendingOrder(s,arr);
        if(ans2!=null)
        {
            for (int i = 0; i < ans2.Length; i++) {
                Console.WriteLine(ans2[i].getId());
                Console.WriteLine(ans2[i].getTitle());
            }
        }
        else
        {
            Console.WriteLine("There are no songs with given artist");
        }
    }
    public static double findSongDurationForArtist(Song[]s, string a)
    {
        double sum = 0;
        for (int i = 0; i < s.Length; i++) {
            if(string.Equals(s[i].getArtist(), a, StringComparison.OrdinalIgnoreCase))
            {
                sum += s[i].getDuration();
            }
        }
        return sum;
    }
    public static Song[] getSongsInAscendingOrder(Song[]s, string a)
    {
        Song[] arr = new Song[0];
        for (int i = 0; i < s.Length; i++) 
        {
            if(string.Equals(s[i].getArtist(), a, StringComparison.OrdinalIgnoreCase))
            {
                arr = JavaCompat.CopyOf(arr, arr.Length+1);
                arr[arr.Length-1] = s[i];
            }
        }
        for (int i = 0; i < arr.Length-1; i++) {
            for (int j = i; j < arr.Length; j++) {
                if(arr[i].getDuration()>arr[j].getDuration())
                {
                    Song k = arr[i];
                    arr[i] = arr[j];
                    arr[j] = k;
                }
            }
        }
        if(arr.Length>0)
        {
            return arr;
        }
        else
        {
            return null;
        }
    }
}

public class Song
{
    public int id;
    public string title;
    public string artist;
    public double duration;
    public Song(int id, string title, string artist, double duration) {
        this.id = id;
        this.title = title;
        this.artist = artist;
        this.duration = duration;
    }
    public int getId() {
        return id;
    }
    public void setId(int id) {
        this.id = id;
    }
    public string getTitle() {
        return title;
    }
    public void setTitle(string title) {
        this.title = title;
    }
    public string getArtist() {
        return artist;
    }
    public void setArtist(string artist) {
        this.artist = artist;
    }
    public double getDuration() {
        return duration;
    }
    public void setDuration(double duration) {
        this.duration = duration;
    }
    
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
