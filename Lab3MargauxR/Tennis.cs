using System;

namespace Lab3MargauxR;

//No Main() in this class => Just a blueprint
public class Tennis
{
    //Properties/fields
    //Encapsulation => make our fields private but public getters and setters
    private string _player; //By convention : underscore for private fields
    private string _racket;
    private int _winNumber;


    //Getters & setters : one property to combine both
    public string Player
    {
        get => _player;
        set => _player = value;
    }

    public string Racket
    {
        get => _racket;
        set => _racket = value;
    }

    public int WinNumber
    {
        get => _winNumber;
        set => _winNumber = value;
    }

    //Constructor
    public Tennis(string player, string racket, int winNumber)
    {
        Player = player;
        Racket = racket;
        WinNumber = winNumber;
    }

    //Methods

    public void ShowPlayerInfo()
    {
        //Accessing the private field through the public property
        Console.WriteLine("Player: " + Player);
        Console.WriteLine("Racket: " + Racket);
        Console.WriteLine("Number of wins: " + WinNumber);
    }


    
}//Class