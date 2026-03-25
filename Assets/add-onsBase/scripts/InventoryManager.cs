using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    [Header("Banco de Dados de Itens")]
    public List<GameObject> todosOsPrefabs = new List<GameObject>();

    [Header("Configuração de 4 Slots")]
    public string[] nomesNosSlots = new string[4]; 
    public RawImage[] iconesUI = new RawImage[4]; 
    public RawImage[] indicadoresSelecao = new RawImage[4]; 
    
    [Header("Modelos na Mão (Filhos da Câmera)")]
    public GameObject modeloLanternaNaMao; 
    public GameObject modeloTotemNaMao;
    
    [Header("Nomes de Identificação")]
    public string nomeLanterna = "Lanterna";
    public string nomeTotem = "Totem";

    [Header("Referências")]
    public Transform pontoDeDrop; 
    public int slotAtual = 0; 

    void Awake() { instance = this; }
    void Start() { MudarSlot(0); AtualizarUI(); }

    void Update()
    {   

        if (SimpleEmoteManager.instance != null && SimpleEmoteManager.instance.estaDancando) return;

        if (Input.GetKeyDown(KeyCode.Alpha1)) MudarSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) MudarSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) MudarSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) MudarSlot(3);

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) MudarSlot(slotAtual == 0 ? 3 : slotAtual - 1);
        else if (scroll < 0f) MudarSlot(slotAtual == 3 ? 0 : slotAtual + 1);

        if (Input.GetKeyDown(KeyCode.G)) DroparItemAtual();
    }

    public void MudarSlot(int novoIndex)
    {
        slotAtual = novoIndex;

        for (int i = 0; i < indicadoresSelecao.Length; i++)
            if (indicadoresSelecao[i] != null) indicadoresSelecao[i].enabled = (i == slotAtual);

        AtualizarObjetoNaMao();
    }

    public void AtualizarObjetoNaMao()
    {
        string itemAtivo = GetItemNaMao();

        if (modeloLanternaNaMao != null)
            modeloLanternaNaMao.SetActive(itemAtivo == nomeLanterna);

        if (modeloTotemNaMao != null)
            modeloTotemNaMao.SetActive(itemAtivo == nomeTotem);
    }

    public bool AdicionarItem(string nome, Sprite icone)
    {
        int index = -1;
        if (string.IsNullOrEmpty(nomesNosSlots[slotAtual])) index = slotAtual;
        else {
            for (int i = 0; i < nomesNosSlots.Length; i++)
                if (string.IsNullOrEmpty(nomesNosSlots[i])) { index = i; break; }
        }

        if (index != -1)
        {
            nomesNosSlots[index] = nome;
            if (iconesUI[index] != null) {
                iconesUI[index].texture = icone.texture;
                iconesUI[index].enabled = true;
            }
            AtualizarObjetoNaMao();
            return true;
        }
        return false;
    }

    // --- ESSA É A FUNÇÃO QUE ESTAVA FALTANDO ---
    public void RemoverItemAtual()
    {
        if (string.IsNullOrEmpty(nomesNosSlots[slotAtual])) return;

        Debug.Log("Item consumido: " + nomesNosSlots[slotAtual]);

        nomesNosSlots[slotAtual] = "";
        if (iconesUI[slotAtual] != null) 
            iconesUI[slotAtual].enabled = false;

        // Atualiza para esconder o item da mão (lanterna/totem) se for o caso
        AtualizarObjetoNaMao();
        AtualizarUI();
    }

    void DroparItemAtual()
    {
        string nomeParaDrop = nomesNosSlots[slotAtual];
        if (string.IsNullOrEmpty(nomeParaDrop)) return;

        GameObject prefabParaCriar = todosOsPrefabs.Find(p => p.name == nomeParaDrop);
        if (prefabParaCriar != null)
        {
            // 1. POSIÇÃO: Sobe o ponto de drop 0.5m para garantir que não nasça DENTRO do chão
            Vector3 pos;
            if (pontoDeDrop != null) 
                pos = pontoDeDrop.position + (Vector3.up * 0.2f); 
            else 
                pos = transform.position + (transform.forward * 1.5f) + (Vector3.up * 1.5f);

            GameObject novoItem = Instantiate(prefabParaCriar, pos, Random.rotation);
            novoItem.transform.localScale = prefabParaCriar.transform.localScale;

            Rigidbody rb = novoItem.GetComponent<Rigidbody>();
            if (rb != null) 
            {
                // 2. IMPORTANTE: Reseta velocidades e força colisão contínua
                rb.isKinematic = false; 
                rb.velocity = Vector3.zero;
                
                // Isso faz o Unity checar a colisão a cada milímetro do movimento
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

                // 3. Joga um pouco para frente para não bater no pé do jogador
                rb.AddForce(transform.forward * 3f, ForceMode.Impulse);
            }
        }
        
        RemoverItemAtual();
    }

    public string GetItemNaMao() { return nomesNosSlots[slotAtual]; }

    void AtualizarUI()
    {
        for (int i = 0; i < iconesUI.Length; i++)
            if (iconesUI[i] != null) iconesUI[i].enabled = !string.IsNullOrEmpty(nomesNosSlots[i]);
    }
}