using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class CollectManager : MonoBehaviour
{
    [Header("Arraste os itens da cena para cá")]
    public List<GameObject> itensColetaveis; 

    private GameObject objetoAtual;
    private Renderer rendererAtual;

    void Update()
    {
        VerificarOlhar();

        // Se estiver olhando para algo e apertar E
        if (objetoAtual != null && Input.GetKeyDown(KeyCode.E))
        {
            ColetarObjeto();
        }
    }

    void VerificarOlhar()
    {
        // Cria um raio do centro da tela (onde está a mira)
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // Se o raio atingir algo a menos de 5 metros
        if (Physics.Raycast(ray, out hit, 5f))
        {
            GameObject atingido = hit.collider.gameObject;

            // Verifica se o objeto atingido está na sua lista de itens
            if (itensColetaveis.Contains(atingido))
            {
                // Se mudou de objeto ou começou a olhar agora
                if (atingido != objetoAtual)
                {
                    LimparEfeito(); // Desliga o anterior
                    objetoAtual = atingido;
                    rendererAtual = objetoAtual.GetComponentInChildren<Renderer>();
                    
                    AtivarEfeito();
                }
                return; // Sai da função mantendo o efeito ativo
            }
        }

        // Se o raio não atingiu nada ou atingiu algo que não é item
        LimparEfeito();
    }

    void AtivarEfeito()
    {
        if (rendererAtual != null)
        {
            // LIGA A BORDA (Linework Lite - Layer 1)
            rendererAtual.renderingLayerMask = 2; 

            // Configura a UI baseado no nome do objeto
            UIController.actionText = objetoAtual.name;
            UIController.commandText = "Pegar [E]";
            UIController.uiActive = true;
        }
    }

    void LimparEfeito()
    {
        if (objetoAtual != null)
        {
            if (rendererAtual != null) rendererAtual.renderingLayerMask = 1; // Desliga borda
            UIController.uiActive = false;
            objetoAtual = null;
            rendererAtual = null;
        }
    }

    void ColetarObjeto()
    {
        Debug.Log("Você coletou: " + objetoAtual.name);
        
        // Remove da lista do controlador antes de destruir
        itensColetaveis.Remove(objetoAtual);
        
        UIController.uiActive = false;
        Destroy(objetoAtual);
        objetoAtual = null;
    }
}