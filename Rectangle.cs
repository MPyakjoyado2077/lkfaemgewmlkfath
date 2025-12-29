public class Rectangle : Shape
{private string _color;
    private double _side1;
    private double _side2;
    public Rectangle(double side1,double side2,string color):base(color)
    {
        _side1=side1;
        _side2=side2;
    _color=color;
    }
   public override void ToString()
    {
      System.Console.WriteLine( _color);  
    }
    public override void Area()
    {
    System.Console.WriteLine (_side1*_side2);
    }
    public override void Perimeter()
    {
        
        System.Console.WriteLine((_side1+_side2)*2); 
    }

    
}