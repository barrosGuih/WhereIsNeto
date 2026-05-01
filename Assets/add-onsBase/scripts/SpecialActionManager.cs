using UnityEngine;
using StarterAssets; // Para conversar com o ThirdPersonController
using System.Collections;
using System.Collections.Generic; // Necessário para usar Listas



public class SimpleEmoteManager : MonoBehaviour
{

    // Classe para organizar os dados de cada emote no Inspector
[System.Serializable]
public class EmoteData
{
    public string nomeDoEmote;      // Apenas para organizar no Unity
    public KeyCode tecla;           // Tecla que ativa (ex: Alpha6)
    public string nomeDoTrigger;    // O nome que você criou no Animator (ex: "Dance")
    public float duracao;           // Quanto tempo dura a animação
    public AudioSource somDoEmote;  // O áudio que deve tocar
}

    public static SimpleEmoteManager instance;

    [Header("Câmeras")]
    public GameObject cameraPrincipal; 
    public GameObject camera3Pessoa;   
    public Transform pivotEmote;   

    [Header("Referências")]
    public Animator animator;
    public StarterAssetsInputs inputs;

    [Header("Lista de Emotes")]
    public List<EmoteData> listaDeEmotes; // Aqui você adiciona os 4 emotes no Unity

    [Header("Configurações de Giro")]
    public float sensibilidadeMouse = 2f;

    public bool estaDancando = false;
    private float rotacaoX = 0f;
    private float rotacaoY = 0f;

    void Awake() { instance = this; }

    void Update()
    {
        // Se já estiver dançando, apenas controla a câmera e trava o movimento
        if (estaDancando)
        {
            ControlarCameraLivre();
            inputs.move = Vector2.zero;
            inputs.sprint = false;
            return;
        }

        // Percorre a lista para ver se alguma tecla configurada foi pressionada
        foreach (EmoteData emote in listaDeEmotes)
        {
            if (Input.GetKeyDown(emote.tecla))
            {
                StartCoroutine(RodarEmote(emote));
                break; // Para o loop assim que encontrar a tecla certa
            }
        }
    }

    void ControlarCameraLivre()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadeMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadeMouse;

        rotacaoY += mouseX;
        rotacaoX -= mouseY;
        rotacaoX = Mathf.Clamp(rotacaoX, -20f, 45f);

        pivotEmote.localRotation = Quaternion.Euler(rotacaoX, rotacaoY, 0f);
    }

    IEnumerator RodarEmote(EmoteData emote)
    {
        estaDancando = true;

        // 1. Troca de câmeras e Som
        cameraPrincipal.SetActive(false);
        camera3Pessoa.SetActive(true);
        
        if (emote.somDoEmote != null) emote.somDoEmote.Play();

        // 2. Toca animação específica
        animator.SetTrigger(emote.nomeDoTrigger);

        // 3. Espera o tempo definido para esse emote
        yield return new WaitForSeconds(emote.duracao);

        // 4. Volta ao normal
        camera3Pessoa.SetActive(false);
        cameraPrincipal.SetActive(true);
        
        if (emote.somDoEmote != null) emote.somDoEmote.Stop();
        
        // Reseta rotação do pivot
        pivotEmote.localRotation = Quaternion.identity;
        rotacaoX = 0; rotacaoY = 0;

        estaDancando = false;
    }
}