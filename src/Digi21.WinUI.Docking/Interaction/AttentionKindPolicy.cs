namespace Digi21.WinUI.Docking.Interaction;

// Decides what an attention request does to the request a window already has pending. A null pending
// kind means that the window has no pending attention request. Kept free of XAML so it can be tested
// on its own.
internal static class AttentionKindPolicy
{
    // The kind pending after the request: an error stays until the request ends.
    internal static AttentionKind Combine(AttentionKind? pending, AttentionKind requested)
    {
        return pending == AttentionKind.Error ? AttentionKind.Error : requested;
    }

    // Returns true when no attention request is pending or when an Information request changes to Error.
    internal static bool ShouldBypassPeekMinimumInterval(AttentionKind? pending, AttentionKind requested)
    {
        return pending is null || (pending == AttentionKind.Information && requested == AttentionKind.Error);
    }
}
