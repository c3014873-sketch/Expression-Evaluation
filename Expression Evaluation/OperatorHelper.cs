using System;
using System.Collections.Generic;
using System.Text;

namespace Expression_Evaluation
{
    public static class OperatorHelper
    {
        public static int Precedence(string op)
        {
            switch (op)
            {
                case "not":
                    return 5;

                case "^":
                    return 4;

                case "*":
                case "/":
                    return 3;

                case "+":
                case "-":
                    return 2;

                case "<":
                case "<=":
                case ">":
                case ">=":
                case "==":
                case "!=":
                    return 1;

                case "and":
                    return 0;

                case "or":
                    return -1;

                default:
                    return -2;
            }
        }

        public static bool IsOperand(string token)
        {
            return !(Precedence(token) != -2 || token == "(" || token == ")");
        }

        public static object Apply(object a, object b, string op)
        {
            double x = Convert.ToDouble(a);
            double y = Convert.ToDouble(b);

            switch (op)
            {
                case "+":
                    return x + y;

                case "-":
                    return x - y;

                case "*":
                    return x * y;

                case "/":
                    return x / y;

                case "^":
                    return Math.Pow(x, y);

                case "<":
                    return x < y;

                case "<=":
                    return x <= y;

                case ">":
                    return x > y;

                case ">=":
                    return x >= y;

                case "==":
                    return x == y;

                case "!=":
                    return x != y;

                case "and":
                    return Convert.ToBoolean(a) && Convert.ToBoolean(b);

                case "or":
                    return Convert.ToBoolean(a) || Convert.ToBoolean(b);

                default:
                    throw new Exception("Unknown operator: " + op);
            }
        }
    }
}
