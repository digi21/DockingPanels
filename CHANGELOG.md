# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this
project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.8.0] - 2026-12-28

### Added

- Applications can request attention to report an error:
  `DockingWindow.RequestAttention(AttentionKind.Error)`. `RequestedAttentionKind` returns the pending
  kind. The tab is drawn in the error color, and while an auto-hidden panel has an error pending, the
  frame it peeks out with shows the window's title on a red title bar. The panel opened from the tab
  uses the normal title bar colors. An error stays until the request ends: a later Information
  request does not change the pending kind from Error to Information. An auto-hidden panel whose
  pending attention kind changes from Information to Error peeks again without waiting for
  `AttentionPeekMinimumInterval`. Further error requests can start another peek only after
  `AttentionPeekMinimumInterval` has elapsed since the previous peek. An error request
  eligible to start a peek is queued if another panel is peeking at the same edge. Queued peeks start
  in request order as preceding peeks complete, provided the error remains pending and the queue has
  not been cancelled. In high contrast the cue stays an outline in the system highlight color. New
  theme keys
  `DockingTabErrorAttentionBackgroundBrush`,
  `DockingTabErrorAttentionBorderBrush`, `DockingTitleBarErrorAttentionBackgroundBrush`,
  `DockingTitleBarErrorAttentionForegroundBrush` and `DockingErrorAttentionStatusText`. An error uses
  `AttentionPulsing` or `AttentionSteady` when the custom tab template lacks `ErrorAttentionPulsing`
  and `ErrorAttentionSteady`.
- The gallery can make its attention requests as errors.

### Fixed

- An application could end with exception 0xC000027B when it was closed while a tab displayed an
  attention indicator, or while the library was waiting to open or collapse an auto-hidden panel. WinUI
  executes pending timer tick handlers in the dispatcher queue after XAML has shut down, and the
  library's timer tick handlers read dependency properties. The timers now stop when the dispatcher
  queue starts to shut down.
- An auto-hidden panel that requested attention while a layout change was pending, for example while the
  window was being resized at startup, peeked at the edge of the previous layout, away from its tab. The
  dock site now applies the pending layout before placing the frame that peeks.

## [1.7.1] - 2026-12-17

### Fixed

- Floating windows restored from a saved layout are shown. `DockSiteLayoutSerializer` created the
  floating windows restored from a saved layout without activating them, so that restoring a layout
  would not take the foreground from the window the user is working in, but nothing else showed
  them: they existed, owned by the main window, but were never visible, and subsequent layout saves
  continued to record them as floating. The restored floating windows now appear on screen without
  being activated.

## [1.7.0] - 2026-11-18

### Added

- An auto-hidden panel that asks for attention now peeks out of its edge as well: its frame comes a
  short way out and goes back, twice by default, like an icon bouncing in a dock, and the tab then
  carries on pulsing as before. Only the panel's empty frame moves, never the window, so the peek
  raises no `Relocated`, takes no focus, opens nothing and leaves the layout alone; pointing at the
  tab or clicking it during the peek stops it and opens the panel as usual. A request that finds
  the tab already lit peeks only once `AttentionPeekMinimumInterval` has passed since the panel's
  last peek, so content that asks on every write does not keep the panel moving. Windows with
  animation effects turned off, another panel out at the same edge, a drag or a resize in progress,
  and windows that are not auto-hidden get the tab's cue alone. Shaped by four new `DockSite`
  properties: `AttentionPeekCount` (2; zero turns it off), `AttentionPeekDistance` (40 DIP),
  `AttentionPeekDuration` (500 ms for one peek, out and back) and `AttentionPeekMinimumInterval`
  (10 s).

## [1.6.0] - 2026-11-02

### Added

- `DockingWindow.RequestAttention`, `IsAttentionRequested` and `ClearAttentionRequest`: a panel
  written to while nobody is looking can light its tab instead of opening itself. The tab — in its
  pane, on its auto-hide edge, in a floating window or in the document strip — pulses until the
  content comes on screen, and then goes back to normal by itself. An auto-hidden panel's flyout has
  to stay out for half a second to answer it, so a pointer crossing the edge does not. The pulse
  becomes a steady highlight when Windows has animation effects turned off, and an outline in the
  system highlight color in high contrast. A closed window has no tab, stays closed and remembers
  nothing. New theme keys `DockingTabAttentionBackgroundBrush`, `DockingTabAttentionBorderBrush`,
  `DockingTabAttentionBorderThickness` and `DockingAttentionStatusText`, the UI Automation item
  status the tab reports while it is lit. A custom tab template shows the cue only if it declares
  the `AttentionStates` visual state group the default templates now do.

### Fixed

- A panel auto-hidden from the middle of a split now collapses to the edge on its own side of the
  workspace or document area. A panel docked between a window at the far left and the documents
  used to collapse to the right edge, on the other side of the documents, because the middle of an
  odd number of panes always went to the trailing edge. A split with no work area in it keeps that
  rule.
- A saved layout now remembers where an auto-hidden or floating panel came from when the pane it
  sat next to was a split, such as the documents with a panel docked below them. Pinning the panel
  back after a reload used to put it at the far edge of the dock site, past its other neighbours.
- `IsContentVisible` no longer reports every window of a floating window as on screen. A floating
  window can hold a pane of several tabs, and only the selected one is visible; the others were
  reported visible all the same, so `ContentVisibilityChanged` never told their content it had gone
  out of sight.
- Tabs no longer outlive the pane or auto-hide strip that discarded them. Rebuilding a pane's tab
  strip, which happens whenever a window joins or leaves the pane, threw its tabs away while they
  were still subscribed to their windows, so each window kept every tab it had ever had alive and
  updating them on every title or selection change.

## [1.5.0] - 2026-10-24

### Added

- `DockSite.AutoHideOpenDelay`: how long the pointer has to rest on the tab of an auto-hidden
  panel before the panel slides out as a preview. A pointer that only crosses the tab on its way
  somewhere else opens nothing, without going as far as `AutoHideOpenTrigger.Click`, where only a
  click does. Once a panel is out, pointing at another tab still swaps it at once, and clicking a
  tab is never delayed. Defaults to zero, which keeps the previous behaviour.

## [1.4.0] - 2026-08-31

### Added

- `DockingWindow.IsContentVisible` and `ContentVisibilityChanged`, which say whether a window's
  content is actually on screen. Being open is not the same thing: a docked window that shares a
  pane is only visible while its tab is selected, and an auto-hidden one only while its flyout is
  out. Both cases collapse the content without taking it out of the tree, so neither shows up as
  `Unloaded`, and content that costs something to keep running while nobody is looking — a video
  feed, a render loop, a subscription to a stream someone else has to produce — had no signal to
  hang off. `Relocated` answers a different question: that the window moved, not that it can be
  seen.

## [1.3.2] - 2026-08-29

### Fixed

- Pinning an open auto-hidden panel back into the layout now leaves that panel selected. A group
  of panels that were auto-hidden together pins back as a whole, and the first window of the
  group was taking the selection, so pressing the pin on the panel you were reading put a
  different one in front of you.

## [1.3.1] - 2026-08-28

### Fixed

- Clicking the tab of an auto-hidden panel that is already open now puts the panel away. The tab is
  a switch, as in Visual Studio; until now the panel stayed out and the only way to dismiss it was
  to find somewhere else to click. Clicking the tab of a panel that is merely being previewed under
  the pointer still opens it for real, which is what that click has always meant.

## [1.3.0] - 2026-08-25

### Added

- An open auto-hidden panel can be resized by dragging its inner edge, the way a docked pane is
  resized by its splitter, and stays auto-hidden while it happens: a panel opened for one look at
  something too wide for it can be widened without being pinned back into the layout. Taking hold
  of the edge settles the panel as clicking inside it does, so a preview is not dismissed halfway
  through the drag. The size belongs to the group of tabs, so the panel opens at it next time and
  it is saved with the layout, and it is kept between the size of a docked pane and four fifths of
  the area the panel slides over. `LayoutChanged` reports it once per drag as the new
  `LayoutChangeKind.AutoHidePanelResized`, not once per frame.

## [1.2.0] - 2026-08-22

### Added

- Document tabs can be pinned, as in Visual Studio. A pinned tab keeps its own block at the head of
  its group, in its own order, outside the part of the strip that scrolls, so it stays in view
  however many documents are open. `DocumentWindow.IsPinned`, `Pin()` and `Unpin()` are the API;
  the tab's pin button and its new context menu are the gesture. Dragging never moves a tab from
  one block to the other.
- `DocumentHost.CloseDocuments(DocumentCloseScope)` closes the documents of an area in one go —
  `All`, `AllButPinned` or `AllButActive` — which is what pinned tabs survive. Each document is
  closed on its own, so `CanClose` and a canceled `DockSite.WindowClosing` still hold.
- A provisional (preview) document tab, the other half of Visual Studio's tab behaviour: one per
  group, at the end of the strip, drawn in italics, and replaced by the next preview instead of
  leaving a tab behind. `DocumentWindow.IsProvisional` and `KeepOpen()` are the API,
  `OpenDocument(document, provisional: true)` opens one, and double-clicking the tab, dragging it,
  pinning it or "keep open" promote it. Editing the document promotes it too, from one line in the
  application: the content belongs to the host, so it is the host that calls `KeepOpen()`.
- `DockSite.DocumentTabContextMenuOpening`, raised with the entries of a document tab's context
  menu before it opens, for an application to add its own commands or replace the menu.
- `ToolWindow.PreferredDockSide` says which dock site edge a window belongs at when the library has
  to place it with nothing else to go on, which is the rescue of an open window a loaded layout does
  not mention — either because `UnresolvedWindowBehavior` is `DockLeft`, or because the window is
  declared `CanClose="False"` and closing it would leave the user no way back. Such a window used to
  land at the left edge always, which is the layout file deciding something it knows nothing about:
  an application whose panels live at the bottom saw a panel added in a new version appear on the
  left the first time an older layout was loaded.
- `DockSiteLayoutSerializer.UnresolvedWindowDocking`, raised for each of those windows just before
  it is put back, with the edge it is about to take and a `Handled` flag, for the placement a single
  edge cannot express — docking the panel back beside, or as a tab of, the group it belongs with.
  One load can keep several windows open and places them one at a time, in the order the dock site
  registered them, so a handler docking against a sibling is looking at a layout still being
  assembled: the event's documentation says so, and `IsPlaced` is how a handler asks.
- `DockingWindow.IsPlaced` tells whether a window is in the layout right now — in a pane that is
  part of the tree, in a floating window, or collapsed to an edge — which `IsOpen` does not. A
  window a load has taken out and not put back yet is open, and is still holding the container it
  came from, and that container is no longer part of anything.
- `DockSite.AttachToolWindow` accepts a target whose group is collapsed to an auto-hide edge: the
  window joins that group, opens in the same flyout and is pinned back into the layout with it.
  Asking for the group a panel belongs with is a question the group's state does not change the
  answer to, and refusing was worst exactly where it mattered — a layout being loaded that has the
  group unpinned.
- An auto-hidden panel now slides out from its edge instead of appearing at once, and slides back
  into it when the user's pointer or focus dismisses it, as it does in Visual Studio. Only that
  dismissal waits for the animation: everything else that closes the flyout — a layout being loaded,
  a window closed or re-docked, another panel coming out — releases the window at once, and a panel
  asked for again on its way out stays where it is. `DockSite.IsAutoHideAnimated` turns it off and the `DockingAutoHideSlideMilliseconds`
  theme resource changes its length, but Windows has the last word: with animation effects off — in
  Settings, or through battery saver, or over a remote session — the panel appears at once whatever
  the application asked for. The slide is a render transform over content already laid out at its
  final size, so it costs no layout passes and the panel is in the automation tree from the first
  frame rather than at the end of the animation.
- `DockSite.AutoHideOpenTrigger` decides what it takes for an auto-hidden panel to slide out:
  `Pointer`, the default and what the library has always done, or `Click`, where pointing at a tab
  does nothing and only a click opens the panel — so a pointer crossing the edge on its way
  somewhere else leaves the layout alone. It governs the pointer alone: clicking a tab, activating a
  window from code and selecting a tab through UI Automation open the panel under either setting.
- `DockingWindow.AutoHide(AutoHideScope)` collapses a single window to the edge, leaving the rest of
  its tab group docked; pinning it back returns it to that group as a tab. `AutoHide()` keeps taking
  the whole container, and so does the title bar's pin button: a user who drags panels into one
  group means them to travel together, so this is for the application that hides a panel of its own
  accord. Only the window's own `CanAutoHide` is consulted for that scope, since its neighbours do
  not move.
- Automation peers for every tab, so a window that is not the one on show can be reached by UI
  Automation. A tool window's tab, a document's tab and an auto-hide tab now report
  `ControlType.TabItem` and answer to the invoke and selection-item patterns, and the pane or strip
  they belong to reports `ControlType.Tab` with the selection pattern and names the selected tab.
  Selecting a tab does what clicking it does, and selecting an auto-hide tab opens its flyout —
  which is what puts the content of a window behind a tab within reach of a screen reader or an
  automated test, since a window that is not at the front is collapsed and not in the automation
  tree at all. `DockingWindowTabItemAutomationPeer`, `DockingWindowContainerAutomationPeer`,
  `AutoHideTabItemAutomationPeer` and `AutoHideTabStripAutomationPeer` are the new public types.
- Theme keys for the new chrome: `DockingTabPinGlyph`, `DockingTabUnpinGlyph`,
  `DockingPinnedTabStripMaxWidth`, `DockingProvisionalTabStripMaxWidth`, `DockingPinTabButtonName`,
  `DockingUnpinTabButtonName`, `DockingKeepTabOpenName`, `DockingCloseAllTabsName`,
  `DockingCloseAllButPinnedTabsName` and `DockingCloseAllButThisTabName`. The existing
  `DockingPinGlyph` / `DockingUnpinGlyph` keep meaning a tool window's auto-hide button.

### Changed

- Layouts record which document tabs are pinned and which one is provisional, in new `IsPinned` and
  `IsProvisional` attributes written only for the tabs that are. The format version does not move: a
  layout with neither is what 1.1 wrote, and 1.1 reads one that has them, ignoring the attributes.
- Only the primary pointer button starts a window drag, so the secondary one reaches the tab's
  context menu.

### Documentation

- `AutoHide()`, `Float()` and `Dock()` say in their own documentation that they are deferred while
  the window is not yet part of a dock site — the case an application setting up its layout from the
  dock site's `Loaded` is in — and what that means for the caller that saves the layout next: the
  saved layout is the one from before the call. The README shows capturing it from a low-priority
  dispatcher callback instead.

### Fixed

- `DockSite.AttachToolWindow` and `DockToolWindow(window, target, side)` no longer take a target that
  holds a container the layout has abandoned. They used to insert the tab into it, and the window
  reported itself docked while being displayed nowhere — silently, and only reachable from a handler
  of the new `UnresolvedWindowDocking` acting on a window not yet put back. They now throw, saying
  the target is not placed in the layout.
- The title of a floating window holding several panels no longer lags one activation behind the
  panel that is showing. A window is selected before it is made active, and the title was written
  from the selection, so it named the panel that had been active until then. The title is what the
  taskbar shows and what UI Automation reports as the window's name, so a client looking for a
  floating window by the name of the panel in it was finding the wrong window, or none.

## [1.1.1] - 2026-08-15

### Fixed

- Two panels auto-hidden to the same edge no longer draw their tabs on top of each other. Each
  group still lands where its panel used to be, but a group that would cover another is pushed
  past it, and a run of tabs longer than the edge is pulled back inside it.

## [1.1.0] - 2026-08-15

### Added

- Pointing at an auto-hide tab now previews its window, as in Visual Studio. The preview is not
  activated and slides back when the pointer leaves it.
- `DockSite.AutoHideCloseDelay`, the grace period before a previewed panel slides back once the
  pointer leaves. Defaults to 350 ms, which covers the pointer crossing outside the panel on its
  way to a control near the edge.
- `CanAutoHide` is saved in the layout, so an application can settle from its layout file which
  panels stay docked instead of relying on XAML or on the user leaving the pin alone. Layouts
  written before this release do not carry the attribute and load exactly as they did, and the
  attribute is only written for windows that forbid auto-hiding, so 1.0.0 still reads what this
  version saves.
- Accessible names on the chrome: the pin button (which says whether it will auto-hide or dock),
  the close buttons of tool window title bars, document tabs and floating captions, and the tab of
  every window. They are resource keys — `DockingCloseButtonName`, `DockingAutoHideButtonName`,
  `DockingDockButtonName` — so an application that is not in English redefines them with the rest
  of the theme, and `DockingUnpinGlyph` joins `DockingPinGlyph` as a themable glyph.

### Changed

- An open auto-hide panel now closes when the focus leaves it, not on any click elsewhere in the
  dock site. A panel opened by clicking its tab, or holding the focus, stays put through clicks
  that take no focus with them — empty chrome, a splitter, a control that refuses focus — and only
  a preview still goes away with the pointer.

### Fixed

- A tab group holding a window with `CanAutoHide="False"` can no longer be sent to an edge through
  one of its neighbours, which used to take the whole group with it. The pin button is hidden for
  the whole group in that case rather than being shown and doing nothing.
- Loading a layout that collapsed a window to an edge no longer strands it there when the window
  now forbids auto-hiding: with auto-hide off there is no pin button to bring it back, so it is
  docked instead. It is docked where the file says the group came from — beside the same neighbour,
  at the same relative size — which is what pinning it from the edge would have done, instead of
  landing at the left of the layout; when that neighbour is gone it goes to the group's own edge.
- `DockingPinGlyph` is honored again on a title bar whose window changed state; the glyph was
  being overwritten from code with a hard-coded code point.

## [1.0.0] - 2026-08-11

First release. The API is stable: it took its final shape while the library was being built against
a real application, and the private `0.1.0-dev.*` packages were where it changed.

### Added

#### Layout

- `DockSite`, the root control of a docking layout, hosting a tree of containers declared in XAML.
- `SplitContainer` panes with draggable splitters and proportional sizing through the
  `DockSite.RelativeSize` attached property.
- `ToolWindow` panels hosted in `ToolWindowContainer` panes, which show a title bar and become
  tabs when the pane holds several windows. Every hosted window stays loaded, so switching tabs
  preserves control state.
- `Workspace`, a plain central content area for applications that do not use documents.

#### Documents (tabbed MDI)

- `DocumentHost`, the central document area, holding a tree of `DocumentContainer` tab groups that
  the user splits by dropping documents on the side guides.
- `DocumentWindow` documents, with tabs along the top of their group, close buttons, and
  reordering by dragging a tab along its strip.
- `DockSite.OpenDocument`, `DockSite.ActiveDocument`, `DockSite.Documents`, and
  `DocumentHost.Groups` / `Documents` / `ActiveGroup` / `OpenDocument`.

#### Dragging and docking

- Drag-and-drop re-docking with Visual Studio-style dock guides and drop previews, over the dock
  site and over every floating window.
- Windows are torn off into a real floating window as soon as the drag leaves their tab strip, so
  the drag shows the window with its live content instead of a placeholder.
- Documents dock only inside the document area, and tool windows only around it.
- Programmatic docking: `DockSite.DockToolWindow`, `AttachToolWindow` and `FloatWindow`, plus
  `DockingWindow.Activate` / `Float` / `Dock` / `Close`.

#### Floating windows

- Tool windows and documents float into real top-level windows that can be moved across monitors.
  They are owned by the application window, so they stay above it, stay out of the taskbar, and
  close with it.
- A floating window is a docking surface of its own: windows dropped on it split it into panes or
  join one of its panes as tabs.
- `DockSite.CloseFloatingWindows()`, for applications that close their window from code. The dock
  site closes them by itself when the user closes the window; WinUI raises nothing a control can
  reach in time when the application calls `Window.Close()`, and floating windows destroyed with
  their owner take the process down. Call it from the window's `Closed` handler.

#### Auto-hide

- `ToolWindow.AutoHide()` collapses a pane to the nearest dock site edge and `Dock()` pins it back
  where it was; unpinned windows become tabs on the edge, with a slide-in flyout.
- `CanClose`, `CanDragWindow`, `CanFloat` and `CanAutoHide` gate the corresponding affordances.

#### Serialization

- `DockSiteLayoutSerializer` saves and restores the layout as versioned XML (format version 3) from
  and to a string, a file or a stream, including the document area, the auto-hide groups, and the
  floating windows together with the layout inside them.
- Windows are matched by `SerializationId` and reused, so their content and state survive a load.
  `ToolWindowResolving` and `DocumentResolving` create windows on demand, and
  `UnresolvedWindowBehavior` decides what happens to open windows the loaded layout does not
  mention.
- Floating windows are restored on a monitor that exists, so a layout saved on a multi-monitor
  setup still loads on a single one.

#### Events

- `DockSite.WindowOpened`, `WindowClosing` (cancelable), `WindowClosed`, `WindowActivated`,
  `WindowDeactivated` and `LayoutChanged`.
- `Relocated` on `Workspace`, `DocumentHost`, `ToolWindow` and `DocumentWindow`, raised once the
  XAML tree has settled after a docking operation has moved the element. It is what content with a
  life cycle of its own (a `SwapChainPanel`, a `WebView2`, a render loop) should hang off:
  WinUI raises `Loaded` before `Unloaded` for an element that was moved but never left the tree,
  so the unload notification arrives last and stops such content for good.

#### Presentation

- Light, dark and high-contrast aware out of the box, built on WinUI theme resources; floating
  windows follow the theme of the dock site.
- A named brush and metric for every part of the docking chrome (`DockingPaneBackgroundBrush`,
  `DockingTitleBarActiveBackgroundBrush`, `DockingGuideSize`, …), so an application recolors or
  resizes it by redefining those keys instead of retemplating. See [docs/theming.md](docs/theming.md).
- The same for the icon glyphs and font (`DockingCloseGlyph`, `DockingPinGlyph`, the four guide
  arrows, `DockingIconFontFamily`), the text styles (`DockingTitleTextStyle`, `DockingTabTextStyle`),
  the pane corner radius (`DockingPaneCornerRadius`) and the splitter metrics
  (`DockingSplitterThickness`, `DockingSplitterGripThickness`).

#### Sample

- The `DockingGallery` app carries an **Event Trace** panel: `Loaded`, `Unloaded`, `Relocated`,
  `LayoutChanged` and the open/close notifications in the order they actually happen, which is the
  order that matters when hosting content with a life cycle of its own.

### Requirements

- Windows App SDK 1.8 or later, .NET 8 or later, and Windows 10 version 1809 (build 17763) or
  later.

[1.8.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.8.0
[1.7.1]: https://github.com/Digi21/DockingPanels/releases/tag/v1.7.1
[1.7.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.7.0
[1.6.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.6.0
[1.5.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.5.0
[1.4.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.4.0
[1.3.2]: https://github.com/Digi21/DockingPanels/releases/tag/v1.3.2
[1.3.1]: https://github.com/Digi21/DockingPanels/releases/tag/v1.3.1
[1.3.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.3.0
[1.2.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.2.0
[1.1.1]: https://github.com/Digi21/DockingPanels/releases/tag/v1.1.1
[1.1.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.1.0
[1.0.0]: https://github.com/Digi21/DockingPanels/releases/tag/v1.0.0
