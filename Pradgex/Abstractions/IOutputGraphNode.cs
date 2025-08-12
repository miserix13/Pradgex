using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pradgex.Abstractions
{
    // This defines graph output(s)
    public interface IOutputGraphNode
    {
        // Name of Output
        string OutputName { get; }

        // Type of output
        OutputType Type { get; }

        // Determines what actually gets written to file
        string OutputSourceTypeName { get; set; }
    }
}
