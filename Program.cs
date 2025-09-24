using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Gma.System.MouseKeyHook;
namespace CP_Manager
{
    internal class Program
    {
        private static List<string> mcqParts = new List<string>();
        private static int currentIndex = 0;
        private static IKeyboardMouseEvents globalHook;

        [STAThread]
        private static void Main(string[] args)
        {
            Console.WriteLine("MCQ Clipboard Manager Running...");
            Console.WriteLine("Copy an MCQ and then use Ctrl+V to paste sequential parts.");
            Console.WriteLine("Press ESC to exit.\n");

            // Hook into global keyboard events
            globalHook = Hook.GlobalEvents();
            globalHook.KeyDown += GlobalHook_KeyDown;

            // Keep app running
            Application.Run();
        }
        private static void GlobalHook_KeyDown(object sender, KeyEventArgs e)
        {
            // Detect Ctrl+C -> check clipboard
            if (e.Control && e.KeyCode == Keys.C)
            {
                Console.WriteLine("Copying detected..");
                Thread.Sleep(200); // wait a moment for clipboard to update
                string text = System.Windows.Clipboard.GetText();
                ParseMcq(text);
            }

            // Detect Ctrl+V -> paste next part
            if (e.Control && e.KeyCode == Keys.V)
            {
                Console.WriteLine("Pasting detected..");
                if (mcqParts.Count > 0 && currentIndex < mcqParts.Count)
                {
                    Clipboard.SetText(mcqParts[currentIndex]);
                    currentIndex++;
                }
            }

            // Reset sequence with Ctrl+Shift+R
            if (e.Control && e.Shift && e.KeyCode == Keys.R)
            {
                currentIndex = 0;
                mcqParts.Clear();
                Console.WriteLine("🔄 Sequence reset.");
            }

            // Exit with ESC
            if (e.KeyCode == Keys.Escape)
            {
                Console.WriteLine("👋 Exiting...");
                globalHook.Dispose();
                Application.Exit();
            }
        }

        private static void ParseMcq(string text)
        {
            mcqParts.Clear();
            currentIndex = 0;

            // Simple regex pattern (adjust as needed)
            Console.WriteLine("Parsing MCQ..");

            var questionMatch = Regex.Match(text, @"^\d+\)?\s*(.+)", RegexOptions.Multiline);
            if (questionMatch.Success)
            {
                Console.WriteLine("Question Detected...");
                mcqParts.Add(questionMatch.Groups[1].Value.Trim());
            }

            var options = Regex.Matches(text, @"[a-d]\)?\s*(.+)", RegexOptions.IgnoreCase);
            foreach (Match opt in options)
            {
                Console.WriteLine("Option Detected...");
                mcqParts.Add(opt.Groups[1].Value.Trim());
            }

            var rationaleMatch = Regex.Match(text, @"rationale[:\-]?\s*(.+)", RegexOptions.IgnoreCase);
            if (rationaleMatch.Success)
            {
                Console.WriteLine("Rationale Detected...");
                mcqParts.Add(rationaleMatch.Groups[1].Value.Trim());
            }

            Console.WriteLine($"📋 Parsed MCQ into {mcqParts.Count} parts.");
            foreach (String d in mcqParts)
            {
                Console.WriteLine($" - {d}");
            }
        }
    }
}
