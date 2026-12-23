namespace Donutask.Pleccatives
{
    /// <summary>
    /// Definitions of 3-signed operations for Pleccative Integers.
    /// </summary>
    public static class Operations
    {
        static readonly PleccativeInteger Zero = PleccativeInteger.Zero;

        /// <summary>
        /// Absolute value without sign.
        /// </summary>
        public static uint Magnitude(PleccativeInteger n)
        {
            return n.Value;
        }

        /// <summary>
        /// <para> Similar to addition with 2-signed numbers.</para>
        /// <list type="bullet">
        /// <item>If signs are equal: sign of a, value of a + b</item>
        /// </list>
        /// With differing signs:
        /// <list type="bullet">
        /// <item>If a = b: Zero</item>
        /// <item>If a &gt; b: sign of a, value of a - b</item>
        /// <item>If a &lt; b: sign of b, value of b - a</item>
        /// </list>
        /// </summary>
        public static PleccativeInteger Combination(PleccativeInteger a, PleccativeInteger b)
        {
            if (a.Sign == b.Sign)
            {
                checked { return new PleccativeInteger(a.Sign, a.Value + b.Value); }
            }
            else
            {
                if (a.Value == b.Value)
                {
                    return Zero;
                }
                else
                {

                    Sign resultSign;
                    uint resultValue;
                    if (a.Value > b.Value)
                    {
                        resultSign = a.Sign;
                        checked { resultValue = a.Value - b.Value; }
                    }
                    else
                    {
                        resultSign = b.Sign;
                        checked { resultValue = b.Value - a.Value; }
                    }

                    return new PleccativeInteger(resultSign, resultValue);
                }
            }
        }

        /// <summary>
        /// Similar to subtraction with 2-signed numbers.
        /// If signs are different: sign of a, value of a + b
        /// If signs are the same,
        /// If a = b: Zero
        /// If a &gt; b: sign of a, value of a - b
        /// If a &lt; b: sign of not b, value of b - a
        /// This last case means that there can be two possible results for a separation.
        /// Examples:
        /// +3 ⊖ +5 has a Negative or Pleccative result.
        /// |2 ⊖ |4 has a Positive or Negative result.
        /// -6 ⊖ -8 has a Positive or Pleccative result.
        /// </summary>
        public static PleccativeInteger Separation(PleccativeInteger a, PleccativeInteger b)
        {
            if (a.Sign != b.Sign)
            {
                checked { return new PleccativeInteger(a.Sign, a.Value + b.Value); }
            }
            else
            {
                if (a.Value == b.Value)
                {
                    return Zero;
                }
                else if (a.Value > b.Value)
                {
                    checked { return new PleccativeInteger(a.Sign, a.Value - b.Value); }
                }
                else
                {
                    //  If the signs are equal and the magnitude of the first operand is less than the magnitude of the second operand, 
                    //  the output is the second magnitude minus the first magnitude,
                    //  with a sign not equal to the second operator's sign.
                    checked
                    {
                        Sign resultSign;
                        // There are multiple possible results, but can only handle one case at the moment
                        if (b.Sign == Sign.Positive)
                        {
                            resultSign = Sign.Negative | Sign.Pleccative;
                        }
                        else if (b.Sign == Sign.Negative)
                        {
                            resultSign = Sign.Positive | Sign.Pleccative;
                        }
                        else if (b.Sign == Sign.Pleccative)
                        {
                            resultSign = Sign.Positive | Sign.Negative;
                        }
                        else
                        {
                            throw new ArgumentException("Unknown sign " + b.Sign);
                        }

                        checked
                        {
                            return new PleccativeInteger(resultSign, b.Value - a.Value);
                        }
                    }
                }
            }
        }


        //┌───┬───┬───┬───┐
        //│ x │ + │ - │ | │
        //├───┼───┼───┼───┤
        //│ + │ + │ - │ | │
        //├───┼───┼───┼───┤
        //│ - │ - │ | │ + │
        //├───┼───┼───┼───┤
        //│ | │ | │ + │ - │
        //└───┴───┴───┴───┘
        static readonly Sign[][] fusionTable =
        [
            [Sign.Positive, Sign.Negative, Sign.Pleccative],
            [Sign.Negative, Sign.Pleccative, Sign.Positive],
            [Sign.Pleccative, Sign.Positive, Sign.Negative],
        ];
        // ┌───┬───┬───┬───┐
        // │ x │ + │ - │ | │
        // ├───┼───┼───┼───┤
        // │ + │ + │ - │ | │
        // ├───┼───┼───┼───┤
        // │ - │ | │ + │ - │
        // ├───┼───┼───┼───┤
        // │ | │ - │ | │ + │
        // └───┴───┴───┴───┘        
        static readonly Sign[][] diffusionTable =
        [
            [Sign.Positive, Sign.Negative, Sign.Pleccative],
            [Sign.Pleccative, Sign.Positive, Sign.Negative],
            [Sign.Negative, Sign.Pleccative, Sign.Positive],
        ];


        static Sign GetSignFromTable(Sign a, Sign b, Sign[][] table)
        {
            byte aIdx;
            if (a == Sign.Positive)
            {
                aIdx = 0;
            }
            else if (a == Sign.Negative)
            {
                aIdx = 1;
            }
            else if (a == Sign.Pleccative)
            {
                aIdx = 2;
            }
            else
            {
                throw new ArgumentException($"Sign can not be zero or multi-valued. A: {a}");
            }

            byte bIdx;
            if (b == Sign.Positive)
            {
                bIdx = 0;
            }
            else if (b == Sign.Negative)
            {
                bIdx = 1;
            }
            else if (b == Sign.Pleccative)
            {
                bIdx = 2;
            }
            else
            {
                throw new ArgumentException($"Sign can not be zero or multi-valued. B: {b}");
            }

            return table[aIdx][bIdx];
        }

        /// <summary>
        /// <para>Similar to multiplication with 2-signed numbers</para>
        /// <para>
        /// The value is the product of a and b with conventional multiplication.
        /// The sign is the sum of the signs modulo 3 if Positive = 0, Negative = 1, Pleccative = 2. That is:
        /// </para>
        /// <list type="bullet">
        /// <item>If either sign is Positive, the resulting sign will be that of the other sign</item>
        /// <item>Negative ⊗ Negative is Pleccative</item>
        /// <item>Pleccative ⊗ Negative is Negative</item>
        /// <item>Pleccative ⊗ Pleccative is Positive</item>
        /// </list>
        /// <para>If a or b are Zero the result will be Zero</para>
        /// </summary>
        public static PleccativeInteger Fusion(PleccativeInteger a, PleccativeInteger b)
        {
            if (a.Magnitude() == 0 || b.Magnitude() == 0)
            {
                return Zero;
            }
            checked
            {
                uint product = a.Value * b.Value;
                return new PleccativeInteger(GetSignFromTable(a.Sign, b.Sign, fusionTable), product);
            }
        }


        /// <summary>
        /// <para>Similar to division with 2-signed numbers</para>
        /// The value is the quotient of a and b with conventional integer division.
        /// The sign is the difference of the signs modulo 3 if Positive = 0, Negative = 1, Pleccative = 2. 
        /// TODO: Explain this table
        ///<para>If a is Zero, result is Zero</para>
        /// <para>b must not be Zero</para>
        /// </summary>
        public static PleccativeInteger Diffusion(PleccativeInteger a, PleccativeInteger b)
        {
            if (b.Magnitude() == 0)
            {
                throw new DivideByZeroException("Cannot calculate diffusion by 0");
            }
            if (a.Magnitude() == 0)
            {
                return Zero;
            }
            checked
            {
                uint quotient = a.Value / b.Value;
                return new PleccativeInteger(GetSignFromTable(a.Sign, b.Sign, diffusionTable), quotient);
            }
        }

        public static bool EqualMagnitude(PleccativeInteger a, PleccativeInteger b)
        {
            return a.Magnitude() == b.Magnitude();
        }

        public static bool EqualSign(PleccativeInteger a, PleccativeInteger b)
        {
            return a.Sign == b.Sign;
        }

        public static bool MorePositive(PleccativeInteger a, PleccativeInteger b)
        {
            return EqualSign(a, b) && a.Magnitude() > b.Magnitude();
        }

        /// <summary>
        /// Converts a Pleccative Integer into an x,y coordinate point on a conventional cartesian plane.
        /// <para>Positive: x,y = m</para>
        /// <para>Negative: x = -m, y = m</para>
        /// <para>Pleccative: x = 0, y = -m</para>
        /// </summary>
        public static (int, int) ToCartesian(PleccativeInteger p)
        {
            if (p.Magnitude() > int.MaxValue)
            {
                throw new OverflowException("Cannot convert to cartesian, magnitude is to large for an int " + p);
            }
            int m = (int)p.Magnitude();

            int x, y;
            if (m == 0)
            {
                x = 0;
                y = 0;
            }
            else if (p.Sign == Sign.Positive)
            {
                x = m;
                y = m;
            }
            else if (p.Sign == Sign.Negative)
            {
                x = -m;
                y = m;
            }
            else if (p.Sign == Sign.Pleccative)
            {
                x = 0;
                y = -m;
            }
            else
            {
                throw new ArgumentException("Cannot convert an indeterminate to cartesian " + p);
            }

            return (x, y);
        }
    }
}