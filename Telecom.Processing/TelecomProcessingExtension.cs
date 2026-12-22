using Wolverine;

namespace Telecom.Processing;

public sealed class TelecomProcessingExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        // Scans the whole Telecom.Processing assembly by convention—no per-handler registration
        options.Discovery.IncludeAssembly(typeof(TelecomProcessingExtension).Assembly);
    }
}