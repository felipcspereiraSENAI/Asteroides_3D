using UnityEngine;

public class MovimentoAsteroide : MonoBehaviour
{
    public float speed = 15f;
    public float destroyZ = -14f; // Ponto abaixo da borda inferior da câmera
    private Vector3 rotationAxis;

    void Start()
    {
        rotationAxis = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
    }

    void Update()
    {
        // Desce na tela (eixo Z negativo)
        transform.Translate(Vector3.back * speed * Time.deltaTime, Space.World);
        
        // Gira em 3D enquanto desce
        transform.Rotate(rotationAxis * 60f * Time.deltaTime);

        if (transform.position.z < destroyZ)
        {
            Destroy(gameObject);
        }
    }
}