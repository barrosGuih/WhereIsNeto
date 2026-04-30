using UnityEngine;
using TMPro;

public class LobbyPaperUI : MonoBehaviour
{
    [Header("Conteúdo")]
    [TextArea(10, 20)] public string textoDaCarta;

    [Header("UI")]
    public GameObject painelDocumento; // O painel branco no Canvas
    public TextMeshProUGUI campoTexto; // O texto dentro do painel
    public GameObject promptLerE;    // Texto "Ler [E]"

    private bool playerPerto = false;
    private bool lendo = false;

    void Start()
    {
        // Começa desativado (a impressora vai ligar)
        if (painelDocumento) painelDocumento.SetActive(false);
        if (promptLerE) promptLerE.SetActive(false);
    }

    void Update()
    {
        if (playerPerto && Input.GetKeyDown(KeyCode.E))
        {
            if (!lendo) Abrir();
            else Fechar();
        }

        if (lendo && Input.GetKeyDown(KeyCode.Escape)) Fechar();
    }

    void Abrir()
    {
        lendo = true;
        painelDocumento.SetActive(true);
        campoTexto.text = textoDaCarta;
        if (promptLerE) promptLerE.SetActive(false);

        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
    }

    public void Fechar()
    {
        lendo = false;
        painelDocumento.SetActive(false);
        if (promptLerE) promptLerE.SetActive(true);

        Time.timeScale = 1f; 
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerPerto = true;
            if (promptLerE) promptLerE.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerPerto = false;
            if (promptLerE) promptLerE.SetActive(false);
        }
    }
}