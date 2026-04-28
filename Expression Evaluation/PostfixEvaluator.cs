using System;
using System.Collections.Generic;
using System.Text;

namespace Expression_Evaluation
{
    public static class PostfixEvaluator
    {
        public static object Evaluate(List<string> postfix)
        {
            var stack = new Stack<object>();

            foreach (var token in postfix)
            {
                if (OperatorHelper.IsOperand(token))
                {
                    stack.Push(VariableStore.GetValue(token));
                }
                else if (token == "not")
                {
                    bool val = Convert.ToBoolean(stack.Pop());
                    stack.Push(!val);
                }
                else
                {
                    var b = stack.Pop();
                    
                    var a = stack.Pop();
                    stack.Push(OperatorHelper.Apply(a, b, token));
                }
            }

            return stack.Pop();
        }
    }
}
