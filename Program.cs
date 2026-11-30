// Import the culture utilities used to format the final dollar amount.
using System.Globalization;

// Display the required welcome message as the first line of program output.
Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

// Ask the user for the package weight and read the entered value.
Console.WriteLine("Please enter the package weight:");
string? weightInput = Console.ReadLine();

// Convert the weight to a decimal and ensure the input is numeric.
if (!decimal.TryParse(weightInput, out decimal weight))
{
    // Inform the user that a package weight could not be read.
    Console.WriteLine("Please enter a valid package weight.");
    // End the program because shipping cannot be calculated from invalid input.
    return;
}

// Reject packages that weigh more than 50 units.
if (weight > 50)
{
    // Display the required heavy-package message.
    Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
    // End the program immediately after reporting the error.
    return;
}

// Ask the user for the package width and read the entered value.
Console.WriteLine("Please enter the package width:");
string? widthInput = Console.ReadLine();

// Convert the width to a decimal and ensure the input is numeric.
if (!decimal.TryParse(widthInput, out decimal width))
{
    // Inform the user that a package width could not be read.
    Console.WriteLine("Please enter a valid package width.");
    // End the program because shipping cannot be calculated from invalid input.
    return;
}

// Ask the user for the package height and read the entered value.
Console.WriteLine("Please enter the package height:");
string? heightInput = Console.ReadLine();

// Convert the height to a decimal and ensure the input is numeric.
if (!decimal.TryParse(heightInput, out decimal height))
{
    // Inform the user that a package height could not be read.
    Console.WriteLine("Please enter a valid package height.");
    // End the program because shipping cannot be calculated from invalid input.
    return;
}

// Ask the user for the package length and read the entered value.
Console.WriteLine("Please enter the package length:");
string? lengthInput = Console.ReadLine();

// Convert the length to a decimal and ensure the input is numeric.
if (!decimal.TryParse(lengthInput, out decimal length))
{
    // Inform the user that a package length could not be read.
    Console.WriteLine("Please enter a valid package length.");
    // End the program because shipping cannot be calculated from invalid input.
    return;
}

// Calculate the sum of the three dimensions.
decimal dimensionTotal = width + height + length;

// Reject packages whose combined dimensions are greater than 50.
if (dimensionTotal > 50)
{
    // Display the required oversized-package message.
    Console.WriteLine("Package too big to be shipped via Package Express.");
    // End the program immediately after reporting the error.
    return;
}

// Multiply dimensions together, multiply by weight, and divide by 100.
decimal quote = width * height * length * weight / 100;

// Format the quote with a dollar sign and exactly two decimal places.
string formattedQuote = quote.ToString("C2", CultureInfo.GetCultureInfo("en-US"));

// Display the final shipping estimate to the user.
Console.WriteLine($"Your estimated total for shipping this package is: {formattedQuote}");

// Thank the user after a successful quote calculation.
Console.WriteLine("Thank you!");
