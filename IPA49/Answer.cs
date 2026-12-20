using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
namespace IPA49_Answer
{

public class Answer 
{
    public static void Main(string[] args) {
        Scanner sc = new Scanner();
        int n = sc.nextInt();sc.nextLine();
        Bill[] bill = new Bill[n];
        for (int i = 0; i < bill.Length; i++) {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();
            bool e = sc.nextBoolean();sc.nextLine();

            bill[i] = new Bill(a,b,c,d,e);
        }
        bool s = sc.nextBoolean();sc.nextLine();
        string t = sc.nextLine();
        Bill[] ans1 = findBillWithMaxBillAmountBasedOnStatus(bill,s);
        if(ans1!=null)
        {
            for (int i = 0; i < ans1.Length; i++) {
                Console.WriteLine(ans1[i].getBillNo()+"#"+ans1[i].getName());
            }
        }
        else
        {
            Console.WriteLine("There are no bill with the given status");
        }
        int ans2 = getCountWithTypeOfConnection(bill,t);
        if(ans2!=0)
        {
            Console.WriteLine(ans2);
        }
        else
        {
            Console.WriteLine("There are no bills with given type of connection");
        }
    } 
    public static Bill[] findBillWithMaxBillAmountBasedOnStatus(Bill[] b, bool s)
    {
        double max = b[0].getBillAmount();
        for (int i = 0; i < b.Length; i++) {
            if(b[i].getBillAmount()>max)
            {
                max = b[i].getBillAmount();
            }
        }
        Bill[] bill = new Bill[0];
        for (int i = 0; i < b.Length; i++) {
            if(b[i].getStatus()==s && b[i].getBillAmount()==max)
            {
                bill = JavaCompat.CopyOf(bill,bill.Length+1);
                bill[bill.Length-1] = b[i];
            }
        }
        if(bill.Length>0)
        {
            for (int i = 0; i < bill.Length; i++) {
                for (int j = i; j < bill.Length; j++) {
                    if(bill[i].getBillNo()>bill[j].getBillNo())
                    {
                        Bill k = bill[i];
                        bill[i] = bill[j];
                        bill[j] = k;
                    }
                }
            }
            return bill;
        }
        return null;
    }
    public static int getCountWithTypeOfConnection(Bill[] b, string t)
    {
        int c = 0;
        for (int i = 0; i < b.Length; i++) {
            if(string.Equals(b[i].getTypeOfConnection(), t, StringComparison.OrdinalIgnoreCase))
            {
                c++;
            }
        }
        return c;
    }
}
public class Bill
{
    public int billNo;
    public string name;
    public string typeOfConnection;
    public double billAmount;
    public bool status;
    public Bill(int billNo, string name, string typeOfConnection, double billAmount, bool status) {
        this.billNo = billNo;
        this.name = name;
        this.typeOfConnection = typeOfConnection;
        this.billAmount = billAmount;
        this.status = status;
    }
    public int getBillNo() {
        return billNo;
    }
    public void setBillNo(int billNo) {
        this.billNo = billNo;
    }
    public string getName() {
        return name;
    }
    public void setName(string name) {
        this.name = name;
    }
    public string getTypeOfConnection() {
        return typeOfConnection;
    }
    public void setTypeOfConnection(string typeOfConnection) {
        this.typeOfConnection = typeOfConnection;
    }
    public double getBillAmount() {
        return billAmount;
    }
    public void setBillAmount(double billAmount) {
        this.billAmount = billAmount;
    }
    public bool getStatus() {
        return status;
    }
    public void setStatus(bool status) {
        this.status = status;
    }
}

internal class Scanner { private readonly string input=Console.In.ReadToEnd(); private int position=0; private void Skip(){while(position<input.Length&&char.IsWhiteSpace(input[position]))position++;} public string next(){Skip();int st=position;while(position<input.Length&&!char.IsWhiteSpace(input[position]))position++;return input.Substring(st,position-st);} public string nextLine(){if(position>=input.Length)return "";if(input[position]=='\r'||input[position]=='\n'){if(input[position++]=='\r'&&position<input.Length&&input[position]=='\n')position++;else if(position<input.Length&&input[position]=='\n')position++;return "";}int st=position;while(position<input.Length&&input[position]!='\r'&&input[position]!='\n')position++;string v=input.Substring(st,position-st);if(position<input.Length&&input[position]=='\r')position++;if(position<input.Length&&input[position]=='\n')position++;return v;} public int nextInt()=>int.Parse(next(),CultureInfo.InvariantCulture); public long nextLong()=>long.Parse(next(),CultureInfo.InvariantCulture); public double nextDouble()=>double.Parse(next(),CultureInfo.InvariantCulture); public bool nextBoolean()=>bool.Parse(next()); public void close(){} }
internal static class JavaCompat { public static T[] CopyOf<T>(T[] a,int n){Array.Resize(ref a,n);return a;} public static string JoinArray<T>(T[] a)=>"["+string.Join(", ",a)+"]"; public static string Format(string f,params object[] a)=>Fmt(f,a); public static void Printf(string f,params object[] a)=>Console.Write(Fmt(f,a)); private static string Fmt(string f,object[] a){int i=0;return Regex.Replace(f,@"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])",m=>{string z=m.Value;if(z=="%%")return "%";if(z=="%n")return Environment.NewLine;if(i>=a.Length)return z;object v=a[i++];char c=z[z.Length-1];if(c=='d'||c=='i')return Convert.ToInt64(v,CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);if(c=='f'||c=='F'){Match p=Regex.Match(z,@"\.(\d+)");int n=p.Success?int.Parse(p.Groups[1].Value):6;return Convert.ToDouble(v,CultureInfo.InvariantCulture).ToString("F"+n,CultureInfo.InvariantCulture);}return Convert.ToString(v,CultureInfo.InvariantCulture);});} }

}
