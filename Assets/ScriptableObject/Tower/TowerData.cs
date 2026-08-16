using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Scriptable Objects/TowerData")]
public class TowerData : ScriptableObject
{
    public string towerName;
    public int price;
    public Sprite icon;
    public float range;
    public float shootRate;
    public float projectileSpeed;//speed of bullet
    public float projectileDuration;
    public float projectileSize;
    public float damage;
}
