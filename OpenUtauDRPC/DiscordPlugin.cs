using System.Reflection;
using System.Runtime.Loader;
using OpenUtau.Core;
using OpenUtau.Api;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia;
using Avalonia.Controls;
using OpenUtau.App.Views;
using Avalonia.VisualTree;
using Avalonia.Styling;
using Avalonia.Interactivity;

namespace OpenUtauDRPC {
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class DiscordStartupAttribute : PhonemizerAttribute {
        public DiscordStartupAttribute() : base("", "") {
            DiscordPlugin.Initialize();
        }
    }

    [DiscordStartup]
    public class DiscordPluginLoader : DefaultPhonemizer { }

    public static class DiscordPlugin {
        public static void Initialize() {
            string hookPath = Assembly.GetExecutingAssembly().Location;
            var resolver = new AssemblyDependencyResolver(hookPath);
            AssemblyLoadContext.Default.Resolving += (context, assemblyName) => {
                string? assemblyPath = resolver.ResolveAssemblyToPath(assemblyName);
                return assemblyPath != null ? context.LoadFromAssemblyPath(assemblyPath) : null;
            };

            DocManager.Inst.AddSubscriber(new UDiscordRPC());

            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime) {
                IDisposable? insertMenu = null;
                insertMenu = Window.WindowOpenedEvent.AddClassHandler<Window>((window, _) => {
                    var res = Application.Current.Resources;
                    if (window is MainWindow mainWindow
                        && res.TryGetResource("menu.tools", ThemeVariant.Default, out var outVar)
                        && outVar is string s)
                    {
                        void loaded(object? _1, RoutedEventArgs _2) {
                            var menuItem = mainWindow.GetVisualDescendants()
                                .OfType<MenuItem>()
                                .FirstOrDefault(mi => mi.Header as String == s);
                            var discordRpcSettings = new MenuItem() {
                                Header = "Discord Preferences..."
                            };
                            discordRpcSettings.Click += (_, _) => {
                                var discordPref = new OpenUtauDRPC.Views.PreferencesDialog();
                                discordPref.ShowDialog(mainWindow);
                            };
                            menuItem?.Items.Add(discordRpcSettings);
                            mainWindow.Loaded -= loaded;
                            insertMenu?.Dispose();
                        }
                        mainWindow.Loaded += loaded;
                    }
                });
            }
        }
    }
}