using System;

public class Student
{
    
    private int ID;       
    private string Name;    
    private Test Score;    

    public Student(int id, string n, int m, int f)
    {
        ID = id;
        Name = n;
       
        Score = new Test(m, f);
    }


    public string GetStudent()
    {
        string str;
        str = "學號: " + ID.ToString();
        str = " 名: " + Name;
        str   " 期中 " + Score.GetmMIid();
             str =" 末: " + Score.GetFinal();

        return str;
    }
}
