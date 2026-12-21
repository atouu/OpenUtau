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
using OpenUtauDRPC.Controls;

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

            if (Preferences.Default.EnableDiscordRPC) {
                DocManager.Inst.AddSubscriber(new UDiscordRPC());
            }

            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime) {
                Window.LoadedEvent.AddClassHandler<PreferencesDialog>((window, _) => {
                    var listbox = window.FindControl<ListBox>("DrawerList");
                    var listboxItem = new ListBoxItem {
                        Content = "Discord RPC"
                    };
                    listbox?.Items.Add(listboxItem);
                    var carousel = window.FindControl<Carousel>("PageCarousel");
                    carousel?.Items.Add(new PreferencesControl());
                    window.Height += 20;
                });
            }
        }
    }
}