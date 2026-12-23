using System.Diagnostics.CodeAnalysis;

namespace Donutask.Pleccatives
{
    /// <summary>
    /// The direction of the number.
    /// Special sign for Zero.
    /// Can combine signs with the logical OR operation.
    /// </summary>
    public enum Sign : byte
    {
        Zero = 0,

        Positive = 1,
        Negative = 2,
        Pleccative = 4,

        PositiveOrNegative = Positive | Negative,
        PositiveOrPleccative = Positive | Pleccative,
        NegativeOrPleccative = Negative | Pleccative,
    }

    /// <summary>
    /// Implements 3-signed Pleccative Integers according to the Hong-Onzé-Otoor Trieuthic Numbers (HOOT) write-up.
    /// URL: https://typst.app/project/RlxytMkIIAj0PD1ARMN7Jt
    /// </summary>
    public readonly struct PleccativeInteger
    {
        public readonly Sign Sign;
        public readonly uint Value;

        public const char
        //Standard symbols
        PositiveSymbol = '+', NegativeSymbol = '-', PleccativeSymbol = '|',
        //Unorthodox combination symbols
        PositiveOrNegativeSymbol = '±', PositiveOrPleccativeSymbol = '╫', NegativeOrPleccativeSymbol = '┤',
        //Operations
        CombinationSymbol = '⊕', SeparationSymbol = '⊖', FusionSymbol = '⊗', DiffusionSymbol = '⊘';

        // Useful numbers

        /// <summary>
        /// No magnitude and no sign.
        /// </summary>
        public static readonly PleccativeInteger Zero = new(Sign.Zero, 0);
        /// <summary>
        /// Magnitude of 1 in the Positive direction.
        /// </summary>
        public static readonly PleccativeInteger PositiveOne = new(Sign.Positive, 1);
        /// <summary>
        /// Magnitude of 1 in the Negative direction.
        /// </summary>
        public static readonly PleccativeInteger NegativeOne = new(Sign.Negative, 1);
        /// <summary>
        /// Magnitude of 1 in the Pleccative direction.
        /// </summary>
        public static readonly PleccativeInteger PleccativeOne = new(Sign.Pleccative, 1);


        /// <summary>
        /// 4294967295. Same as <see cref="uint.MaxValue"/> 
        /// </summary>
        public const uint MaxValue = uint.MaxValue;

        /// <summary>
        /// 0. Same as <see cref="uint.MinValue"/> 
        /// </summary>
        public const uint MinValue = uint.MinValue;

        /// <summary>
        /// If value is 0, the sign is overridden to be Zero
        /// </summary>
        public PleccativeInteger(Sign sign, uint value)
        {
            if (value == 0)
            {
                this.Sign = Sign.Zero;
                this.Value = 0;
            }
            else
            {
                this.Sign = sign;
                this.Value = value;
            }
        }

        /// <summary>
        /// 2 signed integer to Pleccative extended integer.
        /// </summary>
        public PleccativeInteger(int value)
        {
            this.Value = (uint)Math.Abs(value);

            if (value == 0)
            {
                Sign = Sign.Zero;
            }
            else if (value < 0)
            {
                Sign = Sign.Negative;
            }
            else
            {
                Sign = Sign.Positive;
            }
        }

        /// <summary>
        /// single signed integer to positive Pleccative extended integer.
        /// </summary>
        public PleccativeInteger(uint value)
        {
            Sign = Sign.Positive;
            Value = value;
        }

        /// <summary>
        /// Formats as sign and magnitude. Positive always shows sign. Zero is unsigned.
        /// </summary>
        public override string ToString()
        {
            if (Sign == Sign.Zero)
            {
                if (Value == 0)
                {
                    return "0";
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Value of a zero signed number is not zero, its " + Value);
                }
            }
            if (Sign == Sign.Positive)
            {
                return PositiveSymbol + Value.ToString();
            }
            else if (Sign == Sign.Negative)
            {
                return NegativeSymbol + Value.ToString();
            }
            else if (Sign == Sign.Pleccative)
            {
                return PleccativeSymbol + Value.ToString();
            }
            else if (Sign == Sign.PositiveOrNegative)
            {
                return PositiveOrNegativeSymbol + Value.ToString();
            }
            else if (Sign == Sign.PositiveOrPleccative)
            {
                return PositiveOrPleccativeSymbol + Value.ToString();
            }
            else if (Sign == Sign.NegativeOrPleccative)
            {
                return NegativeOrPleccativeSymbol + Value.ToString();
            }
            else
            {
                throw new ArgumentException("Unknown sign " + Sign);
            }
        }

        /// <summary>
        /// Parses sign and integer number.
        /// Whitespace is allowed.
        /// Empty string or invalid number throws an exception.
        /// <para> Sign can be + - | </para>
        /// </summary>
        public static PleccativeInteger Parse(string? txt)
        {
            if (string.IsNullOrWhiteSpace(txt))
            {
                throw new ArgumentNullException(txt);
            }
            txt = txt.Trim();

            Sign sign;
            if (txt.StartsWith(PositiveSymbol))
            {
                txt = txt.Remove(0, 1);
                sign = Sign.Positive;
            }
            else if (txt.StartsWith(NegativeSymbol))
            {
                txt = txt.Remove(0, 1);
                sign = Sign.Negative;
            }
            else if (txt.StartsWith(PleccativeSymbol))
            {
                txt = txt.Remove(0, 1);
                sign = Sign.Pleccative;
            }
            else
            {
                // Assume unsigned is positive, but don't remove any symbol from start
                sign = Sign.Positive;
            }

            if (uint.TryParse(txt, out uint value))
            {
                return new PleccativeInteger(sign, value);
            }
            else
            {
                throw new ArgumentException(txt + " is not a valid number!");
            }
        }

        /// <summary>
        /// Absolute value without sign.
        /// </summary>
        public readonly uint Magnitude()
        {
            return Operations.Magnitude(this);
        }

        /// <summary>
        /// Not a multivalued number like the result of separation potentially being both positive or negative, etc.
        /// </summary>
        /// <returns></returns>
        public bool IsSingleSigned()
        {
            return Sign == Sign.Zero || Sign == Sign.Positive || Sign == Sign.Negative || Sign == Sign.Pleccative;
        }

        /// <summary>
        /// Equal if Sign and Magnitude are equal
        /// </summary>
        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj is PleccativeInteger n)
            {
                return Operations.EqualSign(this, n) && Operations.EqualMagnitude(this, n);
            }
            else
            {
                return false;
            }
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Sign, Value);
        }

        /// <summary>
        /// 3-signed combination using <see cref="Operations.Combination(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public PleccativeInteger Combine(PleccativeInteger b)
        {
            return Operations.Combination(this, b);
        }

        /// <summary>
        /// 3-signed separation using <see cref="Operations.Separation(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public PleccativeInteger Separate(PleccativeInteger b)
        {
            return Operations.Separation(this, b);
        }

        /// <summary>
        /// 3-signed fusion using <see cref="Operations.Fusion(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public PleccativeInteger Fuse(PleccativeInteger b)
        {
            return Operations.Fusion(this, b);
        }

        /// <summary>
        /// 3-signed diffusion using <see cref="Operations.Diffusion(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public PleccativeInteger Diffuse(PleccativeInteger b)
        {
            return Operations.Diffusion(this, b);
        }

        /// <summary>
        /// 3-signed combination using <see cref="Operations.Combination(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public static PleccativeInteger operator +(PleccativeInteger left, PleccativeInteger right) => Operations.Combination(left, right);
        /// <summary>
        /// 3-signed separation using <see cref="Operations.Separation(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public static PleccativeInteger operator -(PleccativeInteger left, PleccativeInteger right) => Operations.Separation(left, right);
        /// <summary>
        /// 3-signed fusion using <see cref="Operations.Fusion(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public static PleccativeInteger operator *(PleccativeInteger left, PleccativeInteger right) => Operations.Fusion(left, right);
        /// <summary>
        /// 3-signed diffusion using <see cref="Operations.Diffusion(PleccativeInteger, PleccativeInteger)"/>>
        /// </summary>
        public static PleccativeInteger operator /(PleccativeInteger left, PleccativeInteger right) => Operations.Separation(left, right);

        public static bool operator ==(PleccativeInteger left, PleccativeInteger right) => Operations.EqualSign(left, right) && Operations.EqualMagnitude(left, right);
        public static bool operator !=(PleccativeInteger left, PleccativeInteger right) => !(Operations.EqualSign(left, right) && Operations.EqualMagnitude(left, right));

        public static implicit operator PleccativeInteger(int i) => new(i);
        public static implicit operator PleccativeInteger(uint i) => new(i);

    }
}