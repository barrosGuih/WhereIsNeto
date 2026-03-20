using UnityEngine;

public class ColetaChave : MonoBehaviour
{
    // Variável estática para a porta conseguir ler
    public static bool temChave = false; 

    [Header("Configurações de UI")]
    public GameObject iconeNoHUD;    // A imagem da chave no Canvas
    public GameObject textoAperteE;  // Texto "Aperte E para coletar"

    private bool playerNaArea = false;

    void Update()
    {
        // Se estiver na área e apertar E
        if (playerNaArea && Input.GetKeyDown(KeyCode.E))
        {
            temChave = true; 
            if (iconeNoHUD != null) iconeNoHUD.SetActive(true);
            if (textoAperteE != null) textoAperteE.SetActive(false);
            
            Debug.Log("Chave coletada!");
            Destroy(gameObject); // Some com a chave do chão
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNaArea = true;
            if (textoAperteE != null) textoAperteE.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNaArea = false;
            if (textoAperteE != null) textoAperteE.SetActive(false);
        }
    }
}