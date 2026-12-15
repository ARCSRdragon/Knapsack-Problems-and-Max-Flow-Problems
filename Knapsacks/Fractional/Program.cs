using System;
using System.Windows.Forms;

namespace FractionalFractionalKnapsackVisualizer
{
    internal static class Program
    {
        /// <summary>
        /// Main Entry Point
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new VisualizerForm());
        }
    }
}