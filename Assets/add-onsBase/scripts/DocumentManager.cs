using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class DocumentManager : MonoBehaviour
{
    public static DocumentManager instance;

    [Header("Referências da UI")]
    public GameObject painelLeitura;      
    public TMP_Text campoDeTexto;    
    public GameObject painelArquivo; 
    public GameObject botaoTemplate; 
    public Transform containerBotoes; 
    public KeyCode teclaArquivo = KeyCode.Tab;

    [Header("Status")]
    public bool lendo = false;
    public bool arquivoAberto = false;
    
    private List<string> cartasDescobertas = new List<string>();

    void Awake() { instance = this; }

    void Update()
    {
        // Fecha a leitura da carta
        if (lendo && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)))
        {
            FecharDocumento();
        }

        // Abre/Fecha o Inventário de Cartas
        if (Input.GetKeyDown(teclaArquivo) && !lendo)
        {
            ToggleArquivo();
        }
    }

    public void AbrirDocumento(string titulo, string texto)
    {
        lendo = true;
        painelLeitura.SetActive(true);
        campoDeTexto.text = texto;
        Time.timeScale = 0f; 
        
        // --- MUDANÇA AQUI: Esconde o mouse ao ler ---
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (!cartasDescobertas.Contains(titulo))
        {
            cartasDescobertas.Add(titulo);
            CriarBotaoNoArquivo(titulo, texto);
        }
    }

    public void FecharDocumento()
    {
        lendo = false;
        painelLeitura.SetActive(false);

        // Se o menu de botões (Tab) estiver aberto por baixo, devolve o mouse
        if (arquivoAberto)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void ToggleArquivo()
    {
        arquivoAberto = !arquivoAberto;
        painelArquivo.SetActive(arquivoAberto);

        if (arquivoAberto)
        {
            Time.timeScale = 0f;
            // Mostra o mouse apenas no menu de escolher as cartas
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void CriarBotaoNoArquivo(string titulo, string texto)
    {
        GameObject novoBotao = Instantiate(botaoTemplate, containerBotoes);
        novoBotao.GetComponentInChildren<TMP_Text>().text = titulo;
        novoBotao.GetComponent<Button>().onClick.AddListener(() => {
            AbrirDocumento(titulo, texto);
        });
    }
}