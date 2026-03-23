using UnityEngine;

public class DoorSystem : MonoBehaviour
{
    [Header("Configurações de Identidade")]
    public string nomeDaPorta = "Porta";

    [Header("Configurações de Tranca")]
    public bool estaTrancada = false;
    public string nomeChaveNecessaria = "Chave";

    [Header("Configurações de Movimento")]
    public float anguloAbertura = 90f;
    public float velocidade = 3f;

    private bool estaAberta = false;
    private Quaternion rFechada;
    private Quaternion rAberta;

    void Start()
    {
        rFechada = transform.localRotation;
        rAberta = Quaternion.Euler(0, anguloAbertura, 0) * rFechada;
    }

    void Update()
    {
        Quaternion alvo = estaAberta ? rAberta : rFechada;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, alvo, Time.deltaTime * velocidade);
    }

    public void TogglePorta()
    {
        if (estaTrancada)
        {
            // Verifica se o item na mão é a chave correta
            if (InventoryManager.instance.GetItemNaMao() == nomeChaveNecessaria)
            {
                estaTrancada = false; // Destranca a porta
                estaAberta = true;    // Abre a porta
                
                // --- AQUI ESTÁ A MUDANÇA ---
                // Manda o inventário destruir a chave que foi usada
                InventoryManager.instance.RemoverItemAtual();
                
                Debug.Log(nomeDaPorta + " destrancada. Chave consumida!");
            }
            else
            {
                Debug.Log("A " + nomeDaPorta + " está trancada. Você precisa da " + nomeChaveNecessaria);
                return;
            }
        }
        else
        {
            // Se já estiver destrancada, apenas abre e fecha normal
            estaAberta = !estaAberta;
        }
    }
}