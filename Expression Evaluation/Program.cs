using Expression_Evaluation;
using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter expression:");
        string input = Console.ReadLine();

        var tokens = Tokenizer.Tokenize(input);
        var postfix = InfixConverter.Convert(tokens);

        Console.WriteLine("Postfix: " + string.Join(" ", postfix));

        var result = PostfixEvaluator.Evaluate(postfix);

        Console.WriteLine("Result: " + result);
    }
}