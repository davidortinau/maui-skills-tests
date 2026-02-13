using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TestSpeechToText.Services;

namespace TestSpeechToText.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ISpeechRecognitionService _speechService;
    private CancellationTokenSource? _voiceCts;

    [ObservableProperty] 
    private bool _isRecording;
    
    [ObservableProperty] 
    private string _voiceTranscript = string.Empty;
    
    [ObservableProperty] 
    private string _partialTranscript = string.Empty;
    
    [ObservableProperty] 
    private SpeechRecognitionState _voiceState;
    
    [ObservableProperty] 
    private string _statusMessage = "Tap the microphone button to start speaking";

    public string RecordButtonText => IsRecording ? "🛑 Stop" : "🎤 Start Recording";

    public MainViewModel(ISpeechRecognitionService speechService)
    {
        _speechService = speechService;
        _speechService.StateChanged += (_, state) => 
        {
            VoiceState = state;
            StatusMessage = state switch
            {
                SpeechRecognitionState.Idle => "Tap the microphone button to start speaking",
                SpeechRecognitionState.Listening => "Listening... Speak now!",
                SpeechRecognitionState.Processing => "Processing...",
                SpeechRecognitionState.Error => "An error occurred",
                _ => StatusMessage
            };
        };
    }

    [RelayCommand]
    private async Task ToggleRecordingAsync()
    {
        if (IsRecording)
            await StopRecordingAsync();
        else
            await StartRecordingAsync();
    }

    private async Task StartRecordingAsync()
    {
        StatusMessage = "Requesting permissions...";
        
        if (!await _speechService.RequestPermissionsAsync())
        {
            StatusMessage = "Microphone or speech permission denied. Please enable in Settings.";
            return;
        }

        _voiceCts = new CancellationTokenSource();
        IsRecording = true;
        OnPropertyChanged(nameof(RecordButtonText));
        PartialTranscript = string.Empty;
        VoiceState = SpeechRecognitionState.Listening;
        StatusMessage = "Listening... Speak now!";
        
        _speechService.PartialResultReceived += OnPartialResult;
        _ = ListenLoopAsync();
    }

    private async Task ListenLoopAsync()
    {
        try
        {
            while (IsRecording && !(_voiceCts?.IsCancellationRequested ?? true))
            {
                var result = await _speechService.StartListeningAsync(_voiceCts?.Token ?? default);
                if (result.Success && !string.IsNullOrWhiteSpace(result.Transcript))
                {
                    // Append to full transcript
                    if (!string.IsNullOrEmpty(VoiceTranscript))
                        VoiceTranscript += " ";
                    VoiceTranscript += result.Transcript;
                    PartialTranscript = string.Empty;
                }
                if (IsRecording) await Task.Delay(100);
            }
        }
        catch (OperationCanceledException) { }
        finally
        {
            _speechService.PartialResultReceived -= OnPartialResult;
            IsRecording = false;
            OnPropertyChanged(nameof(RecordButtonText));
            VoiceState = SpeechRecognitionState.Idle;
            StatusMessage = "Recording stopped";
        }
    }

    private async Task StopRecordingAsync()
    {
        _voiceCts?.Cancel();
        await _speechService.StopListeningAsync();
        _speechService.PartialResultReceived -= OnPartialResult;
        IsRecording = false;
        OnPropertyChanged(nameof(RecordButtonText));
        VoiceState = SpeechRecognitionState.Idle;
        StatusMessage = "Recording stopped";
    }

    private void OnPartialResult(object? sender, string text)
    {
        PartialTranscript = text;
    }

    [RelayCommand]
    private void ClearTranscript()
    {
        VoiceTranscript = string.Empty;
        PartialTranscript = string.Empty;
        StatusMessage = "Transcript cleared";
    }
}
