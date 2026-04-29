using UnityEngine;

public class LobbyMenuTrigger : MonoBehaviour
{
    [Header("Referências de Objetos")]
    public GameObject player;             
    public GameObject sistemaDeCameras;   // Câmeras do Jogo/Lobby
    public GameObject cameraDoMenu;       // ARRASTE A CÂMERA DO MENU AQUI
    public GameObject menuCanvas;         

    [Header("UI de Aviso")]
    public GameObject textoAviso;         

    private bool playerNaArea = false;
    private bool menuAberto = false;

    void Start()
    {
        Debug.Log("Script da TV iniciado no objeto: " + gameObject.name);
        
        if (menuCanvas) menuCanvas.SetActive(false);
        if (textoAviso) textoAviso.SetActive(false);
        
        // Garante que a câmera do menu comece desligada
        if (cameraDoMenu) cameraDoMenu.SetActive(false);
    }

    void Update()
    {
        if (playerNaArea && !menuAberto)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                AbrirMenu();
            }
        }
        else if (menuAberto)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                FecharMenu();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNaArea = true;
            if (textoAviso) textoAviso.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNaArea = false;
            if (textoAviso) textoAviso.SetActive(false);
        }
    }

    public void AbrirMenu()
    {
        menuAberto = true;
        
        if (menuCanvas) menuCanvas.SetActive(true);
        
        // LIGA a câmera do Menu
        if (cameraDoMenu) cameraDoMenu.SetActive(true);

        // DESLIGA o jogador e as câmeras do lobby
        if (player) player.SetActive(false);
        if (sistemaDeCameras) sistemaDeCameras.SetActive(false);

        if (textoAviso) textoAviso.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void FecharMenu()
    {
        menuAberto = false;
        
        if (menuCanvas) menuCanvas.SetActive(false);
        
        // DESLIGA a câmera do Menu
        if (cameraDoMenu) cameraDoMenu.SetActive(false);

        // RELIGA o jogador e as câmeras do lobby
        if (player) player.SetActive(true);
        if (sistemaDeCameras) sistemaDeCameras.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}