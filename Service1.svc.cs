using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace SortService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.


    public class Service1 : IService1
    {
        // Method to sort a string of numbers separated by commas
        public string sort(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return "Input string is empty.";
            }

            try
            {
                // Split the input string into an array of number strings
                string[] numberStrings = s.Split(',');

                // Convert the string array to a list of doubles
                List<double> numbers = new List<double>();
                foreach (var numStr in numberStrings)
                {
                    if (double.TryParse(numStr.Trim(), out double number))
                    {
                        numbers.Add(number);
                    }
                    else
                    {
                        // Handle invalid numbers
                        return $"Invalid number format: '{numStr.Trim()}'";
                    }
                }

                // Sort the list of numbers
                numbers.Sort();

                // Convert the sorted numbers back to a comma-separated string
                string sortedString = string.Join(", ", numbers);

                return sortedString;
            }
            catch (Exception ex)
            {
                // Handle exceptions
                return $"Error: {ex.Message}";
            }
        }
    }

}
