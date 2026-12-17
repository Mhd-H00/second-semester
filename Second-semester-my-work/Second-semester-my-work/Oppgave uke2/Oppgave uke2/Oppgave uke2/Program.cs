//2. Reverse a String

//Read a string and print it reversed.

//Ikke bruk innebygde metoder.

//Console.Write("Skriv inn en tekst: ");
//string s = Console.ReadLine();
//if (s == null) return;

//for (int i = s.Length - 1; i >= 0; i--)

//Console.Write(s[i]);
//Console.WriteLine();



// Build a connsle app that finds the larhest number in 
//an array of integers.


//int[] taller = { 12, 4, 45, 7, 5, 34 };

//int largest = taller[0];

//for (int i = 1; i < taller.Length; i++)
//{
//  if (taller[i] > largest)
//{
//  largest = taller[i];
//}
//}

//Console.WriteLine($"Den største tallet er: {largest}");




//Read N numbers and print their average.

//avg = sum / amount of numbers


//using System.Diagnostics;

//int [] taller = [12, 34, 56, 34, 67, 56, 34, 88];

// legg sammen tallene

//int sum = 0;
//for (int i = 0; i < taller.Length; i++)
//{
  //  sum += taller[i];

//}
//Console.WriteLine($"Summen er: {sum}");

// finn gjennomsnittet
//double gjennomsnitt = (double)sum / taller.Length;

//Console.WriteLine($"Gjennomsnittet er: {gjennomsnitt}");

// resultatet skal være et desimaltall


//4. Character Count


## Character Counter – Quick Start

**Task:** Build a console app that counts how many times a specific character
appears in a string (case-insensitive) using Regex.

### Essential C# Syntax

```csharp
# Import Regex:
using System.Text.RegularExpressions;
```

## Python → C#

| Python                      | C#                                      |
|-----------------------------|-----------------------------------------|
| `import re`                 | `using System.Text.RegularExpressions;` |
| `re.findall(pattern, text)` | `Regex.Matches(text, pattern)`          |
| `len(matches)`              | `matches.Count`                         |
| `text.lower()`              | `text.ToLower()`                        |
| `char.lower()`              | `char.ToLower()`                        |
 

###



// Character Counter – Solution


using System;
using System.Text.RegularExpressions;

// Read input string
Console.Write("Enter text: ");
string text = Console.ReadLine() ?? string.Empty;

// Read target character
Console.Write("Enter a single character to count: ");
string charInput = Console.ReadLine() ?? string.Empty;

// Validate character input
charInput = charInput.Trim();
if (charInput.Length != 1)
{
    Console.WriteLine("Please enter exactly one character.");
    return;
}

char target = charInput[0];

// Build a safe regex pattern for the character
// Use Regex.Escape to ensure special characters are treated literally
string pattern = Regex.Escape(target.ToString());

// Count matches (case-insensitive)
int count = Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;

// Output result
Console.WriteLine($"The character '{target}' appears {count} time(s) (case-insensitive).");




