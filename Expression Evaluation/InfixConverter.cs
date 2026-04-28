using System;
using System.Collections.Generic;
using System.Text;

namespace Expression_Evaluation
{
    public static class InfixConverter
    {
        public static List<string> Convert(List<string> tokens)
        {
            var output = new List<string>();
            var stack = new Stack<string>();

            foreach (var token in tokens)
            {
                if (OperatorHelper.IsOperand(token))
                {
                    output.Add(token);
                }
                else if (token == "(")
                {
                    stack.Push(token);
                }
                else if (token == ")")
                {
                    while (stack.Peek() != "(")
                        output.Add(stack.Pop());
                    stack.Pop();
                }
                else
                {
                    while (stack.Count > 0 &&
                           stack.Peek() != "(" &&
                           OperatorHelper.Precedence(stack.Peek()) >= OperatorHelper.Precedence(token))
                    {
                        output.Add(stack.Pop());
                    }
                    stack.Push(token);
                }
            }

            while (stack.Count > 0)
                output.Add(stack.Pop());

            return output;
        }
    }
}
