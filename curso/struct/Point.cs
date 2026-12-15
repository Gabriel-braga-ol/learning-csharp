namespace ConsoleApp1;

public struct Point
{
    public double X;
    public double Y;
    private int v1;
    private int v2;

    public Point(int v1, int v2) : this()
    {
        this.v1 = v1;
        this.v2 = v2;
    }

    public override string ToString()
    {
        return "(" + X + ", " + Y + ")";
    }
}