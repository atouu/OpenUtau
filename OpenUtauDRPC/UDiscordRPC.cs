using Avalonia.Media.Imaging;
using DiscordRPC;
using OpenUtau.Core;
using OpenUtau.Core.Ustx;
using OpenUtau.Core.Doc;

namespace OpenUtauDRPC {
    public class UDiscordRPC : ICmdSubscriber {

        private const string OpenUtauIcon = "https://raw.githubusercontent.com/stakira/OpenUtau/refs/heads/pages/docs/assets/images/openutau.png";
        private const string OpenUtauSite = "https://openutau.com/";

        private int currentTrack = -1;
        private readonly DiscordRpcClient client;
        private CancellationTokenSource? cts;

        public UDiscordRPC() {
            client = new DiscordRpcClient(Preferences.Default.ApplicationId);

            client.Initialize();

            client.SetPresence(new RichPresence() {
                Assets = new Assets() {
                    LargeImageKey = OpenUtauIcon,
                    LargeImageText = "OpenUtau"
                },
                Buttons = [
                    new() { Label = "Visit OpenUtau", Url = OpenUtauSite }
                ]
            });
        }

        private async void UpdateSinger(USinger singer) {
            client.UpdateSmallAsset(OpenUtauIcon, singer.Name);
            _ = Task.Run(async () => {
                var iconUrl = Preferences.Default.SingerIconUrls.GetValueOrDefault(singer.Name);
                if (iconUrl == null) {
                    if (Preferences.Default.EnableImgBB) {
                        try {
                            ResetAvatarUpload();
                            using FileStream fs = File.OpenRead(singer.Avatar);
                            using Bitmap bmp = Bitmap.DecodeToHeight(fs, 50);
                            using MemoryStream png = new MemoryStream();
                            cts?.Token.ThrowIfCancellationRequested();
                            bmp.Save(png, new JpegBitmapEncoderOptions());
                            iconUrl = await ImgBB.Upload(png);
                            cts?.Token.ThrowIfCancellationRequested();

                            Preferences.Default.SingerIconUrls[singer.Name] = iconUrl;
                            Preferences.Save();
                        } catch {
                            client.UpdateSmallAsset(OpenUtauIcon, singer.Name);
                        }
                    }
                }
                client.UpdateSmallAsset(iconUrl ?? OpenUtauIcon, singer.Name);
            });
            UpdateSingerButton(singer.Web);
        }

        private void ResetAvatarUpload() {
            cts?.Cancel();
            cts?.Dispose();
            cts = new();
        }

        private void UpdateSingerButton(string site) {
            if (string.IsNullOrEmpty(site)) {
                client.UpdateButtons([
                    new() { Label = "Visit OpenUtau", Url = OpenUtauSite }
                ]);
            } else {
                client.UpdateButtons([
                    new() { Label = "Visit OpenUtau", Url = OpenUtauSite },
                    new() { Label = "Visit Singer Website", Url = $"{new UriBuilder(site).Uri}" }
                ]);
            }
        }

        private void UpdateProject(UProject project) {
            string name = Path.GetFileName(project.FilePath);
            if (string.IsNullOrEmpty(name)) {
                name = project.name;
            }
            client.UpdateDetails($"In Project: {(name.Length <= 50 ? name : name[..50]+"...")}");
        }

        public void OnNext(UCommand cmd, bool isUndo) {
            var doc = DocManager.Inst.ProjectDoc;
            if (cmd is LoadPartNotification loadPart
                && doc.TryGetPart(loadPart.PartId, out var part))
            {
                currentTrack = part.TrackNo;
                client.UpdateState($"Editing Track {currentTrack + 1} - {part.Name}");
                var singerId = doc.GetTrackByNo(currentTrack)?.SingerId;
                if (string.IsNullOrEmpty(singerId)) {
                    client.UpdateSmallAsset(string.Empty);
                } else {
                    UpdateSinger(SingerManager.Inst.GetSinger(singerId));
                }
            } else if (cmd is TrackChangeSingerCommand singerChange) {
                if (currentTrack != -1 
                    && doc.TryGetTrack(singerChange.TrackId, out var track)
                    && currentTrack == track.TrackNo)
                {
                    if (string.IsNullOrEmpty(track.SingerId)) {
                        client.UpdateSmallAsset(string.Empty);
                    } else {
                        UpdateSinger(SingerManager.Inst.GetSinger(track.SingerId));
                    }
                }
            } else if (cmd is LoadProjectNotification loadProject) {
                var project = MutableProjectBridge.ToMutable(loadProject.Project);
                UpdateProject(project);
                client.UpdateState(null);
                client.UpdateSmallAsset(string.Empty);
            }
        }
    }

}