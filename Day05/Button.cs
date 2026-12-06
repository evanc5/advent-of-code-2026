namespace Day05
{
    public class Button
    {
        private Operation ButtonType { get; }
        private int A { get; }
        private int B { get; }

        public Button(string input)
        {
            input = input[1..^1];
            if (int.TryParse(input, out int parsed))
            {
                A = parsed;
                ButtonType = Operation.Append;
            }
            if (input.Contains('*'))
            {
                A = int.Parse(input[1..]);
                ButtonType = Operation.Multiply;
            }
            if (input.Contains('/'))
            {
                A = int.Parse(input[1..]);
                ButtonType = Operation.Divide;
            }
            if (input.Contains('>'))
            {
                ButtonType = Operation.Replace;
                var split = input.Split("->");
                A = int.Parse(split[0]);
                B = int.Parse(split[1]);
            }
            if (input == "oct")
            {
                ButtonType = Operation.Octal;
            }
            if (input == "bksp")
            {
                ButtonType = Operation.Backspace;
            }
        }

        public int Press(int currentValue)
        {
            int result;
            switch (ButtonType)
            {
                case Operation.Append:
                    result = int.Parse($"{currentValue}{A}");
                    break;
                case Operation.Multiply:
                    result = currentValue * A;
                    break;
                case Operation.Divide:
                    result = currentValue / A;
                    break;
                case Operation.Replace:
                    var replacement = currentValue.ToString().Replace(A.ToString(), B.ToString());
                    result = int.Parse(replacement);
                    break;
                case Operation.Octal:
                    var octal = Convert.ToString(currentValue, 8);
                    result = int.Parse(octal);
                    break;
                case Operation.Backspace:
                    var display = currentValue.ToString();
                    if (display.Length <= 1) return 0;
                    result = int.Parse(display[..^1]);
                    break;
                default:
                    throw new InvalidOperationException("Button not initialized");
            }

            if (result > 9999) return currentValue;
            return result;
        }
    }

    internal enum Operation
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace
    }
}
