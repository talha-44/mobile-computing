using assessment2526.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Media;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace assessment2526.ViewModels;

public class CVScannerViewModel : INotifyPropertyChanged
{
    private ImageSource selectedImage;
    private string analysisResult;
    private string cvText;

    public ImageSource SelectedImage
    {
        get => selectedImage;
        set { selectedImage = value; OnPropertyChanged(); }
    }

    public string AnalysisResult
    {
        get => analysisResult;
        set { analysisResult = value; OnPropertyChanged(); }
    }

    public string CVText
    {
        get => cvText;
        set { cvText = value; OnPropertyChanged(); }
    }

    public Command TakePhotoCommand { get; }
    public Command PickPhotoCommand { get; }
    public Command AnalyseCommand { get; }
    public Command PickFileCommand { get; }

    public CVScannerViewModel()
    {
        TakePhotoCommand = new Command(async () => await TakePhoto());
        PickPhotoCommand = new Command(async () => await PickPhoto());
        AnalyseCommand = new Command(() => AnalyseCV(CVText));
        PickFileCommand = new Command(async () => await PickFile());
    }

    private async Task TakePhoto()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();

            if (status != PermissionStatus.Granted)
            {
                AnalysisResult = "Camera permission denied.";
                return;
            }

            if (!MediaPicker.Default.IsCaptureSupported)
            {
                AnalysisResult = "Camera not supported on this device.";
                return;
            }

            var photo = await MediaPicker.CapturePhotoAsync();

            if (photo == null)
                return;

            var stream = await photo.OpenReadAsync();
            SelectedImage = ImageSource.FromStream(() => stream);

            AnalyseCV(CVText);
        }
        catch (Exception ex)
        {
            AnalysisResult = $"Error: {ex.Message}";
        }
    }

    private async Task PickPhoto()
    {
        try
        {
            var photo = await MediaPicker.PickPhotoAsync();

            if (photo == null)
                return;

            var stream = await photo.OpenReadAsync();
            SelectedImage = ImageSource.FromStream(() => stream);

            AnalyseCV(CVText);
        }
        catch (Exception ex)
        {
            AnalysisResult = $"Error: {ex.Message}";
        }
    }

    private async void AnalyseCV(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            AnalysisResult = "⚠ Please enter CV text to analyse.";
            return;
        }

        text = text.ToLower();

        if (text.Contains("final year"))
        {
            CVAnalysisService.DetectedLevel = "Final Year";

            AnalysisResult =
            "🎯 Final Year Detected\n\n" +
            "Focus on:\n- Projects\n- Job Applications\n- Interview Prep";
        }
        else if (text.Contains("second year"))
        {
            CVAnalysisService.DetectedLevel = "Second Year";

            AnalysisResult =
            "📚 Second Year Detected\n\n" +
            "Focus on:\n- Learning Core Skills\n- Building Portfolio";
        }
        else
        {
            CVAnalysisService.DetectedLevel = "Unknown";

            AnalysisResult = "⚠ Could not detect level.";
        }

        Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(300));
        await TextToSpeech.Default.SpeakAsync(AnalysisResult);
    }

    private async Task PickFile()
    {
        try
        {
            var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.Android, new[] { "*/*" } },
                { DevicePlatform.WinUI, new[] { "*" } }
            });

            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select CV File",
                FileTypes = customFileType
            });

            if (file == null)
                return;

            if (file.FileName.EndsWith(".txt"))
            {
                var text = await File.ReadAllTextAsync(file.FullPath);
                CVText = text;
                AnalyseCV(CVText);
            }
            else
            {
                AnalysisResult = "⚠ Upload .txt file or paste text manually.";
            }
        }
        catch (Exception ex)
        {
            AnalysisResult = $"Error: {ex.Message}";
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}