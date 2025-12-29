using System.Drawing;
public abstract class Shape {
    private string _color = string.Empty;
    public Shape (string color)
    {
        _color=color;
    }
public abstract void ToString();
    public abstract void Area();
    public abstract void Perimeter();
}