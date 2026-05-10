
//// Challenge 1

Console.WriteLine("Please enter a word");
string userInput = Console.ReadLine().ToLower();
var userChars = userInput.ToCharArray();
Console.WriteLine(IsPalindrome(userChars));
static bool IsPalindrome(char[] userChars)
{
    int j = userChars.Length - 1;
    for (int i = 0; i < userChars.Length / 2; i++)
    {
        if (userChars[i] != userChars[j])
        {
            return false;
        }
        j--;
    }

    return true;
}

//// Challenge 2

string userInput1 = "1q2w3e";
int output;
Console.WriteLine(SumDigitsInString(userInput1));

static int SumDigitsInString(string input)
{
    int output = 0;
    foreach (char i in input)
    {
        if (char.IsDigit(i))
        {
            output += int.Parse(i.ToString());
        }
    }
    return output;
}

//// Challenge 3

int target = 9;
int[] nums = { 2, 7, 11, 15 };
for (int i = 0; i < nums.Length - 1; i++)
{
    for (int j = i + 1; j < nums.Length; j++)
    {
        if (nums[i] + nums[j] == target)
        {
            Console.WriteLine($"{i}, {j}");
        }
    }
}

// Challenge 4

string s = "ABFCACDB";
Console.WriteLine($"This is the original string: {s}");
while (s.Contains("AB") || s.Contains("CD"))
{
    s = s.Replace("AB", "");
    s = s.Replace("CD", "");
}
Console.WriteLine(s.Length);

