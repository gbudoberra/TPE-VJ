using UnityEngine;

public class FactorySpawner<T> : IFactory<T> where T : MonoBehaviour
{
    public T Fabricate(T prefab, Transform transform) => GameObject.Instantiate(prefab, transform.position, transform.rotation);

    public T Fabricate(T prefab, Vector3 position, Quaternion rotation) => GameObject.Instantiate(prefab, position, rotation);

    public T Fabricate(T prefab, Transform transform, Transform parent) => GameObject.Instantiate(prefab, transform.position, transform.rotation, parent);
    public T Fabricate(T prefab, Vector3 position, Transform parent) => GameObject.Instantiate(prefab, position, Quaternion.identity, parent);
}