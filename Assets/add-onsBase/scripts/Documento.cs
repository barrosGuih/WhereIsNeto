using UnityEngine;

public class Documento : MonoBehaviour
{
    [Header("Configurações da Nota")]
    public string nomeDoDocumento = "Nota Velha";
    
    [TextArea(8, 15)] // Cria uma caixa de texto grande no Inspector
    public string conteudoTexto = "Escreva o texto da carta aqui...";

    public void Ler()
    {
        if (DocumentManager.instance != null)
        {
            DocumentManager.instance.AbrirDocumento(conteudoTexto);
        }
    }
}