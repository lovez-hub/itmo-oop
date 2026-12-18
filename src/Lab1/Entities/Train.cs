namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public class Train : ITrain
{
    public double Speed { get; private set; }

    public double Time { get; private set; }

    private double Weight { get; }

    private double Acceleration { get; set; }

    private double Force { get; set; }

    private double Accuracy { get; }

    private double MaxAllowedForce { get; }

    public Train(double weight, double maxAllowedForce, double accuracy)
    {
        if (!double.IsFinite(weight) || weight <= 0)
            throw new ArgumentOutOfRangeException(nameof(weight));
        if (!double.IsFinite(accuracy) || accuracy <= 0)
            throw new ArgumentOutOfRangeException(nameof(accuracy));
        if (!double.IsFinite(maxAllowedForce) || maxAllowedForce < 0)
            throw new ArgumentOutOfRangeException(nameof(maxAllowedForce));

        Weight = weight;
        MaxAllowedForce = maxAllowedForce;
        Accuracy = accuracy;
        Speed = 0;
        Acceleration = 0;
        Force = 0;
    }

    public void ResetForce()
    {
        Force = 0;
    }

    public void ResetAcceleration()
    {
        Acceleration = 0;
    }

    public bool TryApplyForce(double force)
    {
        if (!double.IsFinite(force) || Math.Abs(force) > MaxAllowedForce || !double.IsFinite(force / Weight))
        {
            return false;
        }

        Force = force;
        Acceleration = Force / Weight;
        return true;
    }

    public void CalculateTime(double distance)
    {
        if (!double.IsFinite(distance) || distance < 0)
            throw new ArgumentOutOfRangeException(nameof(distance));

        double delta = Acceleration * Accuracy;
        double rounded = Math.Round(delta, 1);
        double velocityStep = rounded == 0 ? delta : rounded;
        while (distance > 0)
        {
            double nextSpeed = Speed + velocityStep;
            double remaining = distance - (nextSpeed * Accuracy);
            if (nextSpeed <= 0 || !double.IsFinite(nextSpeed) || remaining >= distance)
            {
                Time = -1;
                return;
            }

            Speed = nextSpeed;
            Time += Accuracy;
            distance = remaining;
        }
    }
}