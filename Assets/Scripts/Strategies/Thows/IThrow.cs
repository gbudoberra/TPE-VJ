using UnityEngine;

public interface IThrow
{
    Granade GranadePrefab { get; }
    float ThrowForce { get; }

    void Throw();
}