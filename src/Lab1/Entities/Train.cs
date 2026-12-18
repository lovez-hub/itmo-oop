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
        if (CheckMaxAllowedForce(force))
        {
            return false;
        }

        Force = force;
        Acceleration = Force / Weight;
        return true;
    }

    public void CalculateTime(double distance)
    {
        if (Speed == 0 && Acceleration == 0)
        {
            Time = -1;
            return;
        }

        while (distance > 0)
        {
            Speed += Math.Round(Acceleration * Accuracy, 1);
            if (Speed < 0)
            {
                Time = -1;
                return;
            }

            double traveledDistance = Speed * Accuracy;
            distance -= traveledDistance;
            if (distance <= 0)
                break;

            Time += Accuracy;
        }
    }

    private bool CheckMaxAllowedForce(double force)
    {
        return force > MaxAllowedForce;
    }
}