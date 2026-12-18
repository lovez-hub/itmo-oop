namespace Itmo.ObjectOrientedProgramming.Lab1.Entities;

public interface ITrain
{
    void ResetForce();

    void ResetAcceleration();

    bool TryApplyForce(double force);

    void CalculateTime(double distance);
}