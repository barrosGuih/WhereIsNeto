using UnityEngine;

public class flashLightController : MonoBehaviour
{
    public static flashLightController instance;

    [Header("Componentes")]
    public Light luzDaLanterna; 
    public AudioSource somClique; 
    public AudioSource somRecarga;

    [Header("Configurações de Bateria")]
    public float bateriaMax = 100f;
    public float bateriaAtual;
    public float velocidadeConsumo = 1.5f; 
    private bool ligada = false;

    [Header("Efeito Sway (Atraso Realista)")]
    public float intensidadeSway = 7f; 

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        bateriaAtual = bateriaMax;
        if (luzDaLanterna != null) luzDaLanterna.enabled = false;
    }

    void Update()
    {
        // 1. LIGAR/DESLIGAR (Só se tiver bateria)
        if (Input.GetKeyDown(KeyCode.F) && bateriaAtual > 0)
        {
            AlternarLanterna();
        }

        // 2. LÓGICA DE CONSUMO
        if (ligada && bateriaAtual > 0)
        {
            bateriaAtual -= velocidadeConsumo * Time.deltaTime;

            // Piscar se estiver abaixo de 15%
            if (bateriaAtual < 15f)
            {
                if (Random.value > 0.97f) 
                {
                    luzDaLanterna.enabled = !luzDaLanterna.enabled;
                }
            }
        }
        else if (bateriaAtual <= 0 && ligada)
        {
            AcabouBateria();
        }

        // 3. EFEITO SWAY (Atraso Suave)
        if (Camera.main != null)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Camera.main.transform.rotation, Time.deltaTime * intensidadeSway);
        }
    }

    void AlternarLanterna()
    {
        ligada = !ligada;
        luzDaLanterna.enabled = ligada;
        if (somClique != null) somClique.Play();
    }

    void AcabouBateria()
    {
        ligada = false;
        bateriaAtual = 0;
        if (luzDaLanterna != null) luzDaLanterna.enabled = false;
        Debug.Log("Lanterna sem bateria!");
    }

    // Função de carregar chamada pelo inventário
    public void AdicionarEnergia(float quantidade)
    {
        bateriaAtual += quantidade;
        if (bateriaAtual > bateriaMax) bateriaAtual = bateriaMax;
        
        if (somRecarga != null) somRecarga.Play();
        
        Debug.Log("Energia Restaurada! Bateria em: " + bateriaAtual + "%");
    }

    void OnDisable()
    {
        ligada = false;
        if (luzDaLanterna != null) luzDaLanterna.enabled = false;
    }
}