using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using OpenUtauDRPC.ViewModels;

namespace OpenUtauDRPC.Controls {
    public partial class PreferencesControl : UserControl {
        public PreferencesControl() {
            DataContext = new PreferencesViewModel();
            AvaloniaXamlLoader.Load(this);
        }
    }
}
