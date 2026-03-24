using UnityEngine;

public class TotemController : MonoBehaviour
{
    [Header("Efeito do Totem")]
    public GameObject efeitoVisual; // Luz ou partículas
    public AudioSource somAtivacao;
    private bool ativo = false;

    void Update()
    {
        // Só funciona quando o Totem está na mão (Active)
        if (Input.GetKeyDown(KeyCode.F))
        {
            ativo = !ativo;
            if (efeitoVisual != null) efeitoVisual.SetActive(ativo);
            if (somAtivacao != null && ativo) somAtivacao.Play();
        }
    }

    // Reseta quando o item é guardado
    void OnDisable()
    {
        ativo = false;
        if (efeitoVisual != null) efeitoVisual.SetActive(false);
    }
}