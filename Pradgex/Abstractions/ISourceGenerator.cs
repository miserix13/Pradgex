using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pradgex.Abstractions
{
    // Defines the process in which source gets generated and ultimately written to file.
    public interface ISourceGenerator
    {
        // What to actually generate
        string SourceName { get; }
        
        // Graph to generate from
        IGraph Graph { get; }

        // Step 1: Generate Source.
        Task GenerateAsync();

        // Step 2: Validate and verify source generated and return the result
        Task<(bool, string)> ValidateAndVerifyAsync();

        // Step 3: Format and make source look pretty if and only if the validation and verification processes complete successfully
        Task FormatAsync();

        // Step 4 (Final step): Write to file after FormatAsync completes
        Task WriteSourceAsync();
    }
}
