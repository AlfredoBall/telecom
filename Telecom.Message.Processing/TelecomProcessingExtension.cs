using Wolverine;

namespace Telecom.Message.Processing;

public sealed class TelecomProcessingExtension : IWolverineExtension
{
    public void Configure(WolverineOptions options)
    {
        // Scans the whole Telecom.Message.Processing assembly by convention—no per-handler registration
        options.Discovery.IncludeAssembly(typeof(TelecomProcessingExtension).Assembly);
    }
}