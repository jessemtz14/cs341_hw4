// CS 341 - Spring 2025
// Homework 4 
// Name: Jesse Martinez
// Original author: Prof. Joe Hummel
// Modified by: Ellen Kidane
// --------------------------------------------------------------
// Description: 
// This program takes a user's input string and provides various analysis
// 1. Computes the length of the string.
// 2. Counts the total number of vowels.
// 3. Counts the occurences of each vowel (a, e, i, o, u)
// 4. Count the occurences of each character (letters & punctuation)
// 5. Determines if the string can be rearranged into a palindrome
// 6. Rotates the voews in the string ( a -> e, e -> i, etc.).
// 7. Executes all of the above commands.
//-----------------------------------------------------------------------------------------------------------------------
// EXTRA CREDIT test cases

// Test Case 1 (Command 1):
// 1. Input: "hello world!"
// 2. Purpose:
//        - to check if spaces and punctuation are included in the character count
// 3. Expected output:
//        -Length of phrase: 12
//
// Test Case 2 (Command 1)
// 1. Input: ""
// 2. Purpose:
//        - To test if the function correctly returns `0` for an empty string.
// 3. Expected Output:
//        - Length of phrase: 0
//
// Test Case 3 (Command 1)
//     1. Input: "1234567890"
//     2. Purpose:
//        - To verify that digits are included in the character count.
//     3. Expected Output:
//        - Length of phrase: 10
// 
// Test Case 4 (Command 1)
//     1. Input: "   leading and trailing spaces   "
//     2. Purpose:
//        - To confirm that spaces are counted as characters.
//     3. Expected Output:
//        - Length of phrase: 32
//
// Test Case 5 (Command 1)
//     1. Input: "Special characters! @#$%^&*()"
//     2. Purpose:
//        - To ensure that special characters are counted.
//     3. Expected Output:
//        - Length of phrase: 28
//
// Test Case 6 (Command 2)
//     1. Input: "aeiou"
//     2. Purpose:
//        - To verify that all vowels are counted correctly.
//     3. Expected Output:
//        - Number of vowels: 5
//
//  Test Case 7 (Command 2)
//     1. Input: "HELLO WORLD"
//     2. Purpose:
//        - To test if uppercase vowels are counted correctly.
//     3. Expected Output:
//        - Number of vowels: 3
//
// Test Case 8 (Command 2)
//     1. Input: "bcd fghjklmn"
//     2. Purpose:
//        - To confirm that no vowels return a count of 0.
//     3. Expected Output:
//        - Number of vowels: 0
//
// Test Case 9 (Command 2)
//     1. Input: "This is a test sentence with multiple vowels."
//     2. Purpose:
//        - To check normal sentence structure with a mix of vowels and consonants.
//     3. Expected Output:
//        - Number of vowels: 13
//
// Test Case 10 (Command 2)
//     1. Input: "Why? Why not?"
//     2. Purpose:
//        - To confirm that non-vowel characters (punctuation, 'y') are ignored.
//     3. Expected Output:
//        - Number of vowels: 1
//
// Test Case 11 (Command 3)
//     1. Input: "aaaaaa"
//     2. Purpose:
//        - To check if the function correctly counts multiple occurrences of a single vowel.
//     3. Expected Output:
//        - 'a': 6
//        - 'e': 0
//        - 'i': 0
//        - 'o': 0
//        - 'u': 0
//
// Test Case 12 (Command 3)
//     1. Input: "The quick brown fox jumps over the lazy dog"
//     2. Purpose:
//        - To verify that all vowels (`a, e, i, o, u`) are counted accurately in a long sentence.
//     3. Expected Output:
//        - 'a': 1
//        - 'e': 3
//        - 'i': 1
//        - 'o': 4
//        - 'u': 2
//
// Test Case 13 (Command 3)
//     1. Input: "HELLO WORLD"
//     2. Purpose:
//        - To check if the function correctly handles uppercase vowels.
//     3. Expected Output:
//        - 'a': 0
//        - 'e': 1
//        - 'i': 0
//        - 'o': 2
//        - 'u': 0
//
// Test Case 14 (Command 3)
//     1. Input: "This is an example sentence to test vowel counting."
//     2. Purpose:
//        - To test vowel counting in a natural sentence with spaces and punctuation.
//     3. Expected Output:
//        - 'a': 3
//        - 'e': 7
//        - 'i': 3
//        - 'o': 2
//        - 'u': 1
//
// Test Case 15 (Command 3)
//     1. Input: "bcdfg hjklmnpqrstvwxyz"
//     2. Purpose:
//        - To confirm that no vowels return a count of 0 for all vowels.
//     3. Expected Output:
//        - 'a': 0
//        - 'e': 0
//        - 'i': 0
//        - 'o': 0
//        - 'u': 0
//
// Test Case 16 (Command 4)
//     1. Input: "hello world"
//     2. Purpose:
//        - To verify that each letter is counted correctly.
//     3. Expected Output:
//        - 'a': 0
//        - 'b': 0
//        - 'c': 0
//        - 'd': 1
//        - 'e': 1
//        - 'h': 1
//        - 'l': 3
//        - 'o': 2
//        - 'r': 1
//        - 'w': 1
//
// Test Case 17 (Command 4)
//     1. Input: "HELLO WORLD!!!"
//     2. Purpose:
//        - To ensure uppercase letters are counted correctly.
//        - To verify that punctuation marks are counted.
//     3. Expected Output:
//        - 'H': 1
//        - 'E': 1
//        - 'L': 3
//        - 'O': 2
//        - 'W': 1
//        - 'R': 1
//        - 'D': 1
//        - '!': 3
//
// Test Case 18 (Command 4)
//     1. Input: "1234567890"
//     2. Purpose:
//        - To check if numbers are counted correctly.
//     3. Expected Output:
//        - '1': 1
//        - '2': 1
//        - '3': 1
//        - '4': 1
//        - '5': 1
//        - '6': 1
//        - '7': 1
//        - '8': 1
//        - '9': 1
//        - '0': 1
//
// Test Case 19 (Command 4)
//     1. Input: "The quick brown fox jumps over the lazy dog."
//     2. Purpose:
//        - To confirm that each letter of the alphabet appears at least once in a pangram.
//        - To verify that spaces and punctuation are counted.
//     3. Expected Output:
//        - 'a': 1
//        - 'b': 1
//        - 'c': 1
//        - 'd': 2
//        - 'e': 3
//        - 'f': 1
//        - 'g': 1
//        - 'h': 2
//        - 'i': 1
//        - 'j': 1
//        - 'k': 1
//        - 'l': 1
//        - 'm': 1
//        - 'n': 2
//        - 'o': 4
//        - 'p': 1
//        - 'q': 1
//        - 'r': 2
//        - 's': 1
//        - 't': 2
//        - 'u': 2
//        - 'v': 1
//        - 'w': 1
//        - 'x': 1
//        - 'y': 1
//        - 'z': 1
//        - '.': 1
//
// Test Case 20 (Command 4)
//     1. Input: "!!!! ???? ,,,, .... ;;;;"
//     2. Purpose:
//        - To test if multiple punctuation marks are counted correctly.
//     3. Expected Output:
//        - '!': 4
//        - '?': 4
//        - ',': 4
//        - '.': 4
//        - ';': 4
//
// Test Case 21 (Command 5)
//     1. Input: "civic"
//     2. Purpose:
//        - To verify that the function correctly identifies a word that is already a palindrome.
//     3. Expected Output:
//        - The phrase can be rearranged into a palindrome!
//
// Test Case 22 (Command 5)
//     1. Input: "a santa at nasa"
//     2. Purpose:
//        - To check if spaces are ignored in the palindrome check.
//     3. Expected Output:
//        - The phrase can be rearranged into a palindrome!
//
// Test Case 23 (Command 5)
//     1. Input: "hello"
//     2. Purpose:
//        - To confirm that a non-palindromic word is correctly identified as not rearrangeable into a palindrome.
//     3. Expected Output:
//        - The phrase cannot be rearranged into a palindrome.
//
// Test Case 24 (Command 5)
//     1. Input: "was it a car or a cat i saw"
//     2. Purpose:
//        - To verify that the function correctly ignores spaces when checking for palindrome rearrangement.
//     3. Expected Output:
//        - The phrase can be rearranged into a palindrome!
//
// Test Case 25 (Command 5)
//     1. Input: "abcdefg"
//     2. Purpose:
//        - To check that a string where every character appears only once is correctly marked as not a palindrome.
//     3. Expected Output:
//        - The phrase cannot be rearranged into a palindrome
//
// Test Case 26 (Command 6)
//     1. Input: "hello world"
//     2. Purpose:
//        - To verify that only vowels are changed, while consonants and spaces remain the same.
//     3. Expected Output:
//        - "hillu wurld"
//
// Test Case 27 (Command 6)
//     1. Input: "the quick brown fox jumps over the lazy dog"
//     2. Purpose:
//        - To ensure that all vowels (`a, e, i, o, u`) rotate correctly in a sentence.
//     3. Expected Output:
//        - "thi qaock brewn fux jamps uvir thi lezy dug"
//
// Test Case 28 (Command 6)
//     1. Input: "aeiou"
//     2. Purpose:
//        - To confirm that each vowel rotates to the next vowel in the sequence.
//     3. Expected Output:
//        - "eioua"
//
// Test Case 29 (Command 6)
//     1. Input: "bcdfg hjklmnpqrstvwxyz"
//     2. Purpose:
//        - To check that the function does nothing if there are no vowels.
//     3. Expected Output:
//        - "bcdfg hjklmnpqrstvwxyz"
//
// Test Case 30 (Command 6)
//     1. Input: "a man a plan a canal panama"
//     2. Purpose:
//        - To ensure that vowel rotation works correctly in a sentence with repeated vowels.
//     3. Expected Output:
//        - "e men e plen e cenel peneme"
//
// Test Case 40 (Command 7)
//     1. Input: "hello world"
//     2. Purpose:
//        - To verify that all commands execute correctly in sequence on a simple phrase.
//     3. Expected Output:
//        Length of phrase: 11

//        Number of vowels: 3

//        Number of each vowel in the phrase:
//        'a': 0
//        'e': 1
//        'i': 0
//        'o': 2
//        'u': 0

//        Number of each character in the phrase:
//        'a': 0
//        'b': 0
//        'c': 0
//        'd': 1
//        'e': 1
//        'f': 0
//        'g': 0
//        'h': 1
//        'i': 0
//        'j': 0
//        'k': 0
//        'l': 3
//        'm': 0
//        'n': 0
//        'o': 2
//        'p': 0
//        'q': 0
//        'r': 1
//        's': 0
//        't': 0
//        'u': 0
//        'v': 0
//        'w': 1
//        'x': 0
//        'y': 0
//        'z': 0
//        '.': 0
//        '?': 0
//        '!': 0
//        ',': 0
//        ';': 0
//        ':': 0
//        '-': 0
//        '(': 0
//        ')': 0
//        '[': 0
//        ']': 0
//        '{': 0
//        '}': 0

//        The phrase cannot be rearranged into a palindrome.

//        Rotated vowels: "hillu wurld"
//
// Test Case 41 (Command 7)
//     1. Input: "a man a plan a canal panama"
//     2. Purpose:
//        - To test all functions on a palindrome-friendly sentence with spaces.
//     3. Expected Output:
//        Length of phrase: 27

//        Number of vowels: 10

//        Number of each vowel in the phrase:
//        'a': 6
//        'e': 0
//        'i': 0
//        'o': 0
//        'u': 0

//        Number of each character in the phrase:
//        'a': 6
//        'b': 0
//        'c': 2
//        'd': 0
//        'e': 0
//        'f': 0
//        'g': 0
//        'h': 0
//        'i': 0
//        'j': 0
//        'k': 0
//        'l': 3
//        'm': 1
//        'n': 4
//        'o': 0
//        'p': 1
//        'q': 0
//        'r': 0
//        's': 0
//        't': 0
//        'u': 0
//        'v': 0
//        'w': 0
//        'x': 0
//        'y': 0
//        'z': 0
//        '.': 0
//        '?': 0
//        '!': 0
//        ',': 0
//        ';': 0
//        ':': 0
//        '-': 0
//        '(': 0
//        ')': 0
//        '[': 0
//        ']': 0
//        '{': 0
//        '}': 0

//        The phrase can be rearranged into a palindrome!

//        Rotated vowels: "e men e plen e cenel peneme"
// ----------------------------------------------------------------------------------------------------------------------   
//
// explode:
//
// Given a string s, explodes the string into a list of characters.
// Example: explode "apple" => ['a';'p';'p';'l';'e']
//
let explode (S:string) = 
  List.ofArray (S.ToCharArray())
// ----------------------------------------------------------------------------------------------------------------------   
//
// implode
//
// The opposite of explode --- given a list of characters, returns
// the list as a string. Example: implode ['t';'h';'e'] => "the"
//
let implode (L:char list) = 
  new string(List.toArray L)
// ----------------------------------------------------------------------------------------------------------------------   
//
// length
//
// Compute the length of the string, i.e. how many characters there are. Include spaces
// and punctuation in the count of the number of characters.
let rec length L = 
       match L with
       | [] -> 0 //basecase: empty list returns 0
       | _::tail -> 1 + length tail
// ----------------------------------------------------------------------------------------------------------------------   
//
// isVowel 
//
// helper function to find the vowels in the phrase
let isVowel ch = 
       List.contains ch ['a'; 'e'; 'i'; 'o'; 'u']
//
// countVowels
//
// count the number of vowels the list contains
// uses List.Filter to return the list that is only true when there is a vowel
// then returns the length of that list
let countVowels L =
       L |> List.filter isVowel |> length 
// ---------------------------------------------------------------------------------------------------------------------- 
//
// countEachVowel
//
// counts each vowel in the phrase
let countEachVowel L = 
       let vowels = ['a';'e';'i';'o';'u']
       vowels //for each vowel
       //maps over each vowel and counts how many times it is in the phrase
       |> List.map (fun v -> sprintf "'%c': %d" v (List.filter (fun ch -> ch = v) L |> length))
       |> String.concat "\n" // newline character after it
// ----------------------------------------------------------------------------------------------------------------------   
//
// countEachCharacter
//
// gets the count of each character in the phrase
let countEachCharacter L = 
       // list of all characters in the alphabet
       let characters = ['a';'b';'c';'d';'e';'f';'g';'h';'i';'j';'k';'l';
                     'm';'n';'o';'p';'q';'r';'s';'t';'u';'v';'w';'x';
                     'y';'z';'.';'?';'!';',';';';':';'-';'(';')';'[';
                     ']';'{';'}']
       characters //each character in character
       //maps over each character and counts how many times it appears in the phrase
       |> List.map(fun v -> sprintf "'%c': %d" v (List.filter (fun ch -> ch = v) L |> length))
       |> String.concat "\n" //add a newline at the end of it
// ----------------------------------------------------------------------------------------------------------------------   
//
// isPalindrome
//
// checks to see if the phrase can be written backwards and still spells the same
let isPalindrome L = 
       let letters = List.filter (fun ch -> ch >= 'a' && ch <= 'z') L //keep the a-z only!
       let countOfLetters = 
              ['a'..'z'] 
              |> List.map (fun ch -> List.filter ((=) ch) L |> length) //get the count of each letter
              |> List.filter (fun count -> count % 2 <> 0 ) //get only the odd numbers
              |> length //count how many letters are odd

       //check the length of the count
       if countOfLetters <= 1 then "The phrase can be rearranged into a palindrome!" //0 or 1 then it can be rearranged
       else "The phrase cannot be rearranged into a palindrome." //more than 1 is cannot be rearranged
// ----------------------------------------------------------------------------------------------------------------------   
//
// rotateVowels
//
// rotates all the vowels to the next one in the list
// a->e, e->i, i->o, o->u, u->a and keeps every other character set
let rotateVowels L =
       L //the phrase
       //check each letter in the list with List.map and call a 
       |> List.map (fun ch ->
       if ch = 'a' then 'e'   // change to e
       elif ch = 'e' then 'i' // change to i
       elif ch = 'i' then 'o' // change to o
       elif ch = 'o' then 'u' // change to u
       elif ch = 'u' then 'a' // change to a
       elif ch = 'A' then 'E' // change to E
       elif ch = 'E' then 'I' // change to I
       elif ch = 'I' then 'O' // change to O
       elif ch = 'O' then 'U' // change to U
       elif ch = 'U' then 'A' // change to A
       else ch                // only change the matching characters
       ) 
       |> implode // put the string back together to print it out
// ----------------------------------------------------------------------------------------------------------------------   
// runAll
//
// print all of the functions that we have created.
let runAll L = 
       printfn "Length of phrase: %d" (length L)
       printfn "\nNumber of vowels: %d" (countVowels L)
       printfn "\nNumber of each vowel in the phrase:\n%s" (countEachVowel L)
       printfn "\nNumber of each character in the phrase:\n%s" (countEachCharacter L)
       printfn "\n%s" (isPalindrome L)
       printfn "\nRotated vowels: \"%s\"\n" (rotateVowels L)
// ----------------------------------------------------------------------------------------------------------------------   
[<EntryPoint>]
let main argv =
  printfn "Starting..."
  printfn ""

  // Read in the string from user input
  printf "Enter your input> "
  let input = System.Console.ReadLine()
  printfn ""

  // Turn the string into a list of characters
  let L = explode input
  printfn "Exploded: %A" L
  printfn ""

  // Print the options, and read in the selection from user input
  printfn "Select a command:"
  printfn "  1. Determine the length of the phrase"
  printfn "  2. Find the number of vowels in the phrase"
  printfn "  3. Calculate the number of each vowel in the phrase"
  printfn "  4. Calculate the number of each character in the phrase"
  printfn "  5. Check if the phrase can be rearranged into a palindrome"
  printfn "  6. Rotate the vowels in the phrase"
  printfn "  7. All of the above!"
  printf "Your choice> "
  let cmd = int(System.Console.ReadLine())
  printfn ""

  // Execute the selected command
  match cmd with
  | 1 -> // TO DO - length of phrase
         printfn "Length of phrase: %d\n" (length L)
  | 2 -> // TO DO - number of vowels
         printfn "Number of vowels: %d\n" (countVowels L)
  | 3 -> // TO DO - number of each vowel
         printfn "Number of each vowel in the phrase:\n%s\n" (countEachVowel L)
  | 4 -> // TO DO - number of each character
         printfn "Number of each character in the phrase:\n%s\n" (countEachCharacter L)
  | 5 -> // TO DO - check if phrase can be turned into a palindrome
         printfn "%s\n" (isPalindrome L)
  | 6 -> // TO DO - rotate vowels
         printfn "Rotated vowels: \"%s\"\n" (rotateVowels L)
  | 7 -> // TO DO - all of the above
         runAll L
  | _ -> printfn "Command not recognized."

  printfn "Done!"
  0  // return 0 => success, much like C++