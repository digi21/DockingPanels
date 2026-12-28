namespace Digi21.WinUI.Docking;

/// <summary>Why a window asks for attention.</summary>
public enum AttentionKind
{
    /// <summary>The attention request reports new information in the window.</summary>
    Information,

    /// <summary>
    /// The attention request reports an error. The tab and the attention peek frame's title bar use
    /// the error attention colors.
    /// </summary>
    Error,
}
