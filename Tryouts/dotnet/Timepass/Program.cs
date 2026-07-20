public class HelloWorld
{
    void swap( ref int a , ref int b)
    {
        int temp = a ;
        a=b;
        b= temp ;
    }
    public static void Calculator(float r, out float area , out float perimeter)
    {
        area = 3.14f *r*r ;
        perimeter =2*3.14f * r ;

    }

    static void ViewNames(params string [] names)
    {
        foreach(var name in names)
            Console.WriteLine(name);
    }

    struct 
}