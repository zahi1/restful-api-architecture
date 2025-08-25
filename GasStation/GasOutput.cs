using System;

namespace GasStation
{
    /// <summary>
    /// Represents an output request to remove mass from the gas container.
    /// </summary>
    public class GasOutput
    {
        /// <summary>
        /// The amount of mass to remove from the gas container.
        /// </summary>
        public double MassToRemove { get; private set; }

        private static readonly Random random = new Random();

        /// <summary>
        /// Initializes a new instance of GasOutput with a specified or random mass to remove.
        /// </summary>
        /// <param name="massToRemove">Optional parameter for the mass to remove. If not provided, a random value between 1 and 5 is used.</param>
        public GasOutput(double? massToRemove = null)
        {
            MassToRemove = massToRemove ?? GenerateRandomMass();
        }

        /// <summary>
        /// Generates a random mass value to remove, between 1 and 5.
        /// </summary>
        /// <returns>A randomly generated mass value.</returns>
        private static double GenerateRandomMass()
        {
            return random.Next(1, 6); // Random value between 1 and 5
        }

        
    }
}
