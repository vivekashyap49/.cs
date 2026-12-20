using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA30_DocsWithOddPagesByAssId
{





public class DocsWithOddPagesByAssId {
    public static void Main(string[] args) {
        /* Enter your code here. Read input from STDIN. Print output to STDOUT */
        Scanner sc = new Scanner();
        Document[] doc = new Document[4];
        for(int i =0; i<4; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            int pages = sc.nextInt();
            
            doc[i] = new Document(a,b,c,pages);
        }
        Document[] d = docWithOddPages(doc);
        if(d==null)
        {
            Console.WriteLine("All pages are even");
        }
        else
        {
            for(int  i =0; i<d.Length; i++)
            {
                Console.WriteLine(d[i].getId()+" "+d[i].getTitle()+" "+d[i].getFolderName()+" "+d[i].getPages());
            }
        }
        
    }
    public static Document[] docWithOddPages(Document[] d)
    {
        Document[] st = new Document[0];
        for(int i=0; i<d.Length; i++)
        {
            if(d[i].pages%2!=0)
            {
                st = JavaCompat.CopyOf(st,st.Length+1);
                st[st.Length-1]=d[i];
            }
        }
        for(int i =0; i<st.Length; i++)
        {
            for(int j=i+1; j<st.Length; j++)
            {
                if(st[i].getId()>st[j].getId())
                {
                    Document k=st[i];
                    st[i]=st[j];
                    st[j]=k;
                }
            }
        }
        if(st.Length>0)
        {
            return st;
        }
        else
        {
            return null;
        }
    }
}
public class Document
{
    public int id; 
    public string title; 
    public string folderName; 
    public int pages;
    
    public Document(int id, string title, string folderName, int pages)
    {
        this.id = id;
        this.title = title;
        this.folderName = folderName;
        this.pages = pages;
    }
    
    public int getId()
    {
        return id;
    }
    public void setId(int id)
    {
        this.id = id;
    }
    public string getTitle()
    {
        return title;
    }
    public void setTitle(string title)
    {
        this.title = title;
    }
    public string getFolderName()
    {
        return folderName;
    }
    public void setFolderName(string folderName)
    {
        this.folderName = folderName;
    }
    public int getPages()
    {
        return pages;
    }
    public void setPages(int pages)
    {
        this.pages = pages;
    }
}


internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
