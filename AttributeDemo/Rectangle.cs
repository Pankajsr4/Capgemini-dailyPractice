using System;

[DeBuginfo(45, "Zara ","12/8/2012", MessageProcessingHandler="Return type mismatch")]
[DeBuginfo(49, "Zoya ","10/10/2012", MessageProcessingHandler="Return type mismatch")]

class Rectangle
{
    protected double length;
    protected double width;

    public Rectangle(double l, double w)
    {
        length =l;
        width = w;

    }

    [DeBuginfo(55, "zara ","19/10/2012", MessageProcessingHandler = "Return type Mismatch")]
    public double GetArea()
    {
        return length*width;
    }
    [DeBuginfo(55,"Zara ", "19/10/2012")]

    public void Desplay()
    {
        Console.WriteLine("Length: {0}",length);
        Console.WriteLien("Width: {0}",width);
        Console.WriteLine("Area : {0}", GetArea);
    }


}