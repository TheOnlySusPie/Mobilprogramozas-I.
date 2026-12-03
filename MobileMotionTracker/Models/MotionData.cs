namespace MobileMotionTracker.Models;

/// <summary>
/// A gyorsulásmérő által mért X, Y és Z tengelyirányú gyorsulási értékek (g egységben).
/// </summary>
public class MotionData
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    public MotionData()
    {
    }

    public MotionData(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }
}
