using UnityEngine;

public class MouseManager : MonoBehaviour
{
    public static MouseManager instance;

    void Awake() { instance = this; }

    void Start()
    {
        TravarMouse();
    }

    void Update()
    {
        // Se o menu de cartas estiver aberto, NÃO trava o mouse de jeito nenhum
        if (DocumentManager.instance != null && DocumentManager.instance.arquivoAberto) return;
        
        // Se estiver apenas lendo a carta, ou jogando normal, mantém o mouse preso
        if (DocumentManager.instance != null && DocumentManager.instance.lendo) 
        {
            TravarMouse();
            return;
        }

        if (GameManager.instance != null && GameManager.instance.estaNaCama) return;

        // Se clicar na tela durante o jogo normal, garante que o mouse suma
        if (Input.GetMouseButtonDown(0)) 
        {
            TravarMouse();
        }
    }

    public void TravarMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void DestravarMouse()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}