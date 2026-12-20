using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace IPA3_IPA3
{

public class IPA3 {
    public static void Main(string[] args) {
        Student[] student = new Student[4];
        Scanner sc = new Scanner();
        for(int i=0; i<student.Length; i++)
        {
            int a = sc.nextInt();sc.nextLine();
            string b = sc.nextLine();
            string c = sc.nextLine();
            double d = sc.nextDouble();sc.nextLine();
            bool e = sc.nextBoolean(); 

            student[i] = new Student(a,b,c,d,e);
        }

        int ans1 = findCountofDayscholarStudents(student);
        if(ans1>0)
        {
            Console.WriteLine(ans1);
        }
        else
        {
            Console.WriteLine("No student found");
        }

        Student ans2 = findStudentWithSecondHighestScore(student);
        if(ans2== null)
        {
            Console.WriteLine("No student found");
        }
        else{
            Console.WriteLine(ans2.getRollNo()+"#"+ans2.getName()+"#"+ans2.getScore());
        }
    }
    public static int findCountofDayscholarStudents(Student[] student)
    {
        int count=0;
        for(int i=0; i<student.Length; i++)
        {
            if (student[i].getDayScholar()==true && student[i].getScore()>80)
            {
                count++;
            }
        }
        if(count>0)
        {
            return count;
        }
        return 0;
    }
    public static Student findStudentWithSecondHighestScore(Student[] student)
    {
        double[] arr = new double[0];  // length of array = 0
        for(int i=0; i<student.Length; i++)
        {
            if(student[i].getDayScholar()==false)
            {
                arr = JavaCompat.CopyOf(arr,arr.Length+1); // length of array = 1
                arr[arr.Length-1] = student[i].getScore();
            }
        }
        Array.Sort(arr);
        double shs = arr[arr.Length-2];
        for(int i=0; i<student.Length; i++)
        {
            if(student[i].getScore()== shs)
            {
                return student[i];
            }
        }

        return null;
    }
}
public class Student
{
    private int rollNo;
    private string name;
    private string branch;
    private double score;
    private bool dayScholar;

// constructor   

    public Student(int rollNo, string name, string branch, double score, bool dayScholar)
    {
        this.rollNo = rollNo;
        this.name = name;
        this.branch = branch;
        this.score = score;
        this.dayScholar = dayScholar;
    }

// getter and setter to access by main method

    public int getRollNo()
    {
        return rollNo;
    }
    public void setRollNo(int rollNo)
    {
        this.rollNo = rollNo;
    }
    public string getName()
    {
        return name;
    }
    public void setName(string name)
    {
        this.name= name;
    }
    public string getBranch()
    {
        return branch;
    }
    public void setBranch(string branch)
    {
        this.branch = branch;
    }
    public double getScore()
    {
        return score;
    }
    public void setScore(double score)
    {
        this.score = score;
    }
    public bool getDayScholar()
    {
        return dayScholar;
    }
    public void setDayScholar(bool dayScholar)
    {
        this.dayScholar = dayScholar;
    }

}

internal class Scanner
{
    private readonly string input = Console.In.ReadToEnd();
    private int position = 0;
    private void SkipWhiteSpace() { while (position < input.Length && char.IsWhiteSpace(input[position])) position++; }
    public string next() { SkipWhiteSpace(); int start = position; while (position < input.Length && !char.IsWhiteSpace(input[position])) position++; return input.Substring(start, position - start); }
    public string nextLine() { if (position >= input.Length) return ""; if (input[position] == '\r' || input[position] == '\n') { if (input[position++] == '\r' && position < input.Length && input[position] == '\n') position++; else if (position < input.Length && input[position] == '\n') position++; return ""; } int start = position; while (position < input.Length && input[position] != '\r' && input[position] != '\n') position++; string value = input.Substring(start, position - start); if (position < input.Length && input[position] == '\r') position++; if (position < input.Length && input[position] == '\n') position++; return value; }
    public int nextInt() => int.Parse(next(), CultureInfo.InvariantCulture);
    public long nextLong() => long.Parse(next(), CultureInfo.InvariantCulture);
    public double nextDouble() => double.Parse(next(), CultureInfo.InvariantCulture);
    public bool nextBoolean() => bool.Parse(next());
    public string nextToken() => next();
    public void close() { }
}
internal static class JavaCompat
{
    public static T[] CopyOf<T>(T[] source, int length) { Array.Resize(ref source, length); return source; }
    public static string JoinArray<T>(T[] source) => "[" + string.Join(", ", source) + "]";
    public static string Format(string format, params object[] args) { return PrintFormat(format, args); }
    public static void Printf(string format, params object[] args) { Console.Write(PrintFormat(format, args)); }
    private static string PrintFormat(string format, object[] args) {
        int index = 0;
        return Regex.Replace(format, @"%([-#+ 0,(]*\d*(?:\.\d+)?[a-zA-Z%])", m => {
            string spec = m.Value; if (spec == "%%") return "%"; if (spec == "%n") return Environment.NewLine;
            if (index >= args.Length) return spec;
            object value = args[index++]; char conv = spec[spec.Length - 1];
            if (conv == 'd' || conv == 'i') return Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            if (conv == 'f' || conv == 'F') { Match p = Regex.Match(spec, @"\.(\d+)"); int digits = p.Success ? int.Parse(p.Groups[1].Value) : 6; return Convert.ToDouble(value, CultureInfo.InvariantCulture).ToString("F" + digits, CultureInfo.InvariantCulture); }
            if (conv == 's') return Convert.ToString(value, CultureInfo.InvariantCulture);
            if (conv == 'c') return Convert.ToChar(value, CultureInfo.InvariantCulture).ToString();
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        });
    }
}

}
