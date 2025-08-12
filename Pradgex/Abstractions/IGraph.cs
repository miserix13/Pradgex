using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pradgex.Abstractions
{
    // This interface defines the graph itself in which nodes live.
    public interface IGraph
    {
        // Name of the graph
        string Name { get; }

        // Graph's description if any
        string Description { get; set; }

        // The nodes inside the graph
        IList<IGraphNode> Nodes { get; }

        // input parameters if any
        IList<IGraphInputParameter> InputParameters { get; set; }

        // Type(s) of output to generate. Every graph requires a minimum of one output
        IList<IOutputGraphNode> OutputNodes { get; }
    }
}
