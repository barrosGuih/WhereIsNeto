using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MetalDoor : MonoBehaviour
{
    [SerializeField] bool canOpen;
    [SerializeField] GameObject thePlayer; // Arraste seu Player aqui
    [SerializeField] GameObject theCam;    // Arraste a Câmera da animação aqui

    void Update()
    {
        // Só permite abrir se estiver perto (canOpen)
        if(canOpen == true)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                canOpen = false; // Evita abrir várias vezes
                StartCoroutine(OpeningDoor());
            }
        }
    }

   void OnMouseOver()
   {
        // Trocamos PlayerCasting.distanceFromTarget por CollectManager.distanciaDoAlvo
        if(CollectManager.distanciaDoAlvo < 5)
        {
            canOpen = true;
            UIController.actionText = "Porta de Metal";
            UIController.commandText = "Abrir [E]";
            UIController.uiActive = true;
        }
        else
        {
            canOpen = false;
            // Só limpa a UI se ela estiver mostrando o texto desta porta
            if (UIController.actionText == "Porta de Metal")
            {
                UIController.uiActive = false;
            }
        }
   }

   void OnMouseExit()
   {
        canOpen = false;
        if (UIController.actionText == "Porta de Metal")
        {
            UIController.uiActive = false;
        }
   }

   IEnumerator OpeningDoor()
   {
        UIController.uiActive = false;
        
        // Desativa o jogador e ativa a câmera da porta
        if(theCam != null) theCam.SetActive(true);
        if(thePlayer != null) thePlayer.SetActive(false);

        yield return new WaitForSeconds(2);

        // Devolve o controle ao jogador
        if(thePlayer != null) thePlayer.SetActive(true);
        if(theCam != null) theCam.SetActive(false);
        
        // Opcional: Destruir o script ou o objeto se a porta for sumir
        // Destroy(gameObject); 
   }
}