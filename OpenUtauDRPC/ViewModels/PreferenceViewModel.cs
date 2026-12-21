using OpenUtau.Core;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace OpenUtauDRPC.ViewModels {

    public partial class PreferencesViewModel : ReactiveObject {
        [Reactive] private string _applicationId;
        public Dictionary<string, string> SingerIconUrls => new(Preferences.Default.SingerIconUrls);
        public IEnumerable<string> Singers => SingerManager.Inst.Singers.Values.Select(v => v.Name);

        [Reactive] private string _selectedSinger;
        [Reactive] private string _selectedSingerIconUrl;
        [Reactive] private string _imgBBApiKey;
        [Reactive] private bool _enableDiscordRPC;
        [Reactive] private bool _enableImgBB;
        [Reactive] private bool _useImgBBApiKey;

        public PreferencesViewModel() {
            _enableDiscordRPC = Preferences.Default.EnableDiscordRPC;
            _enableImgBB = Preferences.Default.EnableImgBB;
            _applicationId = Preferences.Default.ApplicationId;
            _useImgBBApiKey = Preferences.Default.UseImgBBApiKey;
            _imgBBApiKey = Preferences.Default.ImgBBApiKey;

            this.WhenAnyValue(vm => vm.EnableDiscordRPC)
                .Subscribe(enableDiscordRPC => {
                    Preferences.Default.EnableDiscordRPC = enableDiscordRPC;
                    Preferences.Save();
                });
            this.WhenAnyValue(vm => vm.EnableImgBB)
                .Subscribe(enableImgBB => {
                    Preferences.Default.EnableImgBB = enableImgBB;
                    Preferences.Save();
                });
            this.WhenAnyValue(vm => vm.UseImgBBApiKey)
                .Subscribe(useImgBBApiKey => {
                    Preferences.Default.UseImgBBApiKey = useImgBBApiKey;
                    Preferences.Save();
                });
            this.WhenAnyValue(vm => vm.ImgBBApiKey)
                .Subscribe(imgBBApiKey => {
                    Preferences.Default.ImgBBApiKey = imgBBApiKey;
                    Preferences.Save();
                });
            this.WhenAnyValue(vm => vm.ApplicationId)
                .Subscribe(applicationId => {
                    Preferences.Default.ApplicationId = applicationId;
                    Preferences.Save();
                });
        }

        public void Add() {
            Preferences.Default.SingerIconUrls[SelectedSinger] = SelectedSingerIconUrl;
            Preferences.Save();
            this.RaisePropertyChanged(nameof(SingerIconUrls));
        }

        public void Delete(object key) {
            Preferences.Default.SingerIconUrls.Remove((string) key);
            Preferences.Save();
            this.RaisePropertyChanged(nameof(SingerIconUrls));
        }
    }
}