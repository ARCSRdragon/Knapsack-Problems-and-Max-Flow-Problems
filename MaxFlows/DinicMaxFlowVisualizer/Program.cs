using System;
using System.Windows.Forms;

namespace DinicMaxFlowVisualizer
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