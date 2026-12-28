using Microsoft.UI.Dispatching;

namespace Digi21.WinUI.Docking.Interaction;

// Wraps a DispatcherQueueTimer and stops the timer when DispatcherQueue.ShutdownStarting fires. When an
// application exits, WinUI shuts XAML down and then executes pending dispatcher queue callbacks, including
// timer tick handlers. A timer tick handler that reads a dependency property after XAML shuts down can
// throw an exception that terminates the process.
internal sealed class TimerThatStopsOnQueueShutdown
{
    private readonly DispatcherQueue queue;
    private readonly DispatcherQueueTimer timer;
    private readonly Action onTick;
    private bool hasEventSubscriptions;

    internal TimerThatStopsOnQueueShutdown(DispatcherQueue queue, bool isRepeating, Action onTick)
    {
        this.queue = queue;
        this.onTick = onTick;
        timer = queue.CreateTimer();
        timer.IsRepeating = isRepeating;
    }

    internal bool IsRunning => timer.IsRunning;

    // Starts the timer, or restarts it if it is already running. Start subscribes to timer.Tick and
    // queue.ShutdownStarting; Stop and a non-repeating tick remove both subscriptions, so that neither
    // event retains the control that owns the timer.
    internal void Start(TimeSpan interval)
    {
        if (!hasEventSubscriptions)
        {
            timer.Tick += OnTimerTick;
            queue.ShutdownStarting += OnShutdownStarting;
            hasEventSubscriptions = true;
        }

        timer.Interval = interval;
        timer.Start();
    }

    internal void Stop()
    {
        timer.Stop();
        RemoveEventSubscriptions();
    }

    private void RemoveEventSubscriptions()
    {
        if (hasEventSubscriptions)
        {
            timer.Tick -= OnTimerTick;
            queue.ShutdownStarting -= OnShutdownStarting;
            hasEventSubscriptions = false;
        }
    }

    private void OnTimerTick(DispatcherQueueTimer sender, object args)
    {
        if (!timer.IsRepeating)
        {
            RemoveEventSubscriptions();
        }

        onTick();
    }

    private void OnShutdownStarting(DispatcherQueue sender, DispatcherQueueShutdownStartingEventArgs args) => timer.Stop();
}
