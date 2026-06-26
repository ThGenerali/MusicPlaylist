//We will change the list into a Dictionary.
Dictionary<string, List <int>> registeredBands = new Dictionary<string, List<int>>(); //Explaining the dictionary structure: The key is the band name (string) and the value is a list of ratings (List<int>).
//A dictionary is a collection of key-value pairs, where each key is unique and maps to a value. In this case, the key is the band name (string) and the value is a list of ratings (List<int>).

//List<string> bandList = new List<string>();

void PrintWelcomeMessage()
{
    //This @(verbatim literal) let us write the way as we can see
    Console.WriteLine(@"
       
█▀ █▀█ █░█ █▄░█ █▀▄ █▀   █▀▀ █▀█ █▀█ █▀▄
▄█ █▄█ █▄█ █░▀█ █▄▀ ▄█   █▄█ █▄█ █▄█ █▄▀
");
}
void PrintMenuOptions()
{
    Console.WriteLine(@"
What would you like to do?

1 to register a band
2 to show all bands
3 to rate a band
4 to show the average of a band
0 to exit");

    Console.Write("\nPleas select an option: ");
    int ChoosenOption = int.Parse(Console.ReadLine()!); //You use the ! symbol to express that there isnt an null option.

    switch (ChoosenOption)
    {
        case 1:
            Console.Clear();
            BandRegister();
            break;
        case 2:
            Console.Clear();
            ShowAllBands();
            break;
        case 3:
            Console.Clear();
            RateABand();
            break;
        case 4:
            Console.Clear();
            ShowAverageRating();
            break;
        case 0:
            Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        default:
            Console.WriteLine("Invalid Option");
            break;
    }



    void BandRegister()
    {
        Console.Clear();
        Console.WriteLine("Which band do you want to register?");
        string bandName = Console.ReadLine();
        registeredBands.Add(bandName, new List<int>()); //Add the band name as a key and an empty list of ratings as the value in the dictionary
        Console.WriteLine($"the band {bandName} was registered successfully!");
        Thread.Sleep(2000); //Wait 2 seconds before returning to the menu
        Console.Clear();
        PrintMenuOptions();
    }

    void ShowAllBands()
    {
        Console.Clear();
        Console.WriteLine("List of registered bands:");
        //We have to get the bands names' keys in the dictionary. We can use the Keys property of the dictionary to get the list of keys (band names).
        //In the for loop , we will iterate through the keys and print each band name. We will use the index of the loop to display the band number (i + 1) and the band name (registeredBands[i]).
        for (int i = 0; i < registeredBands.Keys.Count; i++) //We use registeredBands.Keys.Count to get the number of registered bands in the dictionary.
        {
            Console.WriteLine($"Band {i + 1}: {registeredBands.Keys.ElementAt(i)}"); //We use registeredBands.Keys.ElementAt(i) to get the band name at the index i in the list of keys.
           
        }
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey(); //Wait for the user to press a key before returning to the menu
        Console.Clear();
        PrintMenuOptions();
    }

    void RateABand()
    {
        Console.WriteLine("Rate a Band");
        Console.WriteLine("Which band do you want to rate?");
        string bandName = Console.ReadLine();
        if (registeredBands.ContainsKey(bandName)) //Check if the band name exists in the dictionary. The .ContainsKey() method returns true if the key exists in the dictionary, otherwise it returns false.
        {
            Console.WriteLine($"You chose to rate the band {bandName}. Please enter a rating between 1 and 5:");
            int rating = int.Parse(Console.ReadLine()!);
            if (rating >= 1 && rating <= 5) //Check if the rating is between 1 and 5
            {
                registeredBands[bandName].Add(rating); //Add the rating to the list of ratings for the band name in the dictionary
                Console.WriteLine($"You rated the band {bandName} with a {rating}.");
            }
            else
            {
                Console.WriteLine("Invalid rating. Please enter a number between 1 and 5.");
            }
        }
        else
        {
            Console.WriteLine($"The band {bandName} is not registered. Please register the band first.");
        }
        Console.Clear();
        PrintMenuOptions();
    }

    void ShowAverageRating()
    {
        Console.WriteLine("Average Rating of a Band");
        Console.WriteLine("Which band do you want to see the average rating?");
        string bandName = Console.ReadLine();
        if (registeredBands.ContainsKey(bandName))
        {
            int sum = 0;
            foreach (int rating in registeredBands[bandName])
            {
                sum += rating;
            }
            int average = sum / registeredBands[bandName].Count;
            Console.WriteLine($"The average rating of the band {bandName} is {average}.");
        }
        else
        {
            Console.WriteLine($"The band {bandName} is not registered.");
        }
        Console.Clear();
        PrintMenuOptions();
    }
}
PrintWelcomeMessage();
PrintMenuOptions();