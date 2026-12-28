using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.Foundation;

namespace Digi21.WinUI.Docking.Primitives;

/// <summary>
/// The panel that slides over the workspace when an auto-hide tab is pointed at or clicked,
/// hosting the window's content together with a title bar whose pin button re-docks the group.
/// The <see cref="DockSite"/> template puts it on the overlay canvas rather than in a popup, so
/// it shares the dock site's focus scope: the focus moving in and out of it is what tells the
/// dock site whether the panel is still in use.
/// </summary>
public partial class AutoHideFlyout : Control
{
    private ToolWindow? window;
    private Storyboard? slide;
    private long slideGeneration;

    // Owned host for the shown window; survives template re-application (see ToolWindowContainer).
    private readonly Grid windowHost = new();
    private ContentPresenter? contentSlot;
    private ToolWindowTitleBar? titleBar;
    private FrameworkElement? frame;
    private AutoHideResizeGrip? resizer;

    /// <summary>Initializes a new instance of the <see cref="AutoHideFlyout"/> class.</summary>
    public AutoHideFlyout()
    {
        DefaultStyleKey = typeof(AutoHideFlyout);
        DefaultStyleResourceUri = new Uri("ms-appx:///Digi21.WinUI.Docking/Themes/Generic.xaml");
    }

    // Gets the window currently shown by the flyout, if any.
    internal ToolWindow? Window => window;

    // The dock site the flyout belongs to. The site's template puts the flyout on its own overlay
    // canvas, so this is never null once the flyout is on screen.
    internal DockSite? Site => this.FindAncestor<DockSite>();

    /// <inheritdoc />
    protected override void OnPointerEntered(PointerRoutedEventArgs e)
    {
        base.OnPointerEntered(e);

        // Bubbles from the content as well, so the pointer moving between the panel's own controls
        // keeps calling off a collapse that the crossing from the tab may have scheduled.
        this.FindAncestor<DockSite>()?.NotifyAutoHidePointerEntered();
    }

    /// <inheritdoc />
    protected override void OnPointerExited(PointerRoutedEventArgs e)
    {
        base.OnPointerExited(e);
        this.FindAncestor<DockSite>()?.NotifyAutoHidePointerExited();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (contentSlot is not null)
        {
            contentSlot.Content = null;
        }

        contentSlot = GetTemplateChild("PART_ContentHost") as ContentPresenter;
        if (contentSlot is not null)
        {
            contentSlot.Content = windowHost;
        }

        titleBar = GetTemplateChild("PART_TitleBar") as ToolWindowTitleBar;
        frame = GetTemplateChild("PART_Frame") as FrameworkElement;
        resizer = GetTemplateChild("PART_Resizer") as AutoHideResizeGrip;
    }

    // Puts the resize grip on the side the panel comes out of, and keeps the panel's own frame off
    // it: the grip is a strip of the flyout rather than something laid over the content, so a
    // control at the panel's edge stays clickable.
    //
    // Called by the dock site every time it places the flyout, which is also every time the area
    // under it changes size, so it is written to be worth calling twice.
    internal void SetEdge(DockSide edge)
    {
        if (resizer is null)
        {
            return;
        }

        resizer.Edge = edge;

        var thickness = SplitContainer.SplitterThickness;

        resizer.Width = edge is DockSide.Left or DockSide.Right ? thickness : double.NaN;
        resizer.Height = edge is DockSide.Top or DockSide.Bottom ? thickness : double.NaN;
        resizer.HorizontalAlignment = edge switch
        {
            DockSide.Left => HorizontalAlignment.Right,
            DockSide.Right => HorizontalAlignment.Left,
            _ => HorizontalAlignment.Stretch,
        };
        resizer.VerticalAlignment = edge switch
        {
            DockSide.Top => VerticalAlignment.Bottom,
            DockSide.Bottom => VerticalAlignment.Top,
            _ => VerticalAlignment.Stretch,
        };

        if (frame is not null)
        {
            frame.Margin = edge switch
            {
                DockSide.Left => new Thickness(0, 0, thickness, 0),
                DockSide.Right => new Thickness(thickness, 0, 0, 0),
                DockSide.Top => new Thickness(0, 0, 0, thickness),
                _ => new Thickness(0, thickness, 0, 0),
            };
        }
    }

    // The grip has been taken hold of. The dock site settles the panel first: a drag is not
    // something a preview may be dismissed in the middle of.
    internal void BeginResize()
    {
        Site?.NotifyAutoHideResizeStarted();
    }

    // Called for every frame of the drag with the size the pointer is asking for. How much of it
    // the layout can give is the dock site's to decide.
    internal void Resize(double size)
    {
        Site?.ResizeAutoHideFlyout(size);
    }

    // The grip has been let go.
    internal void EndResize()
    {
        Site?.NotifyAutoHideResizeCompleted();
    }

    // Tells a peek flyout, which hosts no window, which panel it is peeking for.
    internal void SetPeekingWindow(DockingWindow? peekingWindow)
    {
        if (titleBar is not null)
        {
            titleBar.PeekingWindow = peekingWindow;
        }
    }

    // Shows the given auto-hidden window. The dock site sizes and places the flyout, and does it
    // again whenever the area it slides over changes size.
    internal void Show(ToolWindow newWindow)
    {
        ApplyTemplate();
        Release();

        window = newWindow;
        window.Visibility = Visibility.Visible;
        windowHost.Children.Add(window);

        if (titleBar is not null)
        {
            titleBar.Window = window;
        }
    }

    // Slides the panel out from its edge, the way it does in Visual Studio, over the given
    // duration.
    //
    // What moves is the template root and not the flyout: the flyout stays where the dock site put
    // it and clips to its own bounds, so the panel appears to come out from under the edge instead
    // of sweeping across the window and over whatever else the application draws around the dock
    // site. Restoring the clip afterwards matters — a panel wider than its own bounds does not
    // exist, but a shadow or a focus ring drawn outside them does.
    //
    // A transform and not Width: the window inside is a live panel, and animating its size would
    // re-measure and re-arrange the application's content on every frame. A render transform is
    // composited and touches no layout, so the content is laid out once, at its final size, and is
    // in the automation tree from the first frame rather than at the end of the animation.
    internal void SlideIn(DockSide edge, TimeSpan duration)
    {
        Slide(edge, duration, arriving: true, onCompleted: null);
    }

    // Slides the panel back into its edge and calls onCompleted once it is out of sight, which is
    // where the caller puts the window away for real.
    //
    // Returns false when there is nothing to animate, and then the callback is not called either:
    // the caller does its own work at once, which is the same thing it does when the animation is
    // turned off. The callback of a slide that is cancelled — see CancelSlide — never runs at all,
    // since cancelling means something else has taken over the flyout.
    internal bool SlideOut(DockSide edge, TimeSpan duration, Action onCompleted)
    {
        return Slide(edge, duration, arriving: false, onCompleted);
    }

    // Stops a slide in progress and puts the panel back at rest where it belongs, unclipped and
    // untransformed. Anything that needs the flyout right now calls this first: the slide is
    // abandoned where it is rather than played out, and its callback is dropped.
    internal void CancelSlide()
    {
        slideGeneration++;
        slide?.Stop();
        slide = null;

        if (GetTemplateRoot() is FrameworkElement root)
        {
            root.RenderTransform = null;
        }

        Clip = null;
    }

    private bool Slide(DockSide edge, TimeSpan duration, bool arriving, Action? onCompleted)
    {
        CancelSlide();

        if (GetTemplateRoot() is not FrameworkElement root)
        {
            return false;
        }

        var vertical = edge is DockSide.Top or DockSide.Bottom;
        var distance = vertical ? Height : Width;
        if (!double.IsFinite(distance) || distance <= 0)
        {
            // Nothing to slide across: the dock site sizes the flyout before showing it, so this is
            // a flyout that is not on screen at all.
            return false;
        }

        var offset = edge is DockSide.Left or DockSide.Top ? -distance : distance;
        var (from, to) = arriving ? (offset, 0.0) : (0.0, offset);

        var transform = new TranslateTransform();
        root.RenderTransform = transform;
        Clip = new RectangleGeometry { Rect = new Rect(0, 0, Width, Height) };

        var animation = new DoubleAnimationUsingKeyFrames();
        animation.KeyFrames.Add(new DiscreteDoubleKeyFrame { KeyTime = TimeSpan.Zero, Value = from });
        animation.KeyFrames.Add(new SplineDoubleKeyFrame
        {
            KeyTime = duration,
            Value = to,

            // The curves Fluent uses: something arriving is quick to start and settles at the end,
            // something leaving does the opposite. Taken from the system rather than invented, so
            // the panel moves like the rest of the shell.
            KeySpline = arriving
                ? new KeySpline { ControlPoint1 = new Point(0.1, 0.9), ControlPoint2 = new Point(0.2, 1.0) }
                : new KeySpline { ControlPoint1 = new Point(0.7, 0.0), ControlPoint2 = new Point(1.0, 0.5) },
        });

        return Run(transform, vertical, animation, onCompleted);
    }

    // Brings the panel's frame a short way out of its edge and back, count times over, the way an
    // icon bounces in a dock: quick to leave the edge and slowing as it reaches the top, then
    // gathering speed on the way back. Used by the dock site on a flyout of its own that hosts no
    // window, so the panel that asked for attention never leaves its place in the tree — moving it
    // into a flyout would raise Relocated, which tells content with a life cycle of its own to tear
    // itself down and set itself up again, for a gesture that shows none of that content.
    //
    // The flyout is sized and placed as the real panel would be, and clips to its own bounds as it
    // does when it slides, so what comes out is the inner edge of the panel. onCompleted runs once
    // the frame is back out of sight, unless the peek is cancelled first; nothing to animate returns
    // false and calls nothing, as SlideOut does.
    internal bool Peek(DockSide edge, double distance, TimeSpan cycle, int count, Action onCompleted)
    {
        CancelSlide();

        if (GetTemplateRoot() is not FrameworkElement root || count <= 0 || cycle <= TimeSpan.Zero)
        {
            return false;
        }

        var vertical = edge is DockSide.Top or DockSide.Bottom;
        var size = vertical ? Height : Width;
        if (!double.IsFinite(size) || size <= 0 || !double.IsFinite(distance) || distance <= 0)
        {
            return false;
        }

        var sign = edge is DockSide.Left or DockSide.Top ? -1 : 1;
        var hidden = sign * size;
        var peak = sign * (size - Math.Min(distance, size));

        // Set before the storyboard starts, or the first frame shows the whole panel at rest.
        var transform = vertical ? new TranslateTransform { Y = hidden } : new TranslateTransform { X = hidden };
        root.RenderTransform = transform;
        Clip = new RectangleGeometry { Rect = new Rect(0, 0, Width, Height) };

        var outward = TimeSpan.FromTicks(cycle.Ticks * 2 / 5);
        var animation = new DoubleAnimationUsingKeyFrames { RepeatBehavior = new RepeatBehavior(count) };
        animation.KeyFrames.Add(new DiscreteDoubleKeyFrame { KeyTime = TimeSpan.Zero, Value = hidden });
        animation.KeyFrames.Add(new SplineDoubleKeyFrame
        {
            KeyTime = outward,
            Value = peak,
            KeySpline = new KeySpline { ControlPoint1 = new Point(0.1, 0.9), ControlPoint2 = new Point(0.2, 1.0) },
        });
        animation.KeyFrames.Add(new SplineDoubleKeyFrame
        {
            KeyTime = cycle,
            Value = hidden,
            KeySpline = new KeySpline { ControlPoint1 = new Point(0.7, 0.0), ControlPoint2 = new Point(1.0, 0.5) },
        });

        return Run(transform, vertical, animation, onCompleted);
    }

    private bool Run(TranslateTransform transform, bool vertical, Timeline animation, Action? onCompleted)
    {
        Storyboard.SetTarget(animation, transform);
        Storyboard.SetTargetProperty(animation, vertical ? "Y" : "X");

        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);

        // The generation is what tells a natural end from a stale one: a stopped storyboard is not
        // guaranteed to stay quiet, and a callback that ran after something else had taken the
        // flyout over would put away a panel that is on screen again.
        var generation = slideGeneration;
        storyboard.Completed += (_, _) =>
        {
            if (generation != slideGeneration)
            {
                return;
            }

            CancelSlide();
            onCompleted?.Invoke();
        };

        slide = storyboard;
        storyboard.Begin();
        return true;
    }

    private UIElement? GetTemplateRoot()
    {
        return VisualTreeHelper.GetChildrenCount(this) > 0 ? VisualTreeHelper.GetChild(this, 0) as UIElement : null;
    }

    // Releases the hosted window so it can be re-docked or shown elsewhere.
    internal void Release()
    {
        CancelSlide();

        if (window is not null)
        {
            windowHost.Children.Remove(window);
            if (titleBar is not null)
            {
                titleBar.Window = null;
            }

            window = null;
        }
    }
}
