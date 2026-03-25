using UnityEngine;

public class CollectManager : MonoBehaviour
{
    [Header("Configuração de Alcance")]
    public float distanciaInteracao = 4f;
    public static float distanciaDoAlvo; 

    private GameObject objetoAtual;
    private Renderer rendererAtual;

    void Update()
    {
        if (SimpleEmoteManager.instance != null && SimpleEmoteManager.instance.estaDancando) return;
        // Se já estiver lendo uma carta, não faz mais nada
        if (DocumentManager.instance != null && DocumentManager.instance.lendo) return;

        VerificarOlhar();

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interagir();
        }
    }

    void VerificarOlhar()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            distanciaDoAlvo = hit.distance; 
            GameObject atingido = hit.collider.gameObject;

            if (atingido != objetoAtual)
            {
                LimparEfeito(); // Reseta textos e brilhos antigos

                // Tenta achar os scripts (procurando no objeto ou nos pais dele)
                ItemColetavel item = atingido.GetComponentInParent<ItemColetavel>();
                DoorSystem porta = atingido.GetComponentInParent<DoorSystem>();
                Documento nota = atingido.GetComponentInParent<Documento>();
                MetalDoor portaMetal = atingido.GetComponentInParent<MetalDoor>();

                if (item != null || porta != null || nota != null || portaMetal != null)
                {
                    objetoAtual = atingido;

                    // --- LÓGICA DO BRILHO (APENAS PARA ITENS) ---
                    // Se for NOTA (papel), ele NÃO entra aqui, logo não brilha.
                    if (item != null)
                    {
                        rendererAtual = objetoAtual.GetComponentInChildren<Renderer>();
                        if (rendererAtual != null) rendererAtual.renderingLayerMask = 2;
                    }

                    // --- TEXTOS DA UI (Funciona para todos, inclusive o papel) ---
                    if (item != null) {
                        UIController.actionText = item.nomeDoItem;
                        UIController.commandText = "";
                    }
                    else if (nota != null) {
                        UIController.actionText = nota.nomeDoDocumento; // Nome que você deu à carta
                        UIController.commandText = "";
                    }
                    else if (porta != null) {
                        UIController.actionText = porta.estaTrancada ? "Trancada" : "Porta";
                        UIController.commandText = "";
                    }
                    else if (portaMetal != null) {
                        UIController.actionText = "";
                        UIController.commandText = "";
                    }

                    UIController.uiActive = true;
                }
            }
        }
        else
        {
            distanciaDoAlvo = distanciaInteracao;
            LimparEfeito();
        }
    }

    void LimparEfeito()
    {
        if (objetoAtual != null)
        {
            if (rendererAtual != null) rendererAtual.renderingLayerMask = 1;
            
            UIController.uiActive = false;
            objetoAtual = null;
            rendererAtual = null;
        }
    }

    void Interagir()
    {
        if (objetoAtual == null) return;

        // Importante: Pegar a referência do script novamente na hora do clique
        ItemColetavel item = objetoAtual.GetComponentInParent<ItemColetavel>();
        DoorSystem porta = objetoAtual.GetComponentInParent<DoorSystem>();
        Documento nota = objetoAtual.GetComponentInParent<Documento>();

        if (item != null)
        {
            item.Coletar();
            LimparEfeito();
        }
        else if (nota != null)
        {
            Debug.Log("Abrindo documento: " + nota.nomeDoDocumento);
            nota.Ler();
        }
        else if (porta != null)
        {
            porta.TogglePorta();
        }
    }
}