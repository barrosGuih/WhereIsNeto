using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    public bool trancada = false;
    public string nomeDaChave = "Chave"; // Digite o nome exato aqui
    public float anguloAbertura = 90f;
    
    private bool aberta = false;
    private Quaternion rFechada;
    private Quaternion rAberta;

    void Start()
    {
        rFechada = transform.localRotation;
        rAberta = Quaternion.Euler(0, anguloAbertura, 0) * rFechada;
    }

    void Update()
    {
        Quaternion alvo = aberta ? rAberta : rFechada;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, alvo, Time.deltaTime * 5f);
    }

    public void Interagir()
    {
        if (trancada)
        {
            if (InventoryManager.instance.GetItemNaMao() == nomeDaChave)
            {
                trancada = false;
                Debug.Log("Porta Destrancada!");
            }
            else
            {
                Debug.Log("Você precisa da " + nomeDaChave);
                return;
            }
        }
        aberta = !aberta;
    }
}