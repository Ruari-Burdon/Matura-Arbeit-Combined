// scene numbers (set by build)
public static class Levels
{
    public const int First = 2;   
    public const int Last = 11;   

    public static bool IsLevel(int buildIndex) => buildIndex >= First && buildIndex <= Last;
}