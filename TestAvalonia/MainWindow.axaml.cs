using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Microsoft.Win32.SafeHandles;

namespace TestAvalonia;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
    }

    public void ClickHandler(object sender, RoutedEventArgs e)
    {
        if (sender is ToggleButton toggleButton)
        {
            Console.WriteLine(toggleButton.IsChecked);
        }
    }
}