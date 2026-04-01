using UnityEngine;
using UnityEngine.Playables;

public class LockerSystem : MonoBehaviour
{
    [Header("Configurações das Portas")]
    public string nomeDoArmario = "Armário";
    public Transform portaEsquerda;
    public Transform portaDireita;
    
    [Header("Ângulos de Abertura")]
    public float anguloEsq = -90f; 
    public float anguloDir = 90f;  
    public float velocidadeNormal = 3f;
    public float velocidadeSusto = 15f; // Velocidade bem alta para o susto

    private bool estaAberta = false;
    private bool jaTocouCutscene = false;

    private Quaternion rFechadaEsq, rAbertaEsq;
    private Quaternion rFechadaDir, rAbertaDir;

    [Header("Configuração da Cutscene")]
    public PlayableDirector timelineSusto;

    void Start()
    {
        if (portaEsquerda != null) {
            rFechadaEsq = portaEsquerda.localRotation;
            rAbertaEsq = Quaternion.Euler(0, anguloEsq, 0) * rFechadaEsq;
        }
        if (portaDireita != null) {
            rFechadaDir = portaDireita.localRotation;
            rAbertaDir = Quaternion.Euler(0, anguloDir, 0) * rFechadaDir;
        }
    }

    void Update()
    {
        // Se a timeline estiver passando, o script só mexe se jaTocouCutscene for true
        // (Isso permite que a porta abra no primeiro frame)
        if (timelineSusto != null && timelineSusto.state == PlayState.Playing && jaTocouCutscene)
        {
             // Forçamos a posição aberta durante o susto para não ter erro
             MoverPortas(velocidadeSusto);
             return;
        }

        MoverPortas(velocidadeNormal);
    }

    void MoverPortas(float v)
    {
        Quaternion alvoEsq = estaAberta ? rAbertaEsq : rFechadaEsq;
        Quaternion alvoDir = estaAberta ? rAbertaDir : rFechadaDir;

        if (portaEsquerda != null)
            portaEsquerda.localRotation = Quaternion.Slerp(portaEsquerda.localRotation, alvoEsq, Time.deltaTime * v);
        
        if (portaDireita != null)
            portaDireita.localRotation = Quaternion.Slerp(portaDireita.localRotation, alvoDir, Time.deltaTime * v);
    }

    public void TogglePorta()
    {
        if (!jaTocouCutscene && timelineSusto != null)
        {
            // --- MUDANÇA AQUI ---
            estaAberta = true; // Avisa que deve abrir AGORA
            jaTocouCutscene = true;
            timelineSusto.Play(); // Começa a cena dos bonecos
            Debug.Log("Susto iniciado! Portas abrindo.");
        }
        else
        {
            estaAberta = !estaAberta;
        }
    }
}