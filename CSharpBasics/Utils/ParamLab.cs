namespace CSharpBasics.Utils;

public static class ParamLab
{
    public static void A(int x)
    {
        x = 99;
    }

    public static void B(ref int x)
    {
        x = 99;
    }

    public static void C(List<int> list)
    {
        list = new List<int> { -1 };
        list.Add(99); 
    }
}