using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;
using Microsoft.Maui.Devices;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using assessment2526.Services;
using assessment2526.Models;

namespace assessment2526.ViewModels;

public class CVScannerViewModel : INotifyPropertyChanged
{
    private ImageSource selectedImage;
    private string analysisResult;
    private string cvText;
    private bool isImageCaptured;

    public ImageSource SelectedImage
    {
        get => selectedImage;
        set
        {
            selectedImage = value;
            OnPropertyChanged();
        }
    }

    public string AnalysisResult
    {
        get => analysisResult;
        set
        {
            analysisResult = value;
            OnPropertyChanged();
        }
    }

    public string CVText
    {
        get => cvText;
        set
        {
            cvText = value;
            OnPropertyChanged();
        }
    }

    public bool IsImageCaptured
    {
        get => isImageCaptured;
        set
        {
            isImageCaptured = value;
            OnPropertyChanged();
        }
    }

    public Command TakePhotoCommand { get; }
    public Command AnalyseCommand { get; }
    public Command PickFileCommand { get; }

    public CVScannerViewModel()
    {
        TakePhotoCommand = new Command(async () => await TakePhoto());
        AnalyseCommand = new Command(() => AnalyseCV(CVText));
        PickFileCommand = new Command(async () => await PickFile());

        AnalysisResult = "Choose a method: Take Photo, Upload CV File, or Paste CV Text.";
    }

    private async Task TakePhoto()
    {
        try
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();

            if (status != PermissionStatus.Granted)
            {
                AnalysisResult = "Camera permission denied. Please allow camera access.";
                return;
            }

            if (!MediaPicker.Default.IsCaptureSupported)
            {
                AnalysisResult =
                    "Camera is not supported on this device or emulator.\n\n" +
                    "Use Upload CV File or Paste CV Text instead.";
                return;
            }

            var photo = await MediaPicker.CapturePhotoAsync();

            if (photo == null)
            {
                AnalysisResult = "No photo was captured.";
                return;
            }

            var stream = await photo.OpenReadAsync();
            SelectedImage = ImageSource.FromStream(() => stream);
            IsImageCaptured = true;

            AnalysisResult =
                "📷 Photo captured successfully.\n\n" +
                "If the emulator image looks distorted, that is usually an emulator camera issue.\n" +
                "For reliable CV analysis right now, use Upload CV File or Paste CV Text.\n\n" +
                "Image OCR can be added next.";
        }
        catch (Exception ex)
        {
            AnalysisResult =
                $"Camera error: {ex.Message}\n\n" +
                "Please use Upload CV File or paste CV text manually.";
        }
    }

    private void AnalyseCV(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            if (IsImageCaptured)
            {
                AnalysisResult =
                    "An image has been captured, but image-to-text OCR is not implemented yet.\n\n" +
                    "For now, paste CV text or upload a .txt file for analysis.";
                return;
            }

            AnalysisResult = "Please paste CV text first, then tap Analyse CV.";
            return;
        }

        CVAnalysisResult result = CVAnalysisService.AnalyseText(text);

        string skillsText = result.Skills.Any()
            ? string.Join(", ", result.Skills)
            : "No clear skills detected";

        string recommendationsText = result.Recommendations.Any()
            ? string.Join("\n- ", result.Recommendations)
            : "No recommendations available";

        AnalysisResult =
            $"Study Level: {result.StudyLevel}\n" +
            $"Degree Subject: {result.DegreeSubject}\n" +
            $"Location: {result.Location}\n" +
            $"Education: {result.EducationSummary}\n" +
            $"Work Experience: {result.WorkExperienceSummary}\n" +
            $"Skills Detected: {skillsText}\n\n" +
            $"Recommendations:\n- {recommendationsText}\n\n" +
            $"🔊 Speaking result aloud...";

        TriggerFeedback();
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
            {
                AnalysisResult = "No file selected.";
                return;
            }

            if (file.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                var text = await File.ReadAllTextAsync(file.FullPath);
                CVText = text;
                AnalyseCV(CVText);
            }
            else
            {
                AnalysisResult =
                    "Only .txt files are currently supported for direct text reading.\n\n" +
                    "For PDF or Word CVs, paste the text manually for now.";
            }
        }
        catch (Exception ex)
        {
            AnalysisResult = $"File upload error: {ex.Message}";
        }
    }

    private async void TriggerFeedback()
    {
        try
        {
            for (int i = 0; i < 2; i++)
            {
                Vibration.Default.Vibrate(TimeSpan.FromMilliseconds(200));
                await Task.Delay(250);
            }
        }
        catch
        {
        }

        try
        {
            await TextToSpeech.Default.SpeakAsync("CV analysis completed.");
        }
        catch
        {
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}