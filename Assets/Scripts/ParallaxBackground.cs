using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [Header("Configurações de Velocidade")]
    [Tooltip("Use valores menores para camadas mais distantes (ex: 0.05) e maiores para mais próximas (ex: 0.2)")]
    public float scrollSpeed = 0.1f;

    private Renderer meshRenderer;
    private Vector2 offset;

    void Awake()
    {
        meshRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        // Calcula o deslocamento contínuo usando Mathf.Repeat para evitar números gigantes com o tempo
        float yOffset = Mathf.Repeat(Time.time * scrollSpeed, 1f);
        offset = new Vector2(0f, yOffset);

        // Aplica o deslocamento na textura do material
        meshRenderer.material.mainTextureOffset = offset;
    }
}