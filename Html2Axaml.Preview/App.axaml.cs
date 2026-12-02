using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Controls;
using System.IO;
using System;

namespace Html2Axaml.Preview;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            try
            {
                string xaml = File.ReadAllText(desktop.Args![0]);
                desktop.MainWindow = (Window)AvaloniaRuntimeXamlLoader.Load(xaml);
            }
            catch (Exception exc) //Cuando ocurre un error lo muestra en una ventana
            {
                desktop.MainWindow = new Window
                {
                    Title = "Error",
                    Width = 800,
                    Height = 600,
                    Content = new ScrollViewer
                    {
                        Content = new TextBlock
                        {
                            Text = exc.ToString(),
                            TextWrapping = Avalonia.Media.TextWrapping.Wrap,
                            Margin = new Thickness(10)
                        }
                    }
                };
            }
        }

        base.OnFrameworkInitializationCompleted();
    }
}