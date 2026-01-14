
namespace Task_1;

public class Ractangle
{
    public int Width;
    public int Height;
    public string color;

    public int GetArea()
    {
        return Width*Height;
    }

    public int GetPerimeter()
    {
        return (Width+Height)*2;
    }
}
