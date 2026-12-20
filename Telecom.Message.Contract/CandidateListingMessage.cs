using System.Diagnostics;

namespace Telecom.Message.Contract;

public sealed record CandidateListingMessage(
    string Source);