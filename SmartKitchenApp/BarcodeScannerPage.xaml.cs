using SmartKitchenApp.Models;
using SmartKitchenApp.Services;
using ZXing.Net.Maui;

namespace SmartKitchenApp;

public partial class BarcodeScannerPage : ContentPage
{
    private readonly SmartKitchenApiClient _api;
    private ScanMode _scanMode = ScanMode.Add;
    private bool _isProcessing;
    private bool _cameraStarting;
    private bool _scanRequested;

    public BarcodeScannerPage(SmartKitchenApiClient api)
    {
        InitializeComponent();
        _api = api;
        CameraView.Options = new BarcodeReaderOptions
        {
            Formats = BarcodeFormats.All,
            AutoRotate = true,
            Multiple = false
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await StartCameraWhenReadyAsync();
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        await StartCameraWhenReadyAsync();
    }

    private async Task StartCameraWhenReadyAsync()
    {
        if (_cameraStarting || CameraView.IsDetecting)
        {
            return;
        }

        _cameraStarting = true;

        try
        {
            var cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (cameraStatus != PermissionStatus.Granted)
            {
                cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (cameraStatus != PermissionStatus.Granted)
            {
                CameraView.IsDetecting = false;
                StatusLabel.Text = "Camera permission is required. Enable it in your phone settings.";
                return;
            }

            StatusLabel.Text = "Starting camera...";
            await Task.Delay(750);
            CameraView.IsDetecting = false;
            ScanButton.IsEnabled = true;
            StatusLabel.Text = "Press Scan barcode when ready.";
        }
        finally
        {
            _cameraStarting = false;
        }
    }

    protected override void OnDisappearing()
    {
        CameraView.IsDetecting = false;
        ScanButton.IsEnabled = false;
        base.OnDisappearing();
    }

    private void OnScanClicked(object? sender, EventArgs e)
    {
        if (_isProcessing || _scanRequested)
        {
            return;
        }

        _scanRequested = true;
        ScanButton.IsEnabled = false;
        StatusLabel.Text = "Scanning... Hold one barcode inside the frame.";
        CameraView.IsDetecting = true;
    }

    private void OnAddModeClicked(object? sender, EventArgs e)
    {
        _scanMode = ScanMode.Add;
        ModeLabel.Text = "Mode: Add item";
        StatusLabel.Text = "Ready to scan a barcode.";
    }

    private void OnSubtractModeClicked(object? sender, EventArgs e)
    {
        _scanMode = ScanMode.Subtract;
        ModeLabel.Text = "Mode: Subtract item";
        StatusLabel.Text = "Ready to scan a barcode.";
    }

    private async void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        if (_isProcessing)
        {
            return;
        }

        var barcode = e.Results.FirstOrDefault()?.Value;
        if (string.IsNullOrWhiteSpace(barcode))
        {
            return;
        }

        _isProcessing = true;
        _scanRequested = false;
        CameraView.IsDetecting = false;
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            BusyIndicator.IsVisible = true;
            BusyIndicator.IsRunning = true;
            StatusLabel.Text = $"Detected {barcode}. Processing...";
        });

        try
        {
            await _api.ScanAsync(new ScanRequest(barcode, _scanMode));
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                StatusLabel.TextColor = Color.FromArgb("#57774E");
                StatusLabel.Text = _scanMode == ScanMode.Add
                    ? $"Success: barcode {barcode} was added to your groceries."
                    : $"Success: barcode {barcode} was removed from your groceries.";
            });
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                StatusLabel.TextColor = Color.FromArgb("#A85B4F");
                StatusLabel.Text = ex.Message;
            });
        }
        finally
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                BusyIndicator.IsVisible = false;
                BusyIndicator.IsRunning = false;
                _isProcessing = false;
                ScanButton.IsEnabled = true;
            });
        }
    }
}
