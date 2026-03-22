using UnityEngine;

[CreateAssetMenu(fileName = "Novo Item", menuName = "Inventario/Item")]
public class ItemData : ScriptableObject
{
    public string nomeItem;
    public Sprite icone;
    public GameObject prefabNoMundo; // O arquivo do modelo 3D (Prefab)
}