using UnityEngine;

public class CollectManager : MonoBehaviour
{
    [Header("Configurações")]
    public float distanciaInteracao = 4f;
    public Camera minhaCamera;

    public static float distanciaDoAlvo;
    private GameObject alvoAtual;
    private Renderer rendererAlvo; 

    void Start()
    {
        if (minhaCamera == null) minhaCamera = Camera.main;
    }

    void Update()
    {
        Ray ray = minhaCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * distanciaInteracao, Color.red);

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            distanciaDoAlvo = hit.distance;
            GameObject atingido = hit.collider.gameObject;

            // Se mudou o objeto que estou olhando, limpamos o brilho do anterior
            if (atingido != alvoAtual)
            {
                LimparEfeitoAnterior();
                alvoAtual = atingido;
            }

            // --- VERIFICAÇÃO DE SCRIPTS ---
            ItemColetavel item = atingido.GetComponent<ItemColetavel>();
            DoorSystem porta = atingido.GetComponent<DoorSystem>();
            MetalDoor portaMetal = atingido.GetComponent<MetalDoor>();

            // --- LÓGICA DO ITEM (COM OUTLINE) ---
            if (item != null)
            {
                // SÓ ATIVA O OUTLINE SE FOR ITEM COLETÁVEL
                if (rendererAlvo == null)
                {
                    rendererAlvo = atingido.GetComponentInChildren<Renderer>();
                    if (rendererAlvo != null) rendererAlvo.renderingLayerMask = 2; 
                }

                UIController.actionText = item.nomeDoItem;
                UIController.commandText = "Pegar [E]";
                if (Input.GetKeyDown(KeyCode.E)) item.Coletar();
                
                UIController.uiActive = true;
            }
            // --- LÓGICA DA PORTA (SEM OUTLINE) ---
            else if (porta != null)
            {
                LimparEfeitoAnterior(); // Garante que não tenha brilho na porta
                alvoAtual = atingido; // Mantém a referência para a porta

                UIController.actionText = porta.trancada ? "Porta Trancada" : "Porta";
                UIController.commandText = "Interagir [E]";
                if (Input.GetKeyDown(KeyCode.E)) porta.Interagir();
                
                UIController.uiActive = true;
            }
            else if (portaMetal != null)
            {
                LimparEfeitoAnterior();
                alvoAtual = atingido;

                UIController.actionText = "Porta Pesada";
                UIController.commandText = "Abrir [E]";
                UIController.uiActive = true;
            }
            else
            {
                // Se não for nada interativo, limpa tudo
                LimparEfeitoAnterior();
            }
        }
        else
        {
            distanciaDoAlvo = distanciaInteracao;
            LimparEfeitoAnterior();
        }
    }

    void LimparEfeitoAnterior()
    {
        if (rendererAlvo != null)
        {
            rendererAlvo.renderingLayerMask = 1; // Volta ao normal
            rendererAlvo = null;
        }
        alvoAtual = null;
        UIController.uiActive = false;
    }
}