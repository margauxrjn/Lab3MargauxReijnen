using System;

namespace Lab3Topic1MargauxReijnen //We can also use namespace namespaceName; and no brackets
{
    
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            string firstSubject = "Java";
            string secondSubject = "#C";
            Console.WriteLine("Learning" + firstSubject);
            //Another way : $ + {}
            Console.WriteLine($"Then we can learn {secondSubject}");

            string college = "  EFREI  ";
            string trimedCollege = college.Trim(); //Remove spaces

            string company = "ibm";
            Console.WriteLine(company.ToUpper());

            //Numbers -> Integer and Double are the best
            int x=1;
            decimal y=1.5M; //Adding M for deciMal
            double z=56.67;
            float a= 89.5f; //Adding f for float



            string num1 = "75";
            string num2 = "73.56";
            string total1 = num1 + num2; //7573.56 (Combines them together)
            double total2 = int.Parse(num1) + double.Parse(num2); //Need to convert into numbers

            //Hard-coding the values (manually assigning true/false)
            bool liveInTo = false;
            bool workInTo = false;
            bool studyInTo = true;

            //Same as with Java/JS =? OR || AND && ! not
            if(liveInTo || workInTo || studyInTo)
            {
                Console.WriteLine("You can have a library card!");
            }
            else
            {
                Console.WriteLine("You cannot have a library card!");
            }

            //Switch statement
            string fruit = "apple";

            switch (fruit)
            {
                case "apple":
                    Console.WriteLine("The fruit is apple");
                    break;

                case "lemon":
                    Console.WriteLine("The fruit is lemon");
                    break;

                case "orange":
                    Console.WriteLine("The fruit is orange");
                    break; 
                
                case "banana":
                    Console.WriteLine("The fruit is banana");
                    break;
                
                default:
                    Console.WriteLine("Hmm!, so you like" + fruit);
                    break;
            }

            //Arrays and lists
            //New array of type "string"            
            string[] namesArray = new string[4]; //Max length = 4 => we can only add 4 elements

            namesArray[0] = "Alex";
            namesArray[1] = "Sam";
            namesArray[2] = "Chow";
            namesArray[3] = "Simpson";

            //Create/declare and initialize (adding values) a new array
            string[] citiesArray = ["Toronto", "Mississauga", "Brampton", "Vaughan"];

            //Creating a new list
            List <string>  citiesList = new(); //Or we can put only []; instead of new()
            //Adding elements to the list
            citiesList.Add("Toronto");
            citiesList.Add("Scarborough");

            //Create a new list and initialize it
            List<string> colors = new List<string> {"Red", "Green", "Blue"}; 
        }//Main
    }//Class
}//Namespace


