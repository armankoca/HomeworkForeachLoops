/*
 * Ask the user for their first name.
 * Continue asking until there are no more.
 * Then loop through each name using foreach and tell each person hello on the console.
 */

string userInput;
List<string> names = new List<string>();
do
{
    Console.WriteLine("Please enter your first name (or type 'exit' to finish):");
    userInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(userInput) && userInput.ToLower() != "exit")
    {
        names.Add(userInput);
    }
}
while (!string.IsNullOrWhiteSpace(userInput) && userInput.ToLower() != "exit");

foreach (string name in names)
{
    Console.WriteLine($"Hello, {name}!");
}