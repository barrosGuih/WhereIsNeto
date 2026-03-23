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
    public RawImage[] indicadoresSelecao = new RawImage[4]; // Suas bordas de RawImage
    
    [Header("Sistema de Lanterna na Mão")]
    public GameObject modeloLanternaNaMao; // Objeto filho da Camera
    public string nomeIdentificadorLanterna = "Lanterna";

    [Header("Referências")]
    public Transform pontoDeDrop; 
    public int slotAtual = 0; 

    void Awake() { instance = this; }
    void Start() { MudarSlot(0); AtualizarUI(); }

    void Update()
    {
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

    void DroparItemAtual()
    {
        string nomeParaDrop = nomesNosSlots[slotAtual];
        if (string.IsNullOrEmpty(nomeParaDrop)) return;

        GameObject prefabParaCriar = todosOsPrefabs.Find(p => p.name == nomeParaDrop);
        if (prefabParaCriar != null)
        {
            Vector3 pos = pontoDeDrop != null ? pontoDeDrop.position : transform.position + transform.forward * 1.5f;
            GameObject novoItem = Instantiate(prefabParaCriar, pos, Random.rotation);
            novoItem.transform.localScale = prefabParaCriar.transform.localScale;
            Rigidbody rb = novoItem.GetComponent<Rigidbody>();
            if (rb != null) {
                rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
                rb.AddForce(transform.forward * 2f, ForceMode.Impulse);
            }
        }
        LimparSlot(slotAtual);
    }

    // Adicione esta função dentro do seu InventoryManager.cs
public void RemoverItemAtual()
{
    // Limpa o nome do slot selecionado
    nomesNosSlots[slotAtual] = "";
    
    // Desativa o ícone na UI
    if (iconesUI[slotAtual] != null) 
    {
        iconesUI[slotAtual].enabled = false;
    }

    // Se o item removido for a lanterna, apaga o modelo da mão
    AtualizarObjetoNaMao();
    
    // Atualiza o restante da UI
    AtualizarUI();
    
    Debug.Log("Item consumido e removido do inventário.");
}

    void LimparSlot(int i)
    {
        nomesNosSlots[i] = "";
        if (iconesUI[i] != null) iconesUI[i].enabled = false;
        AtualizarObjetoNaMao();
        AtualizarUI();
    }

    public void AtualizarObjetoNaMao()
    {
        if (modeloLanternaNaMao != null)
            modeloLanternaNaMao.SetActive(nomesNosSlots[slotAtual] == nomeIdentificadorLanterna);
    }

    public string GetItemNaMao() { return nomesNosSlots[slotAtual]; }

    void AtualizarUI()
    {
        for (int i = 0; i < iconesUI.Length; i++)
            if (iconesUI[i] != null) iconesUI[i].enabled = !string.IsNullOrEmpty(nomesNosSlots[i]);
    }
}