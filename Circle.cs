public class Circle : Shape
{
    private double _radius;
    private string _color;
    public Circle (double radius,string color):base(color)
    {
        _color=color;
        _radius=radius;
    }
    public override void ToString()
    {
        System.Console.WriteLine(_color);
    }
    public override void Area()
    {
        System.Console.WriteLine( 3.14*System.Math.Pow(_radius,2));
    }
    public override void Perimeter()
    {
    System.Console.WriteLine( 2*_radius*3.14);
    }
}