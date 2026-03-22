using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    [Header("Banco de Dados de Itens")]
    [Tooltip("Arraste os arquivos AZUIS (Prefabs) da pasta Assets para esta lista.")]
    public List<GameObject> todosOsPrefabs = new List<GameObject>();

    [Header("Configuração de 4 Slots")]
    public string[] nomesNosSlots = new string[4]; 
    public RawImage[] iconesUI = new RawImage[4]; // Onde aparece a foto do item
    public RawImage[] indicadoresSelecao = new RawImage[4]; // Seus RawImages de borda/seleção
    
    [Header("Referências do Player")]
    public Transform pontoDeDrop; // Objeto vazio na frente do Player
    public int slotAtual = 0; 

    void Awake() 
    { 
        instance = this; 
    }

    void Start() 
    { 
        // Inicia selecionando o primeiro slot
        MudarSlot(0); 
        AtualizarUI(); 
    }

    void Update()
    {
        // --- SELEÇÃO PELOS NÚMEROS (1 a 4) ---
        if (Input.GetKeyDown(KeyCode.Alpha1)) MudarSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) MudarSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) MudarSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) MudarSlot(3);

        // --- SELEÇÃO PELO SCROLL DO MOUSE ---
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) // Scroll para cima
        {
            int anterior = slotAtual - 1;
            if (anterior < 0) anterior = 3; 
            MudarSlot(anterior);
        }
        else if (scroll < 0f) // Scroll para baixo
        {
            int proximo = slotAtual + 1;
            if (proximo > 3) proximo = 0; 
            MudarSlot(proximo);
        }

        // --- TECLA G PARA DROPAR ---
        if (Input.GetKeyDown(KeyCode.G))
        {
            DroparItemAtual();
        }
    }

    public void MudarSlot(int novoIndex)
    {
        slotAtual = novoIndex;

        // Liga o indicador (borda) do slot atual e desliga os outros
        for (int i = 0; i < indicadoresSelecao.Length; i++)
        {
            if (indicadoresSelecao[i] != null)
            {
                indicadoresSelecao[i].enabled = (i == slotAtual);
            }
        }
    }

    public bool AdicionarItem(string nome, Sprite icone)
    {
        // 1. Tenta colocar no slot que o player está segurando agora (se estiver vazio)
        if (string.IsNullOrEmpty(nomesNosSlots[slotAtual]))
        {
            PreencherSlot(slotAtual, nome, icone);
            return true;
        }

        // 2. Se o atual estiver cheio, procura o próximo vazio
        for (int i = 0; i < nomesNosSlots.Length; i++)
        {
            if (string.IsNullOrEmpty(nomesNosSlots[i]))
            {
                PreencherSlot(i, nome, icone);
                return true;
            }
        }

        Debug.Log("Inventário cheio!");
        return false;
    }

    void PreencherSlot(int i, string nome, Sprite icone)
    {
        nomesNosSlots[i] = nome;
        if (iconesUI[i] != null && icone != null)
        {
            iconesUI[i].texture = icone.texture;
            iconesUI[i].enabled = true;
        }
    }

    void DroparItemAtual()
    {
        string nomeParaDrop = nomesNosSlots[slotAtual];

        // Só dropa se o slot não estiver vazio
        if (string.IsNullOrEmpty(nomeParaDrop)) return;

        // Busca o Prefab original na lista pelo nome do item
        GameObject prefabParaCriar = todosOsPrefabs.Find(p => p.name == nomeParaDrop);

        if (prefabParaCriar != null)
        {
            // Define posição: Ponto de Drop ou frente do Player
            Vector3 pos;
            if (pontoDeDrop != null) pos = pontoDeDrop.position;
            else pos = transform.position + (transform.forward * 1.2f) + (Vector3.up * 1.2f);

            // Cria o item com ROTAÇÃO ALEATÓRIA (para não cair em pé)
            GameObject novoItem = Instantiate(prefabParaCriar, pos, Random.rotation);
            
            // MANTÉM A ESCALA ORIGINAL do arquivo Prefab
            novoItem.transform.localScale = prefabParaCriar.transform.localScale;

            // CONFIGURAÇÃO DE FÍSICA (Para não atravessar o chão)
            Rigidbody rb = novoItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                // Detecção contínua é essencial para objetos pequenos não atravessarem o chão
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous; 
                
                // Dá um empurrãozinho para frente e faz girar no ar
                rb.AddForce(transform.forward * 2.5f, ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * 5f, ForceMode.Impulse);
            }

            Debug.Log("Dropou item: " + nomeParaDrop);
        }
        else
        {
            Debug.LogError("ERRO: O item '" + nomeParaDrop + "' não foi encontrado na lista 'Todos Os Prefabs' do InventoryManager!");
        }

        // Limpa o slot após o drop
        LimparSlot(slotAtual);
    }

    void LimparSlot(int i)
    {
        nomesNosSlots[i] = "";
        if (iconesUI[i] != null) iconesUI[i].enabled = false;
        AtualizarUI();
    }

    public string GetItemNaMao()
    {
        return nomesNosSlots[slotAtual];
    }

    void AtualizarUI()
    {
        for (int i = 0; i < iconesUI.Length; i++)
        {
            if (iconesUI[i] != null)
                iconesUI[i].enabled = !string.IsNullOrEmpty(nomesNosSlots[i]);
        }
    }
}