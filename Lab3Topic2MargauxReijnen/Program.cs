using System;

namespace Lab3Topic2MargauxReijnen;

internal class Program
{
    static void Main (string[] args)
    {
        Console.WriteLine("Working with methods");

        //We need to call/run/execute our method(s)
        double lbValue = 32;
        double kgValue = ConvertLbToKg(lbValue); //If the method is static we can call it without creating an object first
    }//Main

    //Methods inside the class but outside the Main() method

    //Method to convert the mass in lb (pounds) to kg (kilograms)
    //Formula : approximately divide by 2.20462262
    public static double ConvertLbToKg(double lb) //Capital letter for public method name (Pascal case =/ Camel case) => convention
    {
        double kg = lb/ 2.20462262;
        return kg;
    }

}//Class



