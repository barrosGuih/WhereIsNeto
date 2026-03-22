using UnityEngine;

public class ItemColetavel : MonoBehaviour
{
    public string nomeDoItem; // Deve ser IGUAL ao nome do arquivo Prefab
    public Sprite iconeDoItem;

    public void Coletar()
    {
        if (InventoryManager.instance.AdicionarItem(nomeDoItem, iconeDoItem))
        {
            Destroy(gameObject);
        }
    }
}