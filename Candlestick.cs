///Name: Mahek Patel
///U10206053
///

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Represents a candlestick, typically used in financial charting for stocks, forex, and other trading data.
    /// </summary>
    public class Candlestick
    {
        // Properties representing the candlestick data with getter and setter
        public decimal Open { get; set; }  // Opening price of the candlestick
        public decimal High { get; set; }  // Highest price of the candlestick
        public decimal Low { get; set; }   // Lowest price of the candlestick
        public decimal Close { get; set; } // Closing price of the candlestick
        public ulong Volume { get; set; }  // Trading volume during the candlestick period
        public DateTime Date { get; set; } // Date of the candlestick

        public bool IsValid()
        {
            return High >= Low && Volume >= 0 && Date != default;
        }


        /// <summary>
        /// Default constructor. Initializes a new instance of the Candlestick class with default values.
        /// </summary>
        public Candlestick()
        {
        }

        /// <summary>
        /// Constructor that parses a string of data to initialize the Candlestick properties.
        /// </summary>
        /// <param name="rowOfData">A single line of data, with values separated by commas, spaces, or quotes.</param>
        public Candlestick(string rowOfData)
        {
            // Define separators for splitting the input string
            char[] separators = new char[] { ',', ' ', '"' };

            // Split the input string into an array of substrings
            string[] subs = rowOfData.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            // Parse the date using a custom format "dd-MM-yyyy"
            Date = DateTime.ParseExact(subs[0], "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

            // Temporary variable for parsing decimal values
            decimal temp;

            // Parse and assign the 'open' price
            if (decimal.TryParse(subs[1], out temp)) Open = temp;

            // Parse and assign the 'high' price
            if (decimal.TryParse(subs[2], out temp)) High = temp;

            // Parse and assign the 'low' price
            if (decimal.TryParse(subs[3], out temp)) Low = temp;

            // Parse and assign the 'close' price
            if (decimal.TryParse(subs[4], out temp)) Close = temp;

            // Temporary variable for parsing unsigned long values (volume)
            ulong tempVolume;

            // Parse and assign the 'volume'
            if (ulong.TryParse(subs[5], out tempVolume)) Volume = tempVolume;
        }
    }
}
