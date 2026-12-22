using System;
using System.Windows.Forms;

namespace ZeroOneKnapsackVisualizer
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new VisualizerForm());
        }
    }
}