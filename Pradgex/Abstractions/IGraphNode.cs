using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pradgex.Abstractions
{
    // This is the base interface that defines the base functionality for all nodes of operation in a procedural generation (flow chart style) graph.
    // Where the output of which is either code (ie C#, C++, VB, F# etc) or markup (ie XAML, HTML, Razor Syntax, PHP etc).
    public interface IGraphNode
    {
        // Name of node
        string Name { get; }

        // Description of node
        string Description { get; }

        // What can this node do?
        string OperationType { get; }

        // Whether this node takes input
        bool TakesInput { get; }

        // the generative operation of this node
        Task<TResult> ExecuteAsync<TResult>();
    }
}
