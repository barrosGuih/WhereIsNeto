using UnityEngine;

public class flashLightController : MonoBehaviour
{
    public Light luzDaLanterna; // Arraste a Spot Light aqui
    public AudioSource somClique; // Opcional: som de ligar/desligar
    private bool ligada = false;

    void Update()
    {
        // Só funciona se o objeto da lanterna estiver ativo (na mão)
        if (Input.GetKeyDown(KeyCode.F))
        {
            AlternarLanterna();
        }
    }

    void AlternarLanterna()
    {
        ligada = !ligada;
        if (luzDaLanterna != null) luzDaLanterna.enabled = ligada;
        if (somClique != null) somClique.Play();
    }
    
    // Opcional: Desliga a luz automaticamente ao guardar a lanterna
    void OnDisable()
    {
        ligada = false;
        if (luzDaLanterna != null) luzDaLanterna.enabled = false;
    }
}