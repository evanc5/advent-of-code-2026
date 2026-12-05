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
            switch (ButtonType)
            {
                case Operation.Append:
                    return int.Parse($"{currentValue}{A}");
                case Operation.Multiply:
                    return currentValue * A;
                case Operation.Divide:
                    return currentValue / A;
                case Operation.Replace:
                    var replacement = currentValue.ToString().Replace(A.ToString(), B.ToString());
                    return int.Parse(replacement);
                case Operation.Octal:
                    var octal = Convert.ToString(currentValue, 8);
                    return int.Parse(octal);
                case Operation.Backspace:
                    var display = currentValue.ToString();
                    if (display.Length <= 1) return 0;
                    return int.Parse(display[..^1]);
                default:
                    throw new InvalidOperationException("Button not initialized");
            }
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
