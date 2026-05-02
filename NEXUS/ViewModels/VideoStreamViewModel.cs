using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Emgu.CV;


namespace NEXUS.ViewModels;

public partial class VideoStreamViewModel : ObservableObject
{
    [ObservableProperty] 
    private IImage? _videoSource;
    
    [ObservableProperty] 
    private string _userName;
    
    private VideoCapture? _capture;
    private CancellationTokenSource? _cts;
    private int _cameraIndex;
    
    public event Action<VideoStreamViewModel>? OnCloseRequested;
    
    public VideoStreamViewModel(string userName)
    {
        _userName = userName;
    }
    
    public void SetCameraIndex(int cameraIndex)
    {
        _cameraIndex = cameraIndex;
    }
    
    public async Task StartCaptureAsync()
    {
        _capture = new VideoCapture(_cameraIndex);
        
        if (!_capture.IsOpened)
        {
            Console.WriteLine($"Камера {_cameraIndex} не открылась");
            return;
        }
        
        _cts = new CancellationTokenSource();
        
        await Task.Run(async () =>
        {
            while (_capture != null && _capture.IsOpened && !_cts.Token.IsCancellationRequested)
            {
                try
                {
                    using (var frame = new Mat())
                    {
                        _capture.Read(frame);
                        
                        if (!frame.IsEmpty)
                        {
                            var image = ConvertMatToImage(frame);
                            
                            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                            {
                                VideoSource = image;
                            });
                        }
                    }
                    
                    await Task.Delay(33, _cts.Token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка захвата: {ex.Message}");
                    break;
                }
            }
        }, _cts.Token);
    }
    
    private IImage? ConvertMatToImage(Mat mat)
    {
        if (mat == null || mat.IsEmpty) return null;
        
        using (var bitmap = mat.ToBitmap())
        using (var ms = new MemoryStream())
        {
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Position = 0;
            return new Bitmap(ms);
        }
    }
    
    public void StopCapture()
    {
        _cts?.Cancel();
        _capture?.Dispose();
        _capture = null;
    }
    
    [RelayCommand]
    private void Close()
    {
        StopCapture();
        OnCloseRequested?.Invoke(this);
    }
}