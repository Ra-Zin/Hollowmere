using System;

namespace Hollowmere
{
    // internal = only code inside Hollowmere.Core can use it
    // static = belongs to class, don't have to write new ModelId()
    internal static class ModelId
    {
        // Takes an id and name of the parameter it came from
        // gives the id back if it passes the if condition and throws error if not passes
        public static string Require(string id, string parameterName)
        {
            // catches null, "" and " "(space only) in one check
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("An id cannot be empty", parameterName);
            }

            // returns id once everything is clean
            return id;
        }
    }
}