using UnityEngine;

public class flashLightOnOf : MonoBehaviour
{
    [Header("Objetos")]
    public GameObject modeloNaMao;   
    public Light luzDaLanterna;  
    public AudioSource emissorSom;   

    private bool jaPegou = false;    
    private bool podePegar = false;   

    void Start()
    {
        if (modeloNaMao != null) modeloNaMao.SetActive(false);

        // Tenta pegar a luz se não foi arrastada
        if (luzDaLanterna == null && modeloNaMao != null)
            luzDaLanterna = modeloNaMao.GetComponentInChildren<Light>();

        if (luzDaLanterna != null)
            luzDaLanterna.enabled = false;
    }

    void Update()
    {
        // PEGAR COM E
        if (podePegar && !jaPegou && Input.GetKeyDown(KeyCode.E))
        {
            ColetarLanterna();
        }

        // LIGAR/DESLIGAR COM F
        if (jaPegou && Input.GetKeyDown(KeyCode.F))
        {
            AlternarLuz();
        }
    }

    // Detecta quando o Raycast do CollectManager está olhando para a lanterna
    void OnMouseOver()
    {
        // Mudamos de PlayerCasting para CollectManager aqui:
        if (CollectManager.distanciaDoAlvo < 5 && !jaPegou)
        {
            podePegar = true;
            UIController.actionText = "Lanterna";
            UIController.commandText = "Pegar [E]";
            UIController.uiActive = true;
        }
    }

    void OnMouseExit()
    {
        podePegar = false;
        // Só desativa a UI se o texto for o da lanterna para não bugar outros itens
        if (UIController.actionText == "Lanterna")
        {
            UIController.uiActive = false;
        }
    }

    void ColetarLanterna()
    {
        jaPegou = true;
        UIController.uiActive = false;

        if (modeloNaMao != null) modeloNaMao.SetActive(true);

        if (luzDaLanterna == null && modeloNaMao != null)
            luzDaLanterna = modeloNaMao.GetComponentInChildren<Light>();

        if (emissorSom != null) emissorSom.Play();

        // Em vez de destruir o objeto inteiro (que cancelaria o script), 
        // vamos apenas sumir com o modelo no chão e o colisor.
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;
        
        Debug.Log("Pegou lanterna 🔦");
    }

    void AlternarLuz()
    {
        if (luzDaLanterna != null)
        {
            luzDaLanterna.enabled = !luzDaLanterna.enabled;
            if (emissorSom != null) emissorSom.Play();
        }
    }
}