using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pradgex.Abstractions
{
    // This interface defines the properties of input parameters for graphs
    public interface IGraphInputParameter
    {
        // Name of input parameter
        string ParameterName { get; }

        // Type of input parameter
        string ParameterType { get; }

        // Value of input parameter
        string Value { get; set; }
    }
}
