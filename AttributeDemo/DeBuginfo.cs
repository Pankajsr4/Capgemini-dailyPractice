using System;
using System.ComponentModel;

[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Constructor |
    AttributeTargets.Field |
    AttributeTargets.Method |
    AttributeTargets.Property,
    AllowMultiple = true)]


public class DeBuginfo: Attribute
{
    private int bugNo;
    private string developer;
    private string lastReview;
    public string message;

    public DeBuginfo(int bg, string dev, string d)
    {
        this.bugNo=bg;
        this.developer=dev;
        this.message=d;
    }

    public int BugNo
    {
        get
        {
            return bugNo;
        }
    }

    public string Developer
    {
        get
        {
            return developer;
        }
    }
    
    public string LastReview
    {
        get
        {
            return lastReview;
        }
    }

    public string Message
    {
        get
        {
            return message;
        }
    }
}