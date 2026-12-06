using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BulletPool : MonoBehaviour
{
    public static BulletPool Instance;
    //[SerializeField] private List<GameObject> _bulletPlayer;
    //[SerializeField] private List<GameObject> _bulletEnemy;
    private Dictionary<GameObject, List<GameObject>> _bulletsPool = new Dictionary<GameObject, List<GameObject>>();
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    public GameObject SpawnBullet(GameObject prefabBullet, Vector3 position, Quaternion rotation)
    {
        if (!_bulletsPool.ContainsKey(prefabBullet))
        {
            _bulletsPool[prefabBullet] = new List<GameObject>();
        }

        List<GameObject> pool = _bulletsPool[prefabBullet];
        foreach (GameObject Bullet in pool)
        {
            if (!Bullet.activeInHierarchy)
            {
                Bullet.transform.SetPositionAndRotation(position, rotation);
                Bullet.SetActive(true);
                return Bullet;
            }
        }
        GameObject newBullet = Instantiate(prefabBullet, position, rotation);
        pool.Add(newBullet);
        return newBullet;

    }
    public void DisableBullet(GameObject prefabBullet)
    {
        prefabBullet.SetActive(false);
    }
}
