using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DoorSystem : MonoBehaviour
{
    [Header("Configurações da Porta")]
    public bool estaTrancada = false;
    public float anguloAbertura = 90f;
    public float velocidade = 2f;

    [Header("Sons (Opcional)")]
    public AudioSource emissorSom;
    public AudioClip somAbrir;
    public AudioClip somFechar;
    public AudioClip somTrancada;

    private bool estaAberta = false;
    private Quaternion rotacaoFechada;
    private Quaternion rotacaoAberta;
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
        // Salva a rotação inicial (fechada)
        rotacaoFechada = transform.localRotation;
        // Calcula a rotação aberta baseado no ângulo
        rotacaoAberta = Quaternion.Euler(0, anguloAbertura, 0) * rotacaoFechada;
    }

    void Update()
    {
        // Suaviza o movimento da porta para a posição alvo
        Quaternion alvo = estaAberta ? rotacaoAberta : rotacaoFechada;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, alvo, Time.deltaTime * velocidade);

        // Interação com a tecla E
        if (estaPerto && Input.GetKeyDown(KeyCode.E))
        {
            TogglePorta();
        }
    }

    private bool estaPerto = false;

    void OnMouseOver()
    {
        if (PlayerCasting.distanceFromTarget < 3)
        {
            estaPerto = true;
            
            // Ativa borda branca (Linework Lite)
            if(rend != null) rend.renderingLayerMask = 2;

            UIController.actionText = estaTrancada ? "Porta Trancada" : "Porta";
            UIController.commandText = "Interagir";
            UIController.uiActive = true;
        }
        else
        {
            DesativarEfeito();
        }
    }

    void OnMouseExit()
    {
        DesativarEfeito();
    }

    void DesativarEfeito()
    {
        estaPerto = false;
        if(rend != null) rend.renderingLayerMask = 1;
        UIController.uiActive = false;
    }

    public void TogglePorta()
    {
        if (estaTrancada)
        {
            if (emissorSom && somTrancada) emissorSom.PlayOneShot(somTrancada);
            return;
        }

        estaAberta = !estaAberta;

        // Toca o som de acordo com o estado
        if (emissorSom)
        {
            AudioClip clipParaTocar = estaAberta ? somAbrir : somFechar;
            if (clipParaTocar) emissorSom.PlayOneShot(clipParaTocar);
        }
    }
}