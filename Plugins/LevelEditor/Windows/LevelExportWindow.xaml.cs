using Frosty.Controls;
using Frosty.Core;
using LevelEditorPlugin.Layers;
using System;
using System.IO;
using System.Windows;
using System.Windows.Forms;

namespace LevelEditorPlugin.Windows
{
    public partial class LevelExportWindow : FrostyDockableWindow
    {
        private readonly SceneLayer rootLayer;

        public LevelExportWindow(SceneLayer inRootLayer)
        {
            rootLayer = inRootLayer;
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            targetComboBox.SelectedIndex = Clamp(Config.Get<int>("LevelExportTarget", 0), 0, targetComboBox.Items.Count - 1);
            formatComboBox.SelectedIndex = Clamp(Config.Get<int>("LevelExportFormat", 0), 0, formatComboBox.Items.Count - 1);
            string defaultDirectory = Path.Combine(Environment.CurrentDirectory, "Levels");
            outputDirectoryTextBox.Text = Config.Get<string>("LevelExportDirectory", defaultDirectory);
        }

        private static int Clamp(int value, int min, int max)
        {
            return Math.Max(min, Math.Min(max, value));
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            string initialDirectory = outputDirectoryTextBox.Text;
            if (!Directory.Exists(initialDirectory))
                initialDirectory = Environment.CurrentDirectory;

            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Choose the output folder";
                dialog.SelectedPath = initialDirectory;
                dialog.ShowNewFolderButton = true;

                if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    outputDirectoryTextBox.Text = dialog.SelectedPath;
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            string outputDirectory = outputDirectoryTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(outputDirectory))
            {
                FrostyMessageBox.Show("Choose an output folder first", "Export Level", MessageBoxButton.OK);
                return;
            }

            Config.Add("LevelExportTarget", targetComboBox.SelectedIndex);
            Config.Add("LevelExportFormat", formatComboBox.SelectedIndex);
            Config.Add("LevelExportDirectory", outputDirectory);
            Config.Save();

            App.Logger.Log("Level export is not implemented yet");
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}