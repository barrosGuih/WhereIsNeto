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
        // desativa modelo na mão
        modeloNaMao.SetActive(false);

        // pega o Light automaticamente (caso não tenha setado no Inspector)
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
            Debug.Log("F pressionado");
            AlternarLuz();
        }
    }

    void OnMouseOver()
    {
        if (PlayerCasting.distanceFromTarget < 5 && !jaPegou)
        {
            podePegar = true;

            UIController.actionText = "Flashlight";
            UIController.commandText = "Pick Up";
            UIController.uiActive = true;
        }
    }

    void OnMouseExit()
    {
        podePegar = false;
        UIController.uiActive = false;
    }

    void ColetarLanterna()
    {
        jaPegou = true;

        UIController.uiActive = false;

        // ativa a lanterna na mão
        modeloNaMao.SetActive(true);

        // garante que pegou o Light certo
        luzDaLanterna = modeloNaMao.GetComponentInChildren<Light>();

        if (luzDaLanterna != null)
            luzDaLanterna.enabled = false;

        Debug.Log("Pegou lanterna 🔦");

        if (emissorSom != null)
            emissorSom.Play();

        // remove do chão
        Destroy(gameObject);
    }

    void AlternarLuz()
    {
        if (luzDaLanterna == null)
        {
            Debug.Log("❌ Luz não encontrada!");
            return;
        }

        luzDaLanterna.enabled = !luzDaLanterna.enabled;

        Debug.Log("Luz agora: " + luzDaLanterna.enabled);

        if (emissorSom != null)
            emissorSom.Play();
    }
}