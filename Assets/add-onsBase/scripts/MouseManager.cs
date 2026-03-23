using UnityEngine;

public class MouseManager : MonoBehaviour
{
    void Start()
    {
        // Chama a função para esconder o mouse assim que o jogo começa
        TravarMouse();
    }

    void Update()
    {
        // Se você apertar ESC, o mouse aparece (útil para testes)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            //DestravarMouse();
        }

        // Se clicar na tela com o jogo rodando, ele esconde de novo
        if (Input.GetMouseButtonDown(0)) 
        {
            TravarMouse();
        }
    }

    public void TravarMouse()
    {
        // Tranca o mouse no centro da tela
        Cursor.lockState = CursorLockMode.Locked;
        // Esconde a setinha do mouse
        Cursor.visible = false;
    }

    public void DestravarMouse()
    {
        // Libera o mouse
        //Cursor.lockState = CursorLockMode.None;
        // Mostra a setinha
        //Cursor.visible = true;
    }
}