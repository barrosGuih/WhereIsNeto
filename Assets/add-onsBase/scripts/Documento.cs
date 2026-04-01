using UnityEngine;

public class Documento : MonoBehaviour
{
    [Header("Configurações da Nota")]
    public string tituloDaCarta = "Nota 01"; // Nome que aparecerá no botão
    
    [TextArea(8, 15)]
    public string conteudoTexto = "Escreva o texto aqui...";

    public void Ler()
    {
        if (DocumentManager.instance != null)
        {
            // Envia o título e o texto para o Gerenciador
            DocumentManager.instance.AbrirDocumento(tituloDaCarta, conteudoTexto);
        }
    }
}