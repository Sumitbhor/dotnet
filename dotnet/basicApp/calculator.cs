namespace Calculator;
public class Calculator
{
    public double num1; 
    public  double num2 ;

    public Calculator(double num1 , double num2)
    {
        this.num1 = num1; 
        this.num2=num2;
    }
   public double Add()
    {
        double result = num1+ num2;
        return  result ;
    }

    public double sub()
    {
        double result = num1- num2;
        return  result ;
    }


    public double multiply()
    {
        double result = num1* num2;
        return  result ;
    }

    public double division()
    {
        double result = num1/ num2;
        return  result ;
    }

}