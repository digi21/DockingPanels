![Digi21.WinUI.Docking](https://raw.githubusercontent.com/Digi21/DockingPanels/main/icon.png)

# Digi21.WinUI.Docking

[![CI](https://github.com/Digi21/DockingPanels/actions/workflows/ci.yml/badge.svg)](https://github.com/Digi21/DockingPanels/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Digi21.WinUI.Docking.svg)](https://www.nuget.org/packages/Digi21.WinUI.Docking)
[![NuGet downloads](https://img.shields.io/nuget/dt/Digi21.WinUI.Docking.svg)](https://www.nuget.org/packages/Digi21.WinUI.Docking)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/Digi21/DockingPanels/blob/main/LICENSE)

Docking panels for WinUI 3 applications: dockable tool windows with splitters and tabs, a tabbed
MDI document area, Visual Studio-style drag-and-drop dock guides, floating windows, auto-hide, and
layout serialization.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="https://raw.githubusercontent.com/Digi21/DockingPanels/main/assets/gallery-dark.png" />
  <img src="https://raw.githubusercontent.com/Digi21/DockingPanels/main/assets/gallery.png" width="820" alt="The DockingGallery sample: tool windows docked around a tabbed document area, with a pinned document tab at the head of the strip and a provisional one in italics at its end, tool windows sharing panes as tabs, splitters between the panes, and pin and close buttons on every title bar" />
</picture>

## Features

- `DockSite` root control hosting a declarative docking layout.
- `ToolWindow` panels dockable to any side of the document area or of each other, by code or by dragging.
- Proportional resizing with splitters (`SplitContainer` + `DockSite.RelativeSize`).
- Multiple tool windows in one container become tabs; switching tabs preserves control state.
- Tabbed MDI document area (`DocumentHost`): documents open as tabs, split into as many tab
  groups as needed, are reordered by dragging their tabs, and can be floated out.
- Pinned document tabs, as in Visual Studio: they keep their own block at the head of the strip,
  stay in view when it overflows, and survive a mass close.
- A provisional (preview) document tab, as in Visual Studio: one at a time at the end of the strip,
  in italics, replaced by the next preview until something promotes it.
- Drag & drop re-docking with Visual Studio-style dock guides and drop previews.
- Floating tool windows in real top-level windows, across monitors.
- Docking *inside* a floating window: it takes drops with its own dock guides and holds a
  layout of split panes and tabs, like a small dock site.
- Auto-hide (unpin) tool windows to the dock site edges, with a flyout that slides out from the
  edge, by the whole tab group as the user's pin button does, or one panel at a time from the
  application.
- Save and restore the docking layout as XML (`DockSiteLayoutSerializer`), including the document
  area, auto-hidden groups, floating window positions and their inner layout.
- Cancelable close, activation tracking, and layout-change events on `DockSite`.
- A `Relocated` event on every element that carries application content, for hosting a
  `SwapChainPanel`, a `WebView2` or anything else with a life cycle of its own.
- `IsContentVisible` and `ContentVisibilityChanged` on every window, for stopping what costs
  something to keep running while nobody is looking at it.
- Light, dark, and high-contrast aware out of the box (built on WinUI theme resources), and
  recolorable through the library's own brush keys.
- Every tab reachable by UI Automation: tabs report themselves as tab items with the invoke and
  selection-item patterns, and their pane as the selection container, so a screen reader or an
  automated test can bring a window to the front by name instead of by screen coordinate.

## Requirements

- Windows App SDK 1.8 or later.
- .NET 8 or later.
- Windows 10 version 1809 (build 17763) or later.

## Installation

```
dotnet add package Digi21.WinUI.Docking
```

## Quickstart

```xml
<Window
    x:Class="MyApp.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:docking="using:Digi21.WinUI.Docking">

  <docking:DockSite x:Name="DockSite">
    <docking:SplitContainer Orientation="Horizontal">

      <docking:ToolWindowContainer docking:DockSite.RelativeSize="0.25">
        <docking:ToolWindow Title="Solution Explorer" SerializationId="solutionExplorer">
          <TreeView />
        </docking:ToolWindow>
        <docking:ToolWindow Title="Class View" SerializationId="classView">
          <ListView />
        </docking:ToolWindow>
      </docking:ToolWindowContainer>

      <docking:SplitContainer docking:DockSite.RelativeSize="0.75" Orientation="Vertical">

        <docking:DocumentHost docking:DockSite.RelativeSize="0.7">
          <docking:DocumentContainer>
            <docking:DocumentWindow Title="README.md" SerializationId="readme">
              <TextBox AcceptsReturn="True" />
            </docking:DocumentWindow>
          </docking:DocumentContainer>
        </docking:DocumentHost>

        <docking:ToolWindowContainer docking:DockSite.RelativeSize="0.3">
          <docking:ToolWindow Title="Output" SerializationId="output">
            <TextBlock Text="Build succeeded." />
          </docking:ToolWindow>
        </docking:ToolWindowContainer>
      </docking:SplitContainer>

    </docking:SplitContainer>
  </docking:DockSite>

</Window>
```

Windows in the same `ToolWindowContainer` become tabs. Users can re-dock any window by
dragging its tab or title bar: dock guides appear over the hovered target (dock to any side,
or drop on the center guide to attach as a tab) and at the edges of the whole dock site.

### Documents (tabbed MDI)

`DocumentHost` is the central area documents live in, the equivalent of the editor area of Visual
Studio: tool windows dock around it and never inside it, and documents never dock outside it.
It holds a layout tree of `DocumentContainer` tab groups, so dropping a document on the side
guide of a group splits the area into a new tab group, and dragging a tab along a tab strip
reorders it or moves it to another group. A document dropped away from every guide floats into
its own window, and can be dragged back — the empty area takes drops too, so the last document
can always be brought home.

```csharp
dockSite.OpenDocument(document);            // open in the active tab group
dockSite.DocumentHost?.OpenDocument(document);   // same, on a specific area

document.Float();                           // pull it out into its own window
document.Dock();                            // send it back where it came from
document.Close();                           // cancelable via DockSite.WindowClosing

var active = dockSite.ActiveDocument;       // last activated document
var open = dockSite.DocumentHost?.Documents;     // documents across all tab groups
```

#### Pinned tabs

A document whose `IsPinned` is set keeps its tab at the head of its group, in a block of its own
with its own order, outside the part of the strip that scrolls: pinning a tab is how the user keeps
it in reach while opening any number of others. Dragging never crosses the two blocks, so pinning
stays an explicit gesture — the tab's pin button, or its context menu.

```csharp
document.Pin();                             // or document.IsPinned = true, in XAML or a binding
document.Unpin();

// What a "Close All Tabs" command calls. Pinned documents survive every scope but All.
dockSite.DocumentHost?.CloseDocuments(DocumentCloseScope.AllButPinned);
```

Right-clicking a tab shows the pin and close commands. `DockSite.DocumentTabContextMenuOpening`
hands the application that list of entries before the menu opens, to add its own commands, reorder
them, or empty it and put its own menu there.

> `IsPinned` is a document's tab, not a tool window's pin button: that one auto-hides the panel and
> is `CanAutoHide` / `AutoHide()` / `Dock()`. Visual Studio draws both with a pushpin; the library
> keeps the two apart everywhere, theme keys included.

#### The provisional (preview) tab

A document opened in preview takes the tab at the **end** of the strip, in italics, one per group:
opening another in preview replaces it instead of leaving a tab behind, which is what makes browsing
through files with single clicks bearable. It is promoted to an ordinary tab — moving left with the
rest — by double-clicking it, dragging it, pinning it, or "keep open" in its context menu.

```csharp
dockSite.OpenDocument(document, provisional: true);   // replaces the one being previewed
dockSite.OpenDocument(document);                      // an ordinary tab, and promotes it if it was the preview

document.KeepOpen();                                  // or document.IsProvisional = false
```

Which documents open in preview is the application's decision, exactly as in Visual Studio, where it
is a single click in Solution Explorer, Go To Definition, a search result or the debugger.

**Editing the document is the one promotion gesture the library cannot own**: the content is yours,
so nothing in the library can tell an edit from a keystroke a read-only viewer handles itself. Call
`KeepOpen()` when your document becomes dirty — one line where you already track that:

```csharp
editor.TextChanged += (_, _) => document.KeepOpen();
```

The document being replaced is closed through the usual path, so `CanClose` and a canceled
`DockSite.WindowClosing` hold: a document that refuses to close is promoted instead, and the group
is left with one provisional tab either way.

An application without documents can use `Workspace` instead: a plain content area that tool
windows dock around. Both can appear in the same layout.

### Floating windows

A window is torn off as soon as the drag leaves its tab strip: it floats out there and then, and
the rest of the drag moves that real window, so what follows the cursor is the window itself with
its live content rather than a placeholder. Releasing it over a dock guide docks it again;
releasing it anywhere else leaves it floating, on any monitor. Floating windows are owned by the
application window, so they stay above it, stay out of the taskbar, and close with it. Dragging
their caption back over the dock site shows the same dock guides as any other drag, and
double-clicking a title bar floats a docked window and docks a floating one back where it came
from. Windows with `CanFloat="False"` cannot be torn off, so they are dragged with a small ghost
and can only be dropped on a dock guide.

A floating window is a docking surface of its own: dragging a window over it shows the same dock
guides, so the drop can split it into panes or attach the window as a tab of one of them. With a
single tool pane, the pane's title bar is the window's caption; once it holds several panes (or a
document group, which has no title bar), the window gets a caption of its own, which drags and
docks the whole group as before, while each pane's title bar drags only that pane.

```csharp
outputWindow.Float();                   // float it near the dock site
dockSite.FloatWindow(outputWindow);     // same, from the dock site
dockSite.FloatWindow(outputWindow, new RectInt32(2200, 300, 480, 640));  // explicit screen bounds

outputWindow.Dock();                    // back to the position it was floated from
```

**If your application ever closes its window from code** — a File > Exit command, a confirmation
dialog that decides to quit — close the floating windows first:

```csharp
Closed += (_, _) => DockSite.CloseFloatingWindows();
```

They are owned windows, and letting them be destroyed alongside their owner tears down their XAML
islands during the owner's own teardown, which ends the process with `0xC000027B` and no managed
exception. The dock site handles the close the *user* asks for by itself; the one the application
asks for raises no event a control can reach in time, so this one line is yours. It costs nothing
when there is no floating window open.

### Auto-hide

```csharp
outputWindow.AutoHide();                          // collapse the whole pane to its nearest edge
outputWindow.AutoHide(AutoHideScope.Window);      // collapse only this panel, leave its tab group docked
outputWindow.Dock();                              // pin it back where it was
```

`AutoHideScope.Window` is the programmatic way to unpin a single panel out of a shared tab group:
the panels it shares the group with stay docked, and pinning it back returns it to that group as a
tab, where the user left it. Only that window's own `CanAutoHide` is consulted, since nothing is
being decided for its neighbours. Unpinning from the title bar stays a whole-group gesture — a user
who dragged panels into one group means them to travel together — so this is for the application
that hides a panel of its own accord, when the mode it belongs to ends.

Unpinned windows become tabs on the dock site edge. Pointing at a tab slides its window over the
layout as a preview, which is not activated and slides back when the pointer leaves; clicking the
tab opens it for real, and then it stays until the focus goes somewhere else. A click that takes no
focus with it — empty chrome, a splitter, a control that refuses focus — leaves a panel being typed
into where it is. The tab is a switch: clicking the tab of a panel that is out puts it away again,
without having to find somewhere else to click.

```xml
<docking:DockSite AutoHideOpenTrigger="Click">
```

The panel slides out from its edge as it appears, and back into it when it is put away — the second
half is what tells the user where the panel went. `DockSite.IsAutoHideAnimated="False"` turns both
off, and the `DockingAutoHideSlideMilliseconds` theme resource changes their length; a user who has
turned animation effects off in Windows — in Settings, or through battery saver, or over a remote
session — gets panels that appear at once whatever the application asked for. The slide is a render
transform over content that is already laid out at its final size, so it costs no layout passes and
the panel is on screen and in the automation tree from the first frame, not at the end. Only the
user's own dismissal waits for the animation: anything that needs the window back at once — a layout
being loaded, a window being closed or re-docked, `Dock()`, another panel coming out — takes it
immediately, and a panel claimed again on its way out simply stays.

`AutoHideOpenTrigger` decides whether pointing is enough. `Pointer`, the default, is the preview
above; `Click` means only a click opens a panel, so a pointer crossing the edge on its way somewhere
else leaves the layout alone — worth having when the edges are near controls the user reaches for
often, or for users who would rather nothing moved until they asked. It governs the pointer and
nothing else: clicking a tab, `Activate()` from code, and a UI Automation client selecting the tab
open the panel either way. A panel opened by clicking was asked for, so `AutoHideCloseDelay` has
nothing to cushion under `Click`.

```xml
<docking:DockSite AutoHideCloseDelay="0:0:0.35">
```

`AutoHideCloseDelay` is the cushion between the pointer leaving a preview and the panel sliding
back, for the pointer that crosses outside the panel on its way to a control near the edge.
Returning within it keeps the panel open. It has no effect on a panel opened by clicking, which the
pointer does not dismiss at all.

`AutoHideOpenDelay` is the same cushion on the way in: how long the pointer has to rest on a tab
before its panel slides out as a preview. A pointer that only crosses the tab opens nothing, which
keeps the previews without going as far as `Click`. It is zero by default, so the panel comes out as
soon as the pointer reaches its tab. Once a panel is out, pointing at another tab swaps it at once,
as a menu bar does, and a click never waits.

```xml
<docking:DockSite AutoHideOpenDelay="0:0:0.4">
```
An open panel is resized by dragging its inner edge, the way a docked pane is resized by its
splitter, and it stays auto-hidden while it happens: the panel opened for one quick look at
something too wide for it can be widened without being pinned back into the layout. Reaching for
the edge settles the panel the way clicking inside it does, so a preview being resized is not
dismissed halfway through the drag. The new size belongs to the group of tabs and not to that
visit — the panel opens at it next time, and it is written to the layout file — and it is kept
between the size of a docked pane and four fifths of the area the panel slides over, so a layout
saved on a wide screen cannot cover a narrow one. `LayoutChanged` reports it once per drag, as
`AutoHidePanelResized`, rather than once per frame.

Set `CanAutoHide="False"` (or `CanFloat="False"`) on a tool window to hide the affordance and block
the operation. `CanAutoHide` covers the whole tab group: a group holding one window that must stay
docked shows no pin button at all, rather than one that does nothing. The flag is saved with the
layout, so an application can settle from its layout file which panels stay docked instead of
depending on the user leaving the pin alone.

An application that sets up its initial layout from the dock site's `Loaded` can call these
straight from there, as many times as it likes: a window whose own `Loaded` has not run yet is not
attached to its dock site at that moment, and the operation waits for it instead of being dropped.

That wait is worth knowing about when the same code goes on to capture the layout. `AutoHide()`,
`Float()` and `Dock()` are deferred, not queued behind the save: a `SaveToString` on the next line
describes the arrangement the calls were about to change, not the one they produce. Capture it from
the window's own `Loaded`, or from a low-priority dispatcher callback:

```csharp
DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () => defaultLayout = serializer.SaveToString(DockSite));
```

### Content with a life cycle of its own

Every docking operation — docking, auto-hiding, floating, loading a layout — rebuilds part of the
XAML tree, and the elements that survive it are moved rather than recreated. WinUI announces those
moves through `Loaded` and `Unloaded`, but it raises them in that order, so the *last* event an
application sees for an element that never left the tree is `Unloaded`. Content that stops itself
there — a render loop, a media player, a swap chain — stops for good, with nothing to show for it.

`Workspace`, `DocumentHost`, `ToolWindow` and `DocumentWindow` therefore raise `Relocated` once
the tree has settled, after the whole batch of `Loaded` and `Unloaded` events, and only for
elements that are still part of a layout:

```csharp
viewerWorkspace.Relocated += (_, _) => RestartRenderLoop();
```

Reloading a layout that has not changed moves nothing, and raises nothing.

#### Knowing when nobody is looking

Being open is not the same as being on screen. A docked window that shares a pane with others is
collapsed whenever its tab is not the selected one, and an auto-hidden window whenever its flyout
is in. Neither takes the content out of the tree, so neither shows up as `Unloaded`, and
`Relocated` answers a different question: it says the window moved, not whether it can be seen.

`IsContentVisible` answers that one, and `ContentVisibilityChanged` announces when it turns over,
which is where content that costs something to keep running while nobody is looking — a video
feed, a render loop, a subscription to a stream someone else has to produce — should start and
stop:

```csharp
cameraWindow.ContentVisibilityChanged += (sender, _) =>
{
    if (((DockingWindow)sender).IsContentVisible)
    {
        feed.Resume();
    }
    else
    {
        feed.Suspend();
    }
};
```

A floating window follows the same rule as a docked one: it can hold a pane of several tabs, and
only the selected one is on screen.

#### Asking for attention

A panel written to while nobody is looking — a log, a list of search results — should not open
itself over whatever the user is doing, but it should say there is something new. `RequestAttention`
lights the window's tab instead — in its pane, on its auto-hide edge, in a floating window, or in
the document strip — and the tab pulses until the content is shown, then goes back to normal by
itself.

```csharp
outputLog.Append(line);
outputWindow.RequestAttention();   // does nothing if the panel is already on screen
```

It returns `false` when there is nothing to point at: the content is already on screen, or the
window is closed and has no tab. A closed window stays closed. `IsAttentionRequested` says whether a
tab is lit right now, and `ClearAttentionRequest` takes the request back. Call it on the UI thread:
a log written from a background thread asks through the window's `DispatcherQueue`.

An auto-hidden panel's flyout has to stay out for half a second before its request counts as
answered, so a pointer crossing the edge on its way elsewhere does not wipe the cues it passes over.

An auto-hidden panel also peeks: its frame comes a short way out of its edge and goes back, twice,
like an icon bouncing in a dock, and then the tab carries on pulsing. Only the empty frame moves —
the window stays where it is, so the peek raises no `Relocated`, takes no focus and changes nothing
in the layout — and pointing at the tab or clicking it while the panel peeks opens the panel as
usual. A log that asks on every line peeks once; while its tab stays lit, it peeks again only after
`AttentionPeekMinimumInterval`. Four properties of the dock site shape it:

```xml
<docking:DockSite AttentionPeekCount="2"
                  AttentionPeekDistance="40"
                  AttentionPeekDuration="0:0:0.5"
                  AttentionPeekMinimumInterval="0:0:10">
```

`AttentionPeekCount="0"` turns it off. There is no peek, only the tab's cue, when Windows has
animation effects turned off, when another panel is out at the same edge, while the user drags a
window or resizes a pane, and for windows that are not auto-hidden.

The pulse stops, leaving the tab lit, when Windows has animation effects turned off, and a high
contrast theme draws the cue as an outline in the system highlight color instead. The color is the
theme key `DockingTabAttentionBackgroundBrush`. A screen reader learns about it through the tab's
UI Automation item status, `DockingAttentionStatusText`, since the highlight alone says nothing
to it.

Call `RequestAttention(AttentionKind.Error)` to report an error in a window whose content is not
visible:

```csharp
outputLog.Append(error);
outputWindow.RequestAttention(AttentionKind.Error);
```

The tab is drawn in the error color (`DockingTabErrorAttentionBackgroundBrush`) and its item status
is `DockingErrorAttentionStatusText`. While an auto-hidden panel has an error pending, the frame it
peeks out with shows the window's title on a red title bar; the panel you open from the tab uses the
normal title bar colors. The library clears the window's attention request after the auto-hide
flyout remains visible for half a second. Where the title bar falls outside the part that peeks out,
as at the top edge, only the tab turns red.

`RequestedAttentionKind` returns the pending kind. An error stays until the request ends: a later
`RequestAttention()` does not change the pending kind from Error to Information. An auto-hidden panel
whose pending kind changes from Information to Error peeks again without waiting for
`AttentionPeekMinimumInterval`. If the change arrives during a peek, the title bar displayed during
the current peek turns red without restarting the peek. Further errors wait for the interval as any
other request does. Panels at the same edge peek one at a time. An error that is eligible to start a
peek while another panel is peeking is queued until the preceding peeks complete, and its peek starts
if the error remains pending and the queue has not been cancelled: pointing at a tab of that edge or
opening a panel there cancels it. A queued peek whose turn comes during a drag or a resize is
discarded. If the requesting panel has no error pending, an Information request received during another
panel's peek only lights its tab. An error uses `AttentionPulsing` or `AttentionSteady` when the custom tab
template lacks `ErrorAttentionPulsing` and `ErrorAttentionSteady`.

In high contrast an error is the same outline as any other request: the item status is what tells
the two apart there.

#### Hosting a SwapChainPanel

This one is worth spelling out, because the symptom is a frozen last frame that looks like a hang.
Moving a `SwapChainPanel` in the XAML tree gives it a **new composition visual**, and the swap
chain stays attached to the old one, so nothing it renders reaches the screen any more. This is
WinUI's behavior, not the library's, and it applies to any host: the panel has to be told about
its new visual by calling `ISwapChainPanelNative::SetSwapChain` again.

```csharp
viewerWorkspace.Relocated += (_, _) =>
{
    // The panel has a new composition visual: bind the swap chain to it again.
    var native = swapChainPanel.As<ISwapChainPanelNative>();
    native.SetSwapChain(IntPtr.Zero);      // release the binding to the old visual
    native.SetSwapChain(swapChain);
};
```

`WebView2`, `MediaPlayerElement` and Win2D's `CanvasControl` hold comparable resources; hang their
recovery off the same event.

### Programmatic docking

```csharp
// Dock to an edge of the whole dock site (also reopens closed windows).
dockSite.DockToolWindow(outputWindow, DockSide.Bottom);

// Dock beside another window's container.
dockSite.DockToolWindow(outputWindow, solutionExplorer, DockSide.Right);

// Attach as a tab next to another window.
dockSite.AttachToolWindow(outputWindow, solutionExplorer);

outputWindow.Activate();
outputWindow.Close();   // cancelable via DockSite.WindowClosing
```

### Saving and restoring the layout

Give every tool window and document a stable `SerializationId`, then:

```csharp
var serializer = new DockSiteLayoutSerializer();

string xml = serializer.SaveToString(dockSite);   // or SaveToFile / SaveToStream

serializer.ToolWindowResolving += (_, e) =>
{
    // Optional: create windows on demand for ids that are not registered yet.
    e.ToolWindow = CreateToolWindow(e.Id);
};
serializer.DocumentResolving += (_, e) =>
{
    // Documents opened at runtime are recreated the same way.
    e.Document = OpenDocument(e.Id);
};
serializer.LoadFromString(dockSite, xml);         // or LoadFromFile / LoadFromStream
```

Restoring the saved layout from the dock site's `Loaded` works, which is where an application
usually has one to restore into. Every element the load moves raises `Relocated` once the tree has
settled — see below — so content with a life cycle of its own comes back with it.

Only the structure is saved (splits, proportions, tab order, selection, the document tab groups
with which of their tabs are pinned and which one is provisional, auto-hidden groups, the screen bounds of floating windows
together with the layout inside them, and `CanAutoHide` for the windows that forbid it). Window instances and their content are matched by id and reused, so control state survives
a reload. Floating windows are restored on a monitor that exists, so a layout saved with two
monitors still loads on one. Layouts written by earlier versions are still read.

A load rebuilds the layout out of the elements it is already made of, so reloading a layout that
has not changed moves nothing at all.

What happens to windows that are open but absent from the loaded layout is decided by
`UnresolvedWindowBehavior`: `Close` (the default) closes them, `DockLeft` keeps them. Two things are
never dropped, whatever the setting says:

- Windows declared with `CanClose="False"`. The user cannot close them from the interface, so a
  layout file does not get to either — there would be no way back, and saving the layout on the
  way out would make it permanent.
- The `Workspace` and `DocumentHost` elements declared in XAML. They belong to the application
  rather than to the layout, so a layout that does not mention them gets them back at the edge of
  whatever it does describe.

A window kept open this way is docked as a new pane at its `PreferredDockSide`, which is the left
edge unless the window says otherwise:

```xml
<docking:ToolWindow x:Name="Camera" Title="Camera" CanClose="False" PreferredDockSide="Bottom" />
```

Where it lands is the application's business, not the layout file's — the file never heard of this
window. This is what a panel added to a new version needs: users upgrading have a saved layout from
before it existed, and without a preference it would appear on the left however far from there the
application puts everything else. For placement a single edge cannot express — rejoining the tab
group the panel belongs with — handle `UnresolvedWindowDocking`, which is raised for every window
being kept open, just before it is placed:

```csharp
serializer.UnresolvedWindowDocking += (_, e) =>
{
    // IsPlaced, not IsOpen: a sibling this same load is also rescuing is open and still out of
    // the layout. Attaching to one that is not placed throws.
    if (e.Window == Camera && Imu.IsPlaced)
    {
        DockSite.AttachToolWindow(Camera, Imu);   // as a tab of the group it belongs with
        e.Handled = true;
    }
};
```

One load can keep several windows open, and it places them one at a time, in the order the dock site
registered them — tool windows first, then documents. So a handler is looking at a layout that is
still being assembled: `IsOpen` is true for every window being rescued, including the ones still
waiting, and `IsPlaced` is what says whether there is anything to dock against yet.

`IsPlaced` is not `Container is not null`, in either direction, and both differences bite in this
handler:

| The sibling is… | `IsOpen` | `Container` | `IsPlaced` | `AttachToolWindow` |
| --- | --- | --- | --- | --- |
| a tab of a pane | `true` | the pane | `true` | joins the pane |
| collapsed to an auto-hide edge | `true` | `null` | `true` | joins the collapsed group |
| still waiting to be rescued | `true` | the pane it left, now abandoned | `false` | throws |
| closed | `false` | `null` | `false` | throws |

The collapsed row is not an edge case: an application whose panels are unpinned when the layout is
saved reloads into exactly that, so a handler written for panels in plain sight ignores the group it
should be joining and opens a docked strip beside a set of tabs at the edge. Attaching to a
collapsed group leaves the new panel collapsed with it — a tab of that group, out in the same
flyout, pinned back into the layout with the rest of it — which is what "with its own" means when
its own are at the edge.

Nothing has to be placed for this to work out. When no sibling is available yet, leave `Handled`
alone and let the window fall to its `PreferredDockSide`: it is placed by the time the next one is
rescued, and the rest attach to it.

```csharp
serializer.UnresolvedWindowDocking += (_, e) =>
{
    if (e.Window is ToolWindow panel && Panels.FirstOrDefault(p => p.IsPlaced) is { } anchor)
    {
        DockSite.AttachToolWindow(panel, anchor);   // docked or collapsed, wherever the group is
        e.Handled = true;
    }

    // Otherwise: not handled, so it docks at its PreferredDockSide and anchors the ones after it.
};
```

### Theming

The chrome follows the light, dark and high-contrast themes with no setup. Every color it paints
with has a key of its own, so recoloring it means redefining those keys — in a dictionary *merged*
into `Application.Resources`, which is the only place WinUI honors theme dictionaries:

```xml
<ResourceDictionary.MergedDictionaries>
  <XamlControlsResources xmlns="using:Microsoft.UI.Xaml.Controls" />

  <ResourceDictionary>
    <ResourceDictionary.ThemeDictionaries>
      <ResourceDictionary x:Key="Default">
        <SolidColorBrush x:Key="DockingPaneBackgroundBrush" Color="#102A43" />
        <SolidColorBrush x:Key="DockingTitleBarActiveBackgroundBrush" Color="#C50F1F" />
      </ResourceDictionary>
      <ResourceDictionary x:Key="Light">
        <SolidColorBrush x:Key="DockingPaneBackgroundBrush" Color="#FFF4E5" />
        <SolidColorBrush x:Key="DockingTitleBarActiveBackgroundBrush" Color="#B4009E" />
      </ResourceDictionary>
    </ResourceDictionary.ThemeDictionaries>
  </ResourceDictionary>
</ResourceDictionary.MergedDictionaries>
```

The full list of brushes and metrics, and how to retemplate a control, is in
[the theming guide](https://github.com/Digi21/DockingPanels/blob/main/docs/theming.md).

### Automating the interface

Every tab is reachable by UI Automation, which is what lets a screen reader — or an automated test —
bring a window to the front by name instead of by screen coordinate. A tool window's tab, a
document's tab and an auto-hide tab report `ControlType.TabItem` and answer to the invoke and
selection-item patterns; the pane or the strip holding them reports `ControlType.Tab` with the
selection pattern, names the selected tab, and is what a tab points at as its selection container.
The names come from each window's `Title`.

This matters beyond convenience: only the window a pane is showing is in the visual tree, so nothing
inside the others is in the automation tree either. Selecting a tab is what puts its window's
content within reach, and it does exactly what clicking the tab does — including opening the flyout
of an auto-hidden panel, whose content is not realized at all until it slides out.

```powershell
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$AE = [System.Windows.Automation.AutomationElement]
$TS = [System.Windows.Automation.TreeScope]

$app = $AE::RootElement.FindFirst($TS::Children,
    (New-Object System.Windows.Automation.PropertyCondition($AE::ProcessIdProperty, $pid)))

# Descendants, not Children: this also reaches inside the floating windows.
$tab = $app.FindAll($TS::Descendants, [System.Windows.Automation.Condition]::TrueCondition) |
    Where-Object { $_.Current.Name -eq 'Classifications' -and
                   $_.Current.ControlType.ProgrammaticName -eq 'ControlType.TabItem' } |
    Select-Object -First 1

$tab.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
```

Two things about the tree are worth knowing before hunting for a floating window:

- A floating window is *owned* by the main one, so in the automation tree it is a descendant of it,
  not a sibling under `RootElement`. Enumerating the children of the root does not find it.
- A floating window's name is the title of the panel showing in it, and changes as its tabs are
  selected. With several panels inside, looking for it by the name of one that is behind finds
  nothing — look for the tab, not for the window.

## Documentation

- [Understanding the docking control tree](https://digi21.github.io/DockingPanels/control-tree.html) —
  where a docking tree can be hosted, which elements a layout accepts, what the control templates add
  around them, and the rules the layout system enforces. Six runtime trees for the usual arrangements.
- [Theming](https://github.com/Digi21/DockingPanels/blob/main/docs/theming.md) — every brush and
  metric key, and how to retemplate a control.

## Sample

The [`samples/DockingGallery`](https://github.com/Digi21/DockingPanels/tree/main/samples/DockingGallery)
app demonstrates all features and is the easiest way to try the library: clone
[the repository](https://github.com/Digi21/DockingPanels) and run

```
dotnet build
dotnet run --project samples/DockingGallery
```

Its **Event Trace** panel records `Loaded`, `Unloaded`, `Relocated`, `LayoutChanged` and the
open/close notifications as they happen, which is the order that matters when hosting content with
a life cycle of its own: WinUI raises `Loaded` before `Unloaded` for a window that merely moves, so
the last event that content sees is the unload one. Drag a window between panes, float it, pin it to
an edge or load a layout, and watch which of those gestures is followed by `Relocated`.

## Contributing

Issues and pull requests are welcome: see
[CONTRIBUTING.md](https://github.com/Digi21/DockingPanels/blob/main/CONTRIBUTING.md). What changes
between versions is recorded in
[CHANGELOG.md](https://github.com/Digi21/DockingPanels/blob/main/CHANGELOG.md).

## License

[MIT](https://github.com/Digi21/DockingPanels/blob/main/LICENSE)
