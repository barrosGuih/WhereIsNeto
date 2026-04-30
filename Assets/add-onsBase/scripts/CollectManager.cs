using UnityEngine;

public class CollectManager : MonoBehaviour
{
    [Header("Configuração de Alcance")]
    public float distanciaInteracao = 4f;
    public Camera minhaCamera; 
    public static float distanciaDoAlvo; 

    private GameObject objetoAtual;
    private Renderer rendererAtual;
    private CandelabraSpot spotAtual; 
    private SimpleMove movivelAtual;
    private LockerSystem armarioAtual; // Referência para o armário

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
        movivelAtual = alvo.GetComponentInParent<SimpleMove>();
        armarioAtual = alvo.GetComponentInParent<LockerSystem>();

        // Se encontrou QUALQUER coisa interativa
        if (item || porta || nota || portaMetal || spotAtual || movivelAtual || armarioAtual)
        {
            objetoAtual = alvo;
            UIController.uiActive = true; 

            // Ativa o brilho se for item, nota ou ponto de ritual
            if (item != null || nota != null || spotAtual != null)
            {
                rendererAtual = objetoAtual.GetComponentInChildren<Renderer>();
                if (rendererAtual != null) rendererAtual.renderingLayerMask = 2;
            }

            // --- DEFINIÇÃO DE TEXTOS ---
            if (item != null) DefinirUI(item.nomeDoItem, "Pegar [E]");
            else if (nota != null) DefinirUI(nota.tituloDaCarta, "Ler [E]");
            else if (porta != null) DefinirUI(porta.estaTrancada ? "Trancada" : "Porta", "Interagir [E]");
            else if (portaMetal != null) DefinirUI("Porta de Metal", "Abrir [E]");
            else if (movivelAtual != null) DefinirUI(movivelAtual.nomeObjeto, "Interagir [E]");
            else if (armarioAtual != null) DefinirUI(armarioAtual.nomeDoArmario, "Abrir [E]");
            else if (spotAtual != null) 
{
    string naMao = InventoryManager.instance.GetItemNaMao();
    
    if (!spotAtual.jaColocado) 
    {
        bool temCandelabro = (naMao == "Candelabro");
        spotAtual.SetFantasma(temCandelabro); 
        DefinirUI("Ponto de Ritual", temCandelabro ? "Colocar [E]" : "Precisa de Candelabro");
    } 
    else // O candelabro já está lá
    {
        if (naMao == "Isqueiro" && !spotAtual.estaAceso) 
        {
            DefinirUI("Candelabro", "Acender [E]");
        }
        else 
        {
            // Se não estiver com isqueiro, a opção é retirar
            DefinirUI("Candelabro", "Retirar [E]");
        }
    }
}
        }
    }

    void DefinirUI(string acao, string comando)
    {
        UIController.actionText = acao;
        UIController.commandText = comando;
    }

    void LimparEfeito()
    {
        if (spotAtual != null) spotAtual.SetFantasma(false);

        if (objetoAtual != null)
        {
            if (rendererAtual != null) rendererAtual.renderingLayerMask = 1;
            UIController.uiActive = false;
            objetoAtual = null;
            rendererAtual = null;
            spotAtual = null;
            movivelAtual = null;
            armarioAtual = null;
        }
    }

    void Interagir()
    {
        if (objetoAtual == null) return;

        ItemColetavel item = objetoAtual.GetComponentInParent<ItemColetavel>();
        DoorSystem porta = objetoAtual.GetComponentInParent<DoorSystem>();
        Documento nota = objetoAtual.GetComponentInParent<Documento>();
        CandelabraSpot spot = objetoAtual.GetComponentInParent<CandelabraSpot>();
        SimpleMove movivel = objetoAtual.GetComponentInParent<SimpleMove>();
        LockerSystem armario = objetoAtual.GetComponentInParent<LockerSystem>();

        if (item != null) { item.Coletar(); LimparEfeito(); }
        else if (nota != null) nota.Ler();
        else if (porta != null) porta.TogglePorta();
        else if (movivel != null) movivel.ToggleAcao();
        else if (armario != null) armario.TogglePorta(); // CHAMA O NOVO SISTEMA
        else if (spot != null)
{
    string naMao = InventoryManager.instance.GetItemNaMao();
    
    if (!spot.jaColocado && naMao == "Candelabro") 
    {
        spot.ColocarCandelabro();
    }
    else if (spot.jaColocado)
    {
        if (naMao == "Isqueiro" && !spot.estaAceso) 
        {
            spot.TentarAcender();
        }
        else 
        {
            spot.RetirarCandelabro(); // PEGAR DE VOLTA
        }
    }
}
    }
}