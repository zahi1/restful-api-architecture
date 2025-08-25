using System;
using System.Text.Json.Serialization;

namespace GasStation
{
    /// <summary>
    /// Represents an input request to add mass to the gas container.
    /// </summary>
    public class GasInput
    {
        /// <summary>
        /// The amount of mass to add to the gas container.
        /// </summary>
        public double MassToAdd { get; set; }

        /// <summary>
        /// Default constructor for deserialization.
        /// </summary>
        public GasInput() { }

        /// <summary>
        /// Initializes a new instance of GasInput with a specified mass to add.
        /// </summary>
        /// <param name="massToAdd">The mass to add.</param>
        [JsonConstructor]
        public GasInput(double massToAdd)
        {
            MassToAdd = massToAdd;
        }
    }
}
