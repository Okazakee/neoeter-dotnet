using Neoeter.Scripting;

[assembly: ScriptEntryPoint(typeof(Neoeter.Scripting.UiFixtures.Program))]

namespace Neoeter.Scripting.UiFixtures;

// Synthetic UI fixtures for the .NET runtime: the C# counterpart of
// neoeter-python/src/bindings/tests/fixtures/ui/*.py. Every fixture builds the
// same widget tree through the wndMgr module; after each one the native
// harness takes a snapshot (uifixtures.Commit) and compares it with the shared
// golden, so both runtimes are checked against the same reference.
public static class Program
{
    // Kept alive for the native side, like a Python module keeps its windows.
    private static readonly List<object> s_keep = new();

    private static dynamic s_wnd = null!;

    public static int Main(string[] args)
    {
        s_wnd = Native.ImportDynamic("wndMgr");
        dynamic host = Native.ImportDynamic("uifixtures");

        int failures = 0;
        foreach (string name in args)
        {
            object fixture = name switch
            {
                "01_basic_window" => new BasicWindow(),
                "02_nested" => new Nested(),
                "03_slot_window" => new SlotWindow(),
                "04_grid_slot" => new GridSlotWindow(),
                "05_controls" => new Controls(),
                _ => throw new ArgumentException($"unknown fixture: {name}"),
            };
            s_keep.Add(fixture);

            if ((int)host.Commit(name) != 0)
                failures++;
        }
        return failures;
    }

    private sealed class BasicWindow
    {
        public BasicWindow()
        {
            dynamic hWnd = s_wnd.Register(this, "GAME");
            s_wnd.SetName(hWnd, "MainPanel");
            s_wnd.SetWindowPosition(hWnd, 40, 30);
            s_wnd.SetWindowSize(hWnd, 320, 240);
            s_wnd.Show(hWnd);
        }
    }

    private sealed class Nested
    {
        public Nested()
        {
            dynamic frame = s_wnd.Register(this, "GAME");
            s_wnd.SetName(frame, "Frame");
            s_wnd.SetWindowPosition(frame, 10, 20);
            s_wnd.SetWindowSize(frame, 400, 300);
            s_wnd.Show(frame);

            AddChild(frame, "Header", 8, 8, 384, 32, true);
            AddChild(frame, "Body", 8, 48, 384, 200, true);
            AddChild(frame, "Footer", 8, 256, 384, 32, false);
        }

        private static void AddChild(dynamic parent, string name, int x, int y, int w, int h, bool visible)
        {
            dynamic child = s_wnd.Register(new object(), "GAME");
            s_wnd.SetName(child, name);
            s_wnd.SetParent(child, parent);
            s_wnd.SetWindowPosition(child, x, y);
            s_wnd.SetWindowSize(child, w, h);
            if (visible)
                s_wnd.Show(child);
            else
                s_wnd.Hide(child);
        }
    }

    private sealed class SlotWindow
    {
        public SlotWindow()
        {
            dynamic hWnd = s_wnd.RegisterSlotWindow(this, "GAME");
            s_wnd.SetName(hWnd, "Inventory");
            s_wnd.SetWindowPosition(hWnd, 60, 40);
            s_wnd.SetWindowSize(hWnd, 176, 176);
            s_wnd.Show(hWnd);
            for (int slot = 0; slot < 4; slot++)
                s_wnd.AppendSlot(hWnd, slot, (slot % 2) * 40, (slot / 2) * 40, 40, 40);
            s_wnd.AppendSlot(hWnd, 4, 0, 80, 40, 40);
        }
    }

    private sealed class GridSlotWindow
    {
        public GridSlotWindow()
        {
            dynamic hWnd = s_wnd.RegisterGridSlotWindow(this, "GAME");
            s_wnd.SetName(hWnd, "GridBag");
            s_wnd.SetWindowPosition(hWnd, 60, 40);
            s_wnd.SetWindowSize(hWnd, 200, 160);
            s_wnd.Show(hWnd);
            s_wnd.ArrangeSlot(hWnd, 0, 4, 3, 40, 40, 40, 40);
        }
    }

    private sealed class Controls
    {
        public Controls()
        {
            dynamic panel = s_wnd.Register(this, "GAME");
            s_wnd.SetName(panel, "ControlsPanel");
            s_wnd.SetWindowPosition(panel, 24, 16);
            s_wnd.SetWindowSize(panel, 360, 220);
            s_wnd.Show(panel);

            dynamic title = s_wnd.RegisterTextLine(new object(), "GAME");
            s_wnd.SetName(title, "Title");
            s_wnd.SetParent(title, panel);
            s_wnd.SetWindowPosition(title, 12, 10);
            s_wnd.SetWindowSize(title, 200, 24);
            s_wnd.SetText(title, "Controls");
            s_wnd.SetFontColor(title, -1);
            s_wnd.Show(title);

            dynamic value = s_wnd.RegisterNumberLine(new object(), "GAME");
            s_wnd.SetName(value, "Gold");
            s_wnd.SetParent(value, panel);
            s_wnd.SetWindowPosition(value, 12, 40);
            s_wnd.SetWindowSize(value, 120, 20);
            s_wnd.SetNumber(value, "1234567");
            s_wnd.Show(value);

            dynamic button = s_wnd.RegisterButton(new object(), "GAME");
            s_wnd.SetName(button, "Confirm");
            s_wnd.SetParent(button, panel);
            s_wnd.SetWindowPosition(button, 12, 72);
            s_wnd.SetWindowSize(button, 90, 28);
            s_wnd.Show(button);

            dynamic imagebox = s_wnd.RegisterImageBox(new object(), "GAME");
            s_wnd.SetName(imagebox, "Icon");
            s_wnd.SetParent(imagebox, panel);
            s_wnd.SetWindowPosition(imagebox, 12, 112);
            s_wnd.SetWindowSize(imagebox, 48, 48);
            s_wnd.Show(imagebox);
        }
    }
}
