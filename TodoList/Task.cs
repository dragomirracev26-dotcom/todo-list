using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Task
{
    public string Description; 
    public bool IsCompleted; 

    public Task(string description)
    {
        Description = description; 
        IsCompleted = false;
    }
    public void MarkCompleted()
    {
        IsCompleted = true; 
    }
    public void ShowInfo()
    {
        string status;
        if (IsCompleted == true)
        {
            status = "[✓]";
        }
        else
        {
            status = "[ ]"; 
        }
        Console.WriteLine(status + " " + Description);
    }
}
