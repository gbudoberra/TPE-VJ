using UnityEngine;

public interface IFactory<T> where T : MonoBehaviour
{
    T Fabricate(T prefab, Transform transform);
    T Fabricate(T prefab, Vector3 position, Quaternion rotation);
    T Fabricate(T prefab, Transform transform, Transform parent);
}