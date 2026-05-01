using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using StarterAssets;

public class LobbyGameStarter : MonoBehaviour
{
    [Header("Configurações")]
    public PlayableDirector timeline;
    public string nomeDaCenaJogo;
    public ThirdPersonController player;

    [Header("Ponto Fixos")]
    public Transform marcadorPosicao; // Arraste o 'Posicao_Fixa_Cutscene' aqui

    private bool jaIniciou = false;

    public void IniciarSequenciaDeStart()
    {
        if (jaIniciou) return;
        jaIniciou = true;

        if (player != null)
        {
            // 1. Desativa controles físicos
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.enabled = false;

            // 2. O PULO DO GATO: Teleporta para o lugar exato da animação
            if (marcadorPosicao != null)
            {
                player.transform.position = marcadorPosicao.position;
                player.transform.rotation = marcadorPosicao.rotation;
            }

            player.GetComponent<Animator>().SetFloat("Speed", 0);
        }

        // 3. Toca a Timeline
        if (timeline != null)
        {
            timeline.Play();
            StartCoroutine(EsperarTimelineELoad());
        }
    }

    System.Collections.IEnumerator EsperarTimelineELoad()
    {
        while (timeline.state == PlayState.Playing)
        {
            yield return null;
        }
        SceneManager.LoadScene(nomeDaCenaJogo);
    }
}