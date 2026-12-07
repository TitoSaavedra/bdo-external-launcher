using System;
using System.Runtime.InteropServices;
using System.Threading;
using Spectre.Console;
using Spectre.Console.Rendering;

public class LauncherConsoleUi
{
    [DllImport("kernel32.dll")]
    static extern IntPtr GetConsoleWindow();

    [DllImport("user32.dll")]
    static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    const int GWL_STYLE = -16;
    const int WS_THICKFRAME = 0x00040000;
    const int WS_MAXIMIZEBOX = 0x00010000;

    const int ConsoleWidth = 60;
    const int ConsoleHeight = 15;
    const int CardWidth = 52;

    string _statusLine = "";

    public void ConfigureWindow()
    {
        try
        {
            Console.SetWindowSize(
                Math.Min(ConsoleWidth, Console.LargestWindowWidth),
                Math.Min(ConsoleHeight, Console.LargestWindowHeight));
            Console.SetBufferSize(ConsoleWidth, ConsoleHeight);
        }
        catch
        {
            // El terminal actual puede no soportar el redimensionado (p.ej. algunos perfiles de Windows Terminal).
        }

        try
        {
            IntPtr hwnd = GetConsoleWindow();
            if (hwnd != IntPtr.Zero)
            {
                int style = GetWindowLong(hwnd, GWL_STYLE);
                style &= ~WS_THICKFRAME;
                style &= ~WS_MAXIMIZEBOX;
                SetWindowLong(hwnd, GWL_STYLE, style);
            }
        }
        catch
        {
            // Igual que arriba: mejor esfuerzo, no debe tumbar el launcher.
        }
    }

    public void DrawHeader()
    {
        Console.Clear();
        Console.CursorVisible = false;
    }

    public void DrawStatusPanel(LauncherConfig config, int waitTime)
    {
        string statusPass = string.IsNullOrEmpty(config.NON_STEAM_PASSWORD) ? "off" : "ready";
        string passMarkup = statusPass == "ready" ? "[green]ready[/]" : "[grey]off[/]";
        string defaultLabel = config.DEFAULT == "2" ? "steam" : "non-steam";

        _statusLine = string.Format(
            "[grey]password[/] {0}  [grey35]·[/]  [grey]default[/] [gold1]{1}[/]",
            passMarkup, defaultLabel);
    }

    public bool SelectVersion(string defaultChoice, int waitTime)
    {
        DateTime endTime = DateTime.Now.AddSeconds(waitTime);

        AnsiConsole.Live(BuildCountdown(waitTime, waitTime, defaultChoice))
            .Start(ctx =>
            {
                while (DateTime.Now < endTime && !Console.KeyAvailable)
                {
                    int remaining = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
                    ctx.UpdateTarget(BuildCountdown(waitTime, remaining, defaultChoice));
                    ctx.Refresh();
                    Thread.Sleep(120);
                }

                ctx.UpdateTarget(BuildCountdown(waitTime, 0, defaultChoice));
                ctx.Refresh();
            });

        AnsiConsole.WriteLine();
        string choice = Console.KeyAvailable ? Console.ReadKey(true).KeyChar.ToString() : defaultChoice;
        return choice == "2";
    }

    // Nota: AnsiConsole.Live(...) con un Panel como raiz mide mal el ancho
    // (colapsa a 2-3 columnas) en esta version de Spectre.Console - probado
    // y confirmado con capturas reales. Por eso las "tarjetas" se dibujan a
    // mano con texto (Markup) en vez de la clase Panel. Los bordes usan
    // caracteres ASCII (+/-/|): los redondeados unicode (╭╮╰╯) tambien se
    // midieron mal (aparecian '?' en los bordes) - probado con capturas.
    IRenderable BuildCountdown(int totalSeconds, int remaining, string defaultChoice)
    {
        if (remaining < 0)
        {
            remaining = 0;
        }

        int barWidth = 30;
        int filled = (int)Math.Round((double)(totalSeconds - remaining) / totalSeconds * barWidth);
        if (filled < 0) filled = 0;
        if (filled > barWidth) filled = barWidth;

        string bar = new string('█', filled) + new string('░', barWidth - filled);

        IRenderable[] card1 = BuildCard(defaultChoice != "2", "1", "Non-Steam", "Launcher original");
        IRenderable[] card2 = BuildCard(defaultChoice == "2", "2", "Steam", "Overlay activo");

        return new Rows(
            new Markup(_statusLine).Centered(),
            new Text(""),
            card1[0], card1[1], card1[2],
            card2[0], card2[1], card2[2],
            new Text(""),
            new Markup(string.Format("[red]Auto inicio en {0}s...[/]", remaining)).Centered(),
            new Markup(string.Format("[gold1]{0}[/]", bar)).Centered(),
            new Text(""),
            new Markup("[grey35]logs: %USERPROFILE%\\Documents\\dev\\logs\\BdoExternalLauncher[/]").Centered()
        );
    }

    IRenderable[] BuildCard(bool isDefault, string number, string label, string desc)
    {
        string textColor = isDefault ? "gold1" : "grey58";
        string borderColor = isDefault ? "gold1" : "grey35";
        string marker = isDefault ? "»" : " ";

        int innerWidth = CardWidth - 4;
        string plain = string.Format("{0} [{1}] {2} - {3}", marker, number, label, desc);
        if (plain.Length > innerWidth)
        {
            plain = plain.Substring(0, innerWidth);
        }
        plain = plain.PadRight(innerWidth);

        string top = "+" + new string('-', CardWidth - 2) + "+";
        string bottom = "+" + new string('-', CardWidth - 2) + "+";
        string content = "| " + plain + " |";

        return new IRenderable[]
        {
            new Markup(string.Format("[{0}]{1}[/]", borderColor, Markup.Escape(top))).Centered(),
            new Markup(string.Format("[{0}]{1}[/]", textColor, Markup.Escape(content))).Centered(),
            new Markup(string.Format("[{0}]{1}[/]", borderColor, Markup.Escape(bottom))).Centered()
        };
    }

    public bool RunWithSpinner(string message, Func<bool> action)
    {
        bool result = false;

        AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .SpinnerStyle(Style.Parse("gold1"))
            .Start(Markup.Escape(message), ctx =>
            {
                result = action();
            });

        return result;
    }

    public void ShowInfo(string message)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Markup(string.Format("[grey][[INFO]] {0}[/]", Markup.Escape(message))).Centered());
        AnsiConsole.WriteLine();
    }

    public void ShowSuccess(string message)
    {
        AnsiConsole.Write(new Markup(string.Format("[green][[OK]] {0}[/]", Markup.Escape(message))).Centered());
        AnsiConsole.WriteLine();
    }

    public void ShowError(string message)
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Markup(string.Format("[red][[ERR]] {0}[/]", Markup.Escape(message))).Centered());
        AnsiConsole.WriteLine();
    }
}
