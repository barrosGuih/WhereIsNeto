using UnityEngine;

public class CollectManager : MonoBehaviour
{
    [Header("Configuração de Alcance")]
    public float distanciaInteracao = 4f;
    public Camera minhaCamera; 
    public static float distanciaDoAlvo; 

    private GameObject objetoAtual;
    private Renderer rendererAtual;
    private CandelabraSpot spotAtual; // Referência específica para o ritual

    void Start()
    {
        if (minhaCamera == null) minhaCamera = Camera.main;
    }

    void Update()
    {
        if (DocumentManager.instance != null && DocumentManager.instance.lendo) return;
        if (SimpleEmoteManager.instance != null && SimpleEmoteManager.instance.estaDancando) return;

        VerificarOlhar();

        if (Input.GetKeyDown(KeyCode.E))
        {
            Interagir();
        }
    }

    void VerificarOlhar()
    {
        if (minhaCamera == null) return;

        Ray ray = minhaCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanciaInteracao))
        {
            distanciaDoAlvo = hit.distance;
            GameObject atingido = hit.collider.gameObject;

            if (atingido.CompareTag("Mirror"))
            {
                Vector3 direcaoRefletida = Vector3.Reflect(ray.direction, hit.normal);
                RaycastHit hitReflexo;
                if (Physics.Raycast(hit.point + hit.normal * 0.01f, direcaoRefletida, out hitReflexo, distanciaInteracao))
                {
                    atingido = hitReflexo.collider.gameObject;
                }
            }

            if (atingido != objetoAtual)
            {
                LimparEfeito();
                ProcessarNovoObjeto(atingido);
            }
        }
        else
        {
            distanciaDoAlvo = distanciaInteracao;
            LimparEfeito();
        }
    }

    void ProcessarNovoObjeto(GameObject alvo)
    {
        ItemColetavel item = alvo.GetComponentInParent<ItemColetavel>();
        DoorSystem porta = alvo.GetComponentInParent<DoorSystem>();
        Documento nota = alvo.GetComponentInParent<Documento>();
        MetalDoor portaMetal = alvo.GetComponentInParent<MetalDoor>();
        spotAtual = alvo.GetComponentInParent<CandelabraSpot>();

        if (item != null || porta != null || nota != null || portaMetal != null || spotAtual != null)
        {
            objetoAtual = alvo;
            
            if (item != null || nota != null || spotAtual != null)
            {
                rendererAtual = objetoAtual.GetComponentInChildren<Renderer>();
                if (rendererAtual != null) rendererAtual.renderingLayerMask = 2;
            }

            if (item != null) DefinirUI(item.nomeDoItem, "Pegar [E]");
            else if (nota != null) DefinirUI(nota.nomeDoDocumento, "Ler [E]");
            else if (porta != null) DefinirUI(porta.estaTrancada ? "Trancada" : "Porta", "Interagir [E]");
            else if (portaMetal != null) DefinirUI("Porta Pesada", "Abrir [E]");
            else if (spotAtual != null) 
            {
                string naMao = InventoryManager.instance.GetItemNaMao();
                if (!spotAtual.jaColocado) {
                    if(naMao == "Candelabro") spotAtual.SetFantasma(true); // MOSTRA SOMBRA
                    DefinirUI("Ponto de Ritual", naMao == "Candelabro" ? "Colocar [E]" : "Precisa de Candelabro");
                } else if (!spotAtual.estaAceso) {
                    DefinirUI("Candelabro", naMao == "Isqueiro" ? "Acender [E]" : "Precisa de Isqueiro");
                }
            }

            UIController.uiActive = true;
        }
    }

    void DefinirUI(string acao, string comando)
    {
        UIController.actionText = acao;
        UIController.commandText = comando;
    }

    void LimparEfeito()
    {
        if (spotAtual != null) spotAtual.SetFantasma(false); // ESCONDE SOMBRA

        if (objetoAtual != null)
        {
            if (rendererAtual != null) rendererAtual.renderingLayerMask = 1;
            UIController.uiActive = false;
            objetoAtual = null;
            rendererAtual = null;
            spotAtual = null;
        }
    }

    void Interagir()
    {
        if (objetoAtual == null) return;

        ItemColetavel item = objetoAtual.GetComponentInParent<ItemColetavel>();
        DoorSystem porta = objetoAtual.GetComponentInParent<DoorSystem>();
        Documento nota = objetoAtual.GetComponentInParent<Documento>();
        CandelabraSpot spot = objetoAtual.GetComponentInParent<CandelabraSpot>();

        if (item != null) { item.Coletar(); LimparEfeito(); }
        else if (nota != null) nota.Ler();
        else if (porta != null) porta.TogglePorta();
        else if (spot != null)
        {
            string naMao = InventoryManager.instance.GetItemNaMao();
            if (!spot.jaColocado && naMao == "Candelabro") spot.ColocarCandelabro();
            else if (spot.jaColocado && !spot.estaAceso && naMao == "Isqueiro") spot.TentarAcender();
        }
    }
}