using UnityEngine;

public class FactorySpawner<T> : IFactory<T> where T : MonoBehaviour
{
    public T Fabricate(T prefab, Transform transform) => GameObject.Instantiate(prefab, transform.position, transform.rotation);

    public T Fabricate(T prefab, Transform transform, Transform parent) => GameObject.Instantiate(prefab, transform.position, transform.rotation, parent);
}