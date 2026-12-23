using Donutask.Pleccatives;

namespace Donutask.Pleccatives.Example
{
    enum CalculatorMode
    {
        Combine,
        Separate,
        Fuse,
        Diffuse
    }

    // Basic calculator for pleccative numbers
    public class Calculator
    {
        public static void RunCalculator()
        {
            CalculatorMode mode;

            while (true)
            {
            startPrompt:
                Console.WriteLine("Choose Operation (type first letter): Combine, Separate, Fuse, Diffuse.");
                string? txt = Console.ReadLine();
                if (txt == null) { goto startPrompt; }

                if (txt.Equals("c", StringComparison.OrdinalIgnoreCase))
                {
                    mode = CalculatorMode.Combine;
                }
                else if (txt.Equals("s", StringComparison.OrdinalIgnoreCase))
                {
                    mode = CalculatorMode.Separate;
                }
                else if (txt.Equals("f", StringComparison.OrdinalIgnoreCase))
                {
                    mode = CalculatorMode.Fuse;
                }
                else if (txt.Equals("d", StringComparison.OrdinalIgnoreCase))
                {
                    mode = CalculatorMode.Diffuse;
                }
                else
                {
                    Console.WriteLine("Not a valid operation!");
                    goto startPrompt;
                }

                Console.WriteLine("Enter number A");
                txt = Console.ReadLine();
                PleccativeInteger a = PleccativeInteger.Parse(txt);

                Console.WriteLine("Enter number B");
                txt = Console.ReadLine();
                PleccativeInteger b = PleccativeInteger.Parse(txt);

                char symbol;
                PleccativeInteger result;

                switch (mode)
                {
                    case CalculatorMode.Combine:
                        symbol = PleccativeInteger.CombinationSymbol;
                        result = Operations.Combination(a, b);
                        break;
                    case CalculatorMode.Separate:
                        symbol = PleccativeInteger.SeparationSymbol;
                        result = Operations.Separation(a, b);
                        break;
                    case CalculatorMode.Fuse:
                        symbol = PleccativeInteger.FusionSymbol;
                        result = Operations.Fusion(a, b);
                        break;
                    case CalculatorMode.Diffuse:
                        symbol = PleccativeInteger.DiffusionSymbol;
                        result = Operations.Diffusion(a, b);
                        break;
                    default:
                        throw new NotImplementedException("Unsupported operation " + mode);
                }

                Console.WriteLine(string.Format("{0} {1} {2} = {3}", a, symbol, b, result));
            }
        }
    }
}