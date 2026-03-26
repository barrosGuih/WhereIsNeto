using UnityEngine;

public class CollectManager : MonoBehaviour
{
    [Header("Configuração de Alcance")]
    public float distanciaInteracao = 4f;
    public Camera minhaCamera; // Certifique-se de que esta variável existe!

    public static float distanciaDoAlvo;

    private GameObject objetoAtual;
    private Renderer rendererAtual;

    void Start()
    {
        // Se você não arrastar a câmera no Inspector, ele pega a principal automaticamente
        if (minhaCamera == null) minhaCamera = Camera.main;
    }

    void Update()
    {
        // Se estiver lendo um documento, não faz nada
        if (DocumentManager.instance != null && DocumentManager.instance.lendo) return;

        VerificarOlhar();

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interagir();
        }
    }

    void VerificarOlhar()
    {
        if (minhaCamera == null) return;

        // Raio normal saindo do centro da tela
        Ray ray = minhaCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // Desenha o raio original (vermelho) no editor
        Debug.DrawRay(ray.origin, ray.direction * distanciaInteracao, Color.red);

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            distanciaDoAlvo = hit.distance;
            GameObject atingido = hit.collider.gameObject;

            // --- LÓGICA DE REFLEXÃO NO ESPELHO ---
            if (atingido.CompareTag("Mirror"))
            {
                // Calcula a direção refletida baseada na "normal" da face do espelho
                Vector3 direcaoRefletida = Vector3.Reflect(ray.direction, hit.normal);

                RaycastHit hitReflexo;
                // Dispara o raio a partir do ponto de impacto no espelho para trás
                if (Physics.Raycast(hit.point + hit.normal * 0.01f, direcaoRefletida, out hitReflexo, distanciaInteracao))
                {
                    // Desenha o raio refletido (azul) no editor para você testar
                    Debug.DrawRay(hit.point, direcaoRefletida * distanciaInteracao, Color.blue);
                    
                    ProcessarObjeto(hitReflexo.collider.gameObject);
                    return; 
                }
            }

            // Se não bateu no espelho, processa o objeto que olhou diretamente
            ProcessarObjeto(atingido);
        }
        else
        {
            distanciaDoAlvo = distanciaInteracao;
            LimparEfeito();
        }
    }

    // Função centralizada para decidir o que fazer com o objeto (direto ou refletido)
    void ProcessarObjeto(GameObject atingido)
    {
        if (atingido != objetoAtual)
        {
            LimparEfeito();

            ItemColetavel item = atingido.GetComponentInParent<ItemColetavel>();
            DoorSystem porta = atingido.GetComponentInParent<DoorSystem>();
            Documento nota = atingido.GetComponentInParent<Documento>();

            if (item != null || porta != null || nota != null)
            {
                objetoAtual = atingido;

                // Ativa brilho apenas em Itens e Notas
                if (item != null || nota != null)
                {
                    rendererAtual = objetoAtual.GetComponentInChildren<Renderer>();
                    if (rendererAtual != null) rendererAtual.renderingLayerMask = 2;
                }

                // Define Textos
                if (item != null) { UIController.actionText = item.nomeDoItem; UIController.commandText = "Pegar [E]"; }
                else if (nota != null) { UIController.actionText = nota.nomeDoDocumento; UIController.commandText = "Ler [E]"; }
                else if (porta != null) { UIController.actionText = porta.estaTrancada ? "Trancada" : "Porta"; UIController.commandText = "Interagir [E]"; }

                UIController.uiActive = true;
            }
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

        ItemColetavel item = objetoAtual.GetComponentInParent<ItemColetavel>();
        DoorSystem porta = objetoAtual.GetComponentInParent<DoorSystem>();
        Documento nota = objetoAtual.GetComponentInParent<Documento>();

        if (item != null) { item.Coletar(); LimparEfeito(); }
        else if (nota != null) { nota.Ler(); }
        else if (porta != null) { porta.TogglePorta(); }
    }
}