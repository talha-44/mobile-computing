using Microsoft.Maui.Controls;
using Microsoft.Maui.Media;
using Microsoft.Maui.Devices;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using assessment2526.Services;
using assessment2526.Models;
using CareerCoach.Models;
using Plugin.Maui.OCR;

namespace assessment2526.ViewModels;

public class CVScannerViewModel : INotifyPropertyChanged
{
    private ImageSource selectedImage;
    private string analysisResult;
    private string cvText;
    private bool isImageCaptured;
    private bool isFileUploaded;
    private string uploadedFileText;
    private byte[] capturedImageBytes;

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

    public bool IsFileUploaded
    {
        get => isFileUploaded;
        set
        {
            isFileUploaded = value;
            OnPropertyChanged();
        }
    }

    public Command TakePhotoCommand { get; }
    public Command PickFileCommand { get; }
    public Command AnalyseTextCommand { get; }
    public Command AnalyseFileCommand { get; }
    public Command AnalysePhotoCommand { get; }

    public CVScannerViewModel()
    {
        TakePhotoCommand = new Command(async () => await TakePhoto());
        PickFileCommand = new Command(async () => await PickFile());
        AnalyseTextCommand = new Command(AnalyseText);
        AnalyseFileCommand = new Command(AnalyseFile);
        AnalysePhotoCommand = new Command(async () => await AnalysePhoto());

        AnalysisResult = "Choose a method: Take Photo, Upload CV File, or Paste CV Text.";
        uploadedFileText = string.Empty;
        capturedImageBytes = Array.Empty<byte>();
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

            await using var stream = await photo.OpenReadAsync();
            capturedImageBytes = await ReadAllBytesAsync(stream);

            SelectedImage = ImageSource.FromStream(() => new MemoryStream(capturedImageBytes));
            IsImageCaptured = true;

            AnalysisResult =
                "📷 Photo captured successfully.\n\n" +
                "Tap 'Analyse Photo' to run OCR and analyse the CV.";
        }
        catch (Exception ex)
        {
            AnalysisResult =
                $"Camera error: {ex.Message}\n\n" +
                "Please use Upload CV File or Paste CV Text.";
        }
    }

    private async Task PickFile()
    {
        try
        {
            var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.Android, new[] { "text/plain" } },
                { DevicePlatform.WinUI, new[] { ".txt" } }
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

            if (!file.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                AnalysisResult =
                    "Only .txt files are supported right now.\n\n" +
                    "For PDF or Word CVs, paste the text manually.";
                return;
            }

            await using var stream = await file.OpenReadAsync();
            using var reader = new StreamReader(stream);
            uploadedFileText = await reader.ReadToEndAsync();

            CVText = uploadedFileText;
            IsFileUploaded = true;

            AnalysisResult =
                "📄 CV file uploaded successfully.\n\n" +
                "Tap 'Analyse Uploaded CV' to process the file.";
        }
        catch (Exception ex)
        {
            AnalysisResult = $"File upload error: {ex.Message}";
        }
    }

    private void AnalyseText()
    {
        if (string.IsNullOrWhiteSpace(CVText))
        {
            AnalysisResult = "Please paste CV text first.";
            return;
        }

        AnalyseCV(CVText);
    }

    private void AnalyseFile()
    {
        if (!IsFileUploaded || string.IsNullOrWhiteSpace(uploadedFileText))
        {
            AnalysisResult = "Please upload a .txt CV file first.";
            return;
        }

        AnalyseCV(uploadedFileText);
    }

    private async Task AnalysePhoto()
    {
        if (!IsImageCaptured || capturedImageBytes == null || capturedImageBytes.Length == 0)
        {
            AnalysisResult = "Please take a photo first.";
            return;
        }

        try
        {
            AnalysisResult = "📷 Running OCR on captured image...";

            await OcrPlugin.Default.InitAsync();

            var ocrResult = await OcrPlugin.Default.RecognizeTextAsync(capturedImageBytes, tryHard: true);

            if (ocrResult == null || !ocrResult.Success)
            {
                AnalysisResult =
                    "OCR could not read text from this image.\n\n" +
                    "Try again with:\n" +
                    "- better lighting\n" +
                    "- straighter CV photo\n" +
                    "- closer camera distance\n" +
                    "- larger text in frame";
                TriggerFeedback();
                return;
            }

            string extractedText = !string.IsNullOrWhiteSpace(ocrResult.AllText)
                ? ocrResult.AllText
                : string.Join(Environment.NewLine, ocrResult.Lines ?? new List<string>());

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                AnalysisResult =
                    "OCR ran successfully but no readable text was found.\n\n" +
                    "Try taking the photo again more clearly.";
                TriggerFeedback();
                return;
            }

            CVText = extractedText;
            AnalysisResult =
                "📷 OCR completed successfully.\n\n" +
                "Extracted text preview:\n" +
                extractedText[..Math.Min(300, extractedText.Length)] +
                (extractedText.Length > 300 ? "..." : "") +
                "\n\nNow analysing CV...";

            AnalyseCV(extractedText);
        }
        catch (Exception ex)
        {
            AnalysisResult =
                $"Photo OCR error: {ex.Message}\n\n" +
                "If the image is unclear, try again or paste the CV text manually.";
        }
    }

    private void AnalyseCV(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            AnalysisResult = "Please provide CV text to analyse.";
            return;
        }

        var storage = new ProfileStorageService();
        var profile = storage.LoadProfile();
        string targetRole = profile?.TargetRole ?? "";

        CVAnalysisResult result = CVAnalysisService.AnalyseText(text, targetRole);

        UpdateProfileSkillsFromCV(result, storage, profile);

        string skillsText = result.Skills.Any()
            ? string.Join(", ", result.Skills)
            : "No clear skills detected";

        string strengthsText = result.Strengths.Any()
            ? string.Join(", ", result.Strengths)
            : "No major strengths detected";

        string missingSkillsText = result.MissingSkills.Any()
            ? string.Join(", ", result.MissingSkills)
            : "No key missing skills detected";

        string recommendationsText = result.Recommendations.Any()
            ? string.Join("\n• ", result.Recommendations)
            : "No recommendations available";

        AnalysisResult =
            $"Study Level: {result.StudyLevel}\n" +
            $"Degree Subject: {result.DegreeSubject}\n" +
            $"Location: {result.Location}\n" +
            $"Education: {result.EducationSummary}\n" +
            $"Work Experience: {result.WorkExperienceSummary}\n" +
            $"Skills Detected: {skillsText}\n" +
            $"Strengths: {strengthsText}\n" +
            $"Missing Skills: {missingSkillsText}\n\n" +
            $"Recommendations:\n• {recommendationsText}\n\n" +
            "🔊 Speaking result aloud...";

        TriggerFeedback();
    }

    private void UpdateProfileSkillsFromCV(CVAnalysisResult result, ProfileStorageService storage, UserProfile? profile)
    {
        if (profile == null)
            return;

        profile.Skills ??= new List<SkillProgress>();

        bool changed = false;

        foreach (var detectedSkill in result.Skills)
        {
            var existingSkill = profile.Skills.FirstOrDefault(s =>
                s.SkillName.Equals(detectedSkill, StringComparison.OrdinalIgnoreCase));

            if (existingSkill == null)
            {
                profile.Skills.Add(new SkillProgress
                {
                    SkillName = detectedSkill,
                    Status = SkillStatus.InProgress,
                    ConfidenceLevel = 2,
                    EstimatedHours = 8
                });

                changed = true;
            }
            else
            {
                if (existingSkill.Status == SkillStatus.NotStarted)
                {
                    existingSkill.Status = SkillStatus.InProgress;
                    changed = true;
                }

                if (existingSkill.ConfidenceLevel == 0)
                {
                    existingSkill.ConfidenceLevel = 2;
                    changed = true;
                }
            }
        }

        if (changed)
        {
            storage.SaveProfile(profile);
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

    private static async Task<byte[]> ReadAllBytesAsync(Stream input)
    {
        using var memoryStream = new MemoryStream();
        await input.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}