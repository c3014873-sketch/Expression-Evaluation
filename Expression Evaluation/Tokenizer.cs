using System;
using System.Collections.Generic;
using System.Text;

namespace Expression_Evaluation
{
    public static class Tokenizer
    {
        public static List<string> Tokenize(string input)
        {
            var tokens = new List<string>();
            int i = 0;

            while (i < input.Length)
            {
                char c = input[i];

                // Skip spaces
                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                // 🔹 Numbers
                if (char.IsDigit(c))
                {
                    string number = "";
                    while (i < input.Length && (char.IsDigit(input[i]) || input[i] == '.'))
                    {
                        number += input[i];
                        i++;
                    }
                    tokens.Add(number);
                    continue;
                }

                // 🔹 Words (variables or keywords)
                if (char.IsLetter(c))
                {
                    string word = "";
                    while (i < input.Length && char.IsLetter(input[i]))
                    {
                        word += input[i];
                        i++;
                    }

                    // Normalize keywords
                    string lower = word.ToLower();

                    if (lower == "and" || lower == "or" || lower == "not" ||
                        lower == "true" || lower == "false")
                    {
                        tokens.Add(lower);
                    }
                    else
                    {
                        tokens.Add(word); // variable
                    }

                    continue;
                }

                // 🔹 Multi-character operators
                if (i + 1 < input.Length)
                {
                    string twoChar = input.Substring(i, 2);

                    if (twoChar == "<=" || twoChar == ">=" ||
                        twoChar == "==" || twoChar == "!=" || twoChar == "=!")
                    {
                        tokens.Add(twoChar);
                        i += 2;
                        continue;
                    }
                }

                // 🔹 Single-character operators
                if ("+-*/^()<>".Contains(c))
                {
                    tokens.Add(c.ToString());
                    i++;
                    continue;
                }

                // Unknown character
                throw new Exception("Invalid character: " + c);
            }

            return tokens;
        }
    }
}
