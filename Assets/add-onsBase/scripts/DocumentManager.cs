using UnityEngine;
using TMPro;

public class DocumentManager : MonoBehaviour
{
    public static DocumentManager instance;

    [Header("Referências da UI")]
    public GameObject painelUI;      // O Panel do Canvas
    public TMP_Text campoDeTexto;    // O Texto (TextMeshPro) dentro do Panel
    
    [Header("Status")]
    public bool lendo = false;

    void Awake() 
    { 
        instance = this; 
    }

    void Update()
    {
        // Se estiver lendo, fecha ao apertar E ou ESC
        if (lendo)
        {
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape))
            {
                FecharDocumento();
            }
        }
    }

    public void AbrirDocumento(string texto)
    {
        lendo = true;
        painelUI.SetActive(true);
        campoDeTexto.text = texto;

        // Pausa o jogo para o jogador ler com calma
        Time.timeScale = 0f; 

        // Mantemos o mouse travado conforme você pediu
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void FecharDocumento()
    {
        lendo = false;
        painelUI.SetActive(false);

        // Volta o tempo ao normal
        Time.timeScale = 1f;
    }
}