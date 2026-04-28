using System;
using System.Collections.Generic;
using System.Text;

namespace Expression_Evaluation
{
    public static class VariableStore
    {
        private static Dictionary<string, object> variables = new();

        public static object GetValue(string token)
        {
            if (double.TryParse(token, out double num))
                return num;

            if (token == "true" || token == "false")
                return bool.Parse(token);

            if (!variables.ContainsKey(token))
            {
                Console.Write($"Enter value for {token}: ");
                string input = Console.ReadLine();

                if (input == "true" || input == "false")
                    variables[token] = bool.Parse(input);
                else
                    variables[token] = double.Parse(input);
            }

            return variables[token];
        }
    }
}
