using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using MobileMotionTracker.Models;

namespace MobileMotionTracker.ViewModels;

/// <summary>
/// A főoldal adatait, állapotait, szenzorkezelését és számításait kezelő ViewModel.
/// </summary>
public class MainViewModel : INotifyPropertyChanged
{
    private const string Placeholder = "–";

    private MotionData _currentMotionData = new();

    // Helymeghatározás mezők
    private string _latitudeText = Placeholder;
    private string _longitudeText = Placeholder;
    private string _locationStatus = "Még nincs lekérdezés";
    private bool _isLocationBusy;

    // Gyorsulásmérő mezők
    private bool _isAccelerometerEnabled;
    private string _accelXText = Placeholder;
    private string _accelYText = Placeholder;
    private string _accelZText = Placeholder;
    private string _accelerationMagnitudeText = $"{Placeholder} g";
    private string _motionState = Placeholder;
    private string _accelerometerStatus = string.Empty;

    // Iránytű mezők
    private bool _isCompassEnabled;
    private string _compassHeadingText = $"{Placeholder} °";
    private string _compassDirectionText = Placeholder;
    private double _compassHeadingDegrees;
    private string _compassStatus = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        CheckSensorSupport();
    }

    public MotionData CurrentMotionData
    {
        get => _currentMotionData;
        private set => SetProperty(ref _currentMotionData, value);
    }

    #region Helymeghatározás tulajdonságok

    public string LatitudeText
    {
        get => _latitudeText;
        private set => SetProperty(ref _latitudeText, value);
    }

    public string LongitudeText
    {
        get => _longitudeText;
        private set => SetProperty(ref _longitudeText, value);
    }

    public string LocationStatus
    {
        get => _locationStatus;
        private set => SetProperty(ref _locationStatus, value);
    }

    public bool IsLocationBusy
    {
        get => _isLocationBusy;
        private set
        {
            if (SetProperty(ref _isLocationBusy, value))
            {
                OnPropertyChanged(nameof(IsLocationNotBusy));
            }
        }
    }

    public bool IsLocationNotBusy => !IsLocationBusy;

    #endregion

    #region Gyorsulásmérő tulajdonságok

    public bool IsAccelerometerEnabled
    {
        get => _isAccelerometerEnabled;
        set
        {
            if (SetProperty(ref _isAccelerometerEnabled, value))
            {
                ToggleAccelerometer(value);
            }
        }
    }

    public string AccelXText
    {
        get => _accelXText;
        private set => SetProperty(ref _accelXText, value);
    }

    public string AccelYText
    {
        get => _accelYText;
        private set => SetProperty(ref _accelYText, value);
    }

    public string AccelZText
    {
        get => _accelZText;
        private set => SetProperty(ref _accelZText, value);
    }

    public string AccelerationMagnitudeText
    {
        get => _accelerationMagnitudeText;
        private set => SetProperty(ref _accelerationMagnitudeText, value);
    }

    public string MotionState
    {
        get => _motionState;
        private set => SetProperty(ref _motionState, value);
    }

    public string AccelerometerStatus
    {
        get => _accelerometerStatus;
        private set
        {
            if (SetProperty(ref _accelerometerStatus, value))
            {
                OnPropertyChanged(nameof(HasAccelerometerStatus));
            }
        }
    }

    public bool HasAccelerometerStatus => !string.IsNullOrEmpty(AccelerometerStatus);

    #endregion

    #region Iránytű tulajdonságok

    public bool IsCompassEnabled
    {
        get => _isCompassEnabled;
        set
        {
            if (SetProperty(ref _isCompassEnabled, value))
            {
                ToggleCompass(value);
            }
        }
    }

    public string CompassHeadingText
    {
        get => _compassHeadingText;
        private set => SetProperty(ref _compassHeadingText, value);
    }

    public string CompassDirectionText
    {
        get => _compassDirectionText;
        private set => SetProperty(ref _compassDirectionText, value);
    }

    public double CompassHeadingDegrees
    {
        get => _compassHeadingDegrees;
        private set => SetProperty(ref _compassHeadingDegrees, value);
    }

    public string CompassStatus
    {
        get => _compassStatus;
        private set
        {
            if (SetProperty(ref _compassStatus, value))
            {
                OnPropertyChanged(nameof(HasCompassStatus));
            }
        }
    }

    public bool HasCompassStatus => !string.IsNullOrEmpty(CompassStatus);

    #endregion

    #region Műveletek

    public async Task GetLocationAsync()
    {
        if (IsLocationBusy)
        {
            return;
        }

        IsLocationBusy = true;
        LocationStatus = "Helyzet lekérdezése folyamatban...";

        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
            {
                LocationStatus = "Helymeghatározási engedély megtagadva.";
                return;
            }

            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            Location? location = await Geolocation.Default.GetLocationAsync(request);

            if (location is null)
            {
                LocationStatus = "A helyzetadat jelenleg nem érhető el.";
                return;
            }

            LatitudeText = location.Latitude.ToString("F4", CultureInfo.InvariantCulture);
            LongitudeText = location.Longitude.ToString("F4", CultureInfo.InvariantCulture);
            LocationStatus = "Helymeghatározás sikeres";
        }
        catch (FeatureNotSupportedException)
        {
            LocationStatus = "A helymeghatározás nem támogatott ezen az eszközön.";
        }
        catch (FeatureNotEnabledException)
        {
            LocationStatus = "A helymeghatározás ki van kapcsolva az eszközön.";
        }
        catch (PermissionException)
        {
            LocationStatus = "Hiányzik a helymeghatározási engedély.";
        }
        catch (Exception ex)
        {
            LocationStatus = $"Hiba a helymeghatározás során: {ex.Message}";
        }
        finally
        {
            IsLocationBusy = false;
        }
    }

    public void StopSensors()
    {
        if (IsAccelerometerEnabled)
        {
            IsAccelerometerEnabled = false;
        }

        if (IsCompassEnabled)
        {
            IsCompassEnabled = false;
        }
    }

    #endregion

    #region Szenzorkezelés és számítások

    private void CheckSensorSupport()
    {
        try
        {
            if (!Accelerometer.Default.IsSupported)
            {
                AccelerometerStatus = "A gyorsulásmérő nem támogatott ezen az eszközön.";
            }
        }
        catch
        {
            AccelerometerStatus = "A gyorsulásmérő állapota nem ellenőrizhető.";
        }

        try
        {
            if (!Compass.Default.IsSupported)
            {
                CompassStatus = "Az iránytű nem támogatott ezen az eszközön.";
            }
        }
        catch
        {
            CompassStatus = "Az iránytű nem támogatott ezen az eszközön.";
        }
    }

    private void ToggleAccelerometer(bool enable)
    {
        if (enable)
        {
            try
            {
                if (!Accelerometer.Default.IsSupported)
                {
                    AccelerometerStatus = "A gyorsulásmérő nem támogatott ezen az eszközön.";
                    ResetSwitchOff(() =>
                    {
                        _isAccelerometerEnabled = false;
                        OnPropertyChanged(nameof(IsAccelerometerEnabled));
                    });
                    return;
                }

                AccelerometerStatus = string.Empty;
                Accelerometer.Default.ReadingChanged -= OnAccelerometerReadingChanged;
                Accelerometer.Default.ReadingChanged += OnAccelerometerReadingChanged;

                if (!Accelerometer.Default.IsMonitoring)
                {
                    Accelerometer.Default.Start(SensorSpeed.UI);
                }
            }
            catch (Exception ex)
            {
                AccelerometerStatus = $"A gyorsulásmérő nem indítható: {ex.Message}";
                ResetSwitchOff(() =>
                {
                    _isAccelerometerEnabled = false;
                    OnPropertyChanged(nameof(IsAccelerometerEnabled));
                });
            }
        }
        else
        {
            try
            {
                Accelerometer.Default.ReadingChanged -= OnAccelerometerReadingChanged;
                if (Accelerometer.Default.IsMonitoring)
                {
                    Accelerometer.Default.Stop();
                }
            }
            catch
            {
                // Leállításkor az esetleges platformhiba figyelmen kívül hagyható, az utolsó mért értékek megmaradnak.
            }
        }
    }

    private void OnAccelerometerReadingChanged(object? sender, AccelerometerChangedEventArgs e)
    {
        var vec = e.Reading.Acceleration;
        double x = vec.X;
        double y = vec.Y;
        double z = vec.Z;

        double magnitude = Math.Sqrt((x * x) + (y * y) + (z * z));
        double delta = Math.Abs(magnitude - 1.0);
        string state = ClassifyMotionState(delta);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            CurrentMotionData = new MotionData(x, y, z);
            AccelXText = $"{x.ToString("F2", CultureInfo.InvariantCulture)} g";
            AccelYText = $"{y.ToString("F2", CultureInfo.InvariantCulture)} g";
            AccelZText = $"{z.ToString("F2", CultureInfo.InvariantCulture)} g";
            AccelerationMagnitudeText = $"{magnitude.ToString("F2", CultureInfo.InvariantCulture)} g";
            MotionState = state;
        });
    }

    private void ToggleCompass(bool enable)
    {
        if (enable)
        {
            try
            {
                if (!Compass.Default.IsSupported)
                {
                    CompassStatus = "Az iránytű nem támogatott ezen az eszközön.";
                    ResetSwitchOff(() =>
                    {
                        _isCompassEnabled = false;
                        OnPropertyChanged(nameof(IsCompassEnabled));
                    });
                    return;
                }

                CompassStatus = string.Empty;
                Compass.Default.ReadingChanged -= OnCompassReadingChanged;
                Compass.Default.ReadingChanged += OnCompassReadingChanged;

                if (!Compass.Default.IsMonitoring)
                {
                    Compass.Default.Start(SensorSpeed.UI);
                }
            }
            catch
            {
                CompassStatus = "Az iránytű nem támogatott ezen az eszközön.";
                ResetSwitchOff(() =>
                {
                    _isCompassEnabled = false;
                    OnPropertyChanged(nameof(IsCompassEnabled));
                });
            }
        }
        else
        {
            try
            {
                Compass.Default.ReadingChanged -= OnCompassReadingChanged;
                if (Compass.Default.IsMonitoring)
                {
                    Compass.Default.Stop();
                }
            }
            catch
            {
                // Leállításkor az utolsó irányérték látható marad.
            }
        }
    }

    private void OnCompassReadingChanged(object? sender, CompassChangedEventArgs e)
    {
        var (roundedDegrees, normalizedDegrees, direction) = ParseCompassHeading(e.Reading.HeadingMagneticNorth);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            CompassHeadingDegrees = normalizedDegrees;
            CompassHeadingText = $"{roundedDegrees}°";
            CompassDirectionText = direction;
        });
    }

    public static string ClassifyMotionState(double delta)
    {
        if (delta < 0.15)
        {
            return "Nyugalomban";
        }

        if (delta < 0.50)
        {
            return "Enyhe mozgás";
        }

        return "Erős mozgás";
    }

    public static (int RoundedDegrees, double NormalizedDegrees, string CardinalDirection) ParseCompassHeading(double headingMagneticNorth)
    {
        double normalized = ((headingMagneticNorth % 360.0) + 360.0) % 360.0;
        int rounded = (int)Math.Round(normalized, MidpointRounding.AwayFromZero) % 360;

        string direction = normalized switch
        {
            >= 337.5 or < 22.5 => "Észak",
            >= 22.5 and < 67.5 => "Északkelet",
            >= 67.5 and < 112.5 => "Kelet",
            >= 112.5 and < 157.5 => "Délkelet",
            >= 157.5 and < 202.5 => "Dél",
            >= 202.5 and < 247.5 => "Délnyugat",
            >= 247.5 and < 292.5 => "Nyugat",
            _ => "Északnyugat"
        };

        return (rounded, normalized, direction);
    }

    private static void ResetSwitchOff(Action resetAction)
    {
        MainThread.BeginInvokeOnMainThread(resetAction);
    }

    #endregion

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
