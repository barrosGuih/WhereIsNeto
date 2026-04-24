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

    [Header("Configuração Inicial")]
    public bool iniciarComLanterna = true;
    public Sprite iconeLanternaPadrao;
    
    [Header("Nomes de Identificação")]
    public string nomeLanterna = "Lanterna";
    public string nomeTotem = "Totem";
    public string nomePilha = "Pilha"; 

    [Header("Referências")]
    public Transform pontoDeDrop; 
    public int slotAtual = 0; 

    [Header("Totem")]
    public string nomeAmuleto = "Amuleto";
    public float raioBanimento = 15f;

    void Awake() { instance = this; }
    void Start() 
    {
        if(iniciarComLanterna){
            AdicionarItem(nomeLanterna, iconeLanternaPadrao);
        }
        
        MudarSlot(0);
        AtualizarUI(); 
    }
    

    void Update()
    {   
        // Bloqueia inventário se estiver dançando
        if (SimpleEmoteManager.instance != null && SimpleEmoteManager.instance.estaDancando) return;

        // Seleção de Slots (1-4)
        if (Input.GetKeyDown(KeyCode.Alpha1)) MudarSlot(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) MudarSlot(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) MudarSlot(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) MudarSlot(3);

        // Scroll do Mouse
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) MudarSlot(slotAtual == 0 ? 3 : slotAtual - 1);
        else if (scroll < 0f) MudarSlot(slotAtual == 3 ? 0 : slotAtual + 1);

        // --- LÓGICA DE USAR A PILHA (Botão Esquerdo do Mouse) ---
        if (Input.GetMouseButtonDown(0)) 
        {
            if (nomesNosSlots[slotAtual] == nomePilha)
            {
                UsarPilha();
            }
        }

        if (Input.GetMouseButtonDown(0)) 
        {
            if (nomesNosSlots[slotAtual] == nomeAmuleto)
            {
                UsarAmuleto();
            }
        }

        // Drop com G
        if (Input.GetKeyDown(KeyCode.G)) DroparItemAtual();
    }

    void UsarPilha()
    {
        // Tenta encontrar a lanterna mesmo se ela estiver desativada (na mochila)
        if (flashLightController.instance == null)
        {
            flashLightController.instance = FindObjectOfType<flashLightController>(true);
        }

        if (flashLightController.instance != null)
        {
            // ADICIONA ENERGIA (Ex: 50%)
            flashLightController.instance.AdicionarEnergia(50f);
            
            // REMOVE A PILHA DO INVENTÁRIO
            RemoverItemAtual();
            
            Debug.Log("Energia da lanterna recarregada com sucesso!");
        }
        else
        {
            Debug.LogError("ERRO: O script flashLightController não foi encontrado na cena!");
        }
    }

    public void MudarSlot(int novoIndex)
    {
        slotAtual = novoIndex;

        for (int i = 0; i < indicadoresSelecao.Length; i++)
        {
            if (indicadoresSelecao[i] != null) 
                indicadoresSelecao[i].enabled = (i == slotAtual);
        }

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
        // Tenta no slot atual se estiver vazio
        if (string.IsNullOrEmpty(nomesNosSlots[slotAtual])) index = slotAtual;
        else 
        {
            // Senão, procura o primeiro vazio
            for (int i = 0; i < 4; i++)
            {
                if (string.IsNullOrEmpty(nomesNosSlots[i])) { index = i; break; }
            }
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

    public void RemoverItemAtual()
    {
        if (string.IsNullOrEmpty(nomesNosSlots[slotAtual])) return;

        nomesNosSlots[slotAtual] = "";
        if (iconesUI[slotAtual] != null) 
            iconesUI[slotAtual].enabled = false;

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
            // Posição de drop um pouco acima para não atravessar o chão
            Vector3 pos = pontoDeDrop != null ? pontoDeDrop.position : transform.position + transform.forward * 1.5f + Vector3.up * 1f;
            
            GameObject novoItem = Instantiate(prefabParaCriar, pos, Random.rotation);
            novoItem.transform.localScale = prefabParaCriar.transform.localScale;

            Rigidbody rb = novoItem.GetComponent<Rigidbody>();
            if (rb != null) 
            {
                rb.isKinematic = false;
                rb.velocity = Vector3.zero;
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
                rb.AddForce(transform.forward * 3f, ForceMode.Impulse);
            }
        }
        
        RemoverItemAtual();
    }

    public string GetItemNaMao() { return nomesNosSlots[slotAtual]; }

    void AtualizarUI()
    {
        for (int i = 0; i < iconesUI.Length; i++)
        {
            if (iconesUI[i] != null) 
                iconesUI[i].enabled = !string.IsNullOrEmpty(nomesNosSlots[i]);
        }
    }

    void UsarAmuleto()
{
    // Procura o inimigo na cena
    EnemyAI inimigo = FindObjectOfType<EnemyAI>();

    if (inimigo != null)
    {
        float distancia = Vector3.Distance(transform.position, inimigo.transform.position);

        // Só funciona se o monstro estiver por perto
        if (distancia <= raioBanimento)
        {
            inimigo.BanirInimigo(); // Manda o monstro sumir
            RemoverItemAtual();     // Destrói o amuleto (mesma lógica da pilha)
            Debug.Log("Amuleto usado com sucesso!");
        }
        else
        {
            Debug.Log("O monstro está muito longe para ser banido.");
        }
    }
}
}