using UnityEngine;
using UnityEngine.Playables; // Necessário para Timeline
using StarterAssets; // Para acessar seu ThirdPersonController

public class IntroCutsceneManager : MonoBehaviour
{
    [Header("Configurações da Cutscene")]
    public PlayableDirector timelineIntro;
    
    [Header("Referências do Player")]
    public GameObject player;
    public bool travarPlayerNoInicio = true;

    void Start()
    {
        if (timelineIntro != null)
        {
            // 1. Inicia a Timeline
            timelineIntro.Play();

            // 2. Trava o jogador se a opção estiver marcada
            if (travarPlayerNoInicio && player != null)
            {
                TravarJogador(true);
                
                // Agenda a liberação do jogador para quando a timeline acabar
                Invoke("LiberarJogador", (float)timelineIntro.duration);
            }
        }
        else
        {
            Debug.LogWarning("Nenhuma Timeline foi arrastada para o IntroCutsceneManager!");
        }
    }

    void TravarJogador(bool estado)
    {
        // Desativa o script de movimento
        var controller = player.GetComponent<ThirdPersonController>();
        if (controller != null) controller.enabled = !estado;

        // Desativa o componente físico (evita que ele caia ou trema na animação)
        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = !estado;

        // Garante que o Animator resete a velocidade para 0
        var anim = player.GetComponent<Animator>();
        if (anim != null) anim.SetFloat("Speed", 0);
    }

    void LiberarJogador()
    {
        Debug.Log("Cutscene finalizada. Jogador liberado!");
        TravarJogador(false);
    }
}