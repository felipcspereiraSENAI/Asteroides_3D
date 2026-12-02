using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayerInput))]
public class CraftController : MonoBehaviour
{
    [Header("Configurações de Movimento")]
    public float moveSpeed = 12f;
    public float xLimit = 12f;
    public float zMinLimit = -8f;
    public float zMaxLimit = 8f;

    [Header("Inclinação Visual")]
    public float tiltAngle = 30f;

    private Vector2 moveInput;
    private bool inputTeclas;

    // Callback nativo chamado automaticamente pelo PlayerInput (Behavior: Send Messages)
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        inputTeclas = true;

    }

    void Update()
    {
        
        
       if (Gamepad.current != null)
        {
            moveInput = Gamepad.current.leftStick.ReadValue();
        }
     
        // Aplica o movimento contínuo usando o último valor recebido pelo OnMove
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y) * moveSpeed * Time.deltaTime;
        transform.Translate(movement, Space.World);

        // Restringe a nave dentro dos limites da câmera
        float clampedX = Mathf.Clamp(transform.position.x, -xLimit, xLimit);
        float clampedZ = Mathf.Clamp(transform.position.z, zMinLimit, zMaxLimit);
        transform.position = new Vector3(clampedX, 0f, clampedZ);

        // Inclina a nave suavemente ao fazer curvas laterais
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, -moveInput.x * tiltAngle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over! Você bateu.");
            gameObject.SetActive(false);
            SceneManager.LoadScene("GamePlay");
        }
    }
}