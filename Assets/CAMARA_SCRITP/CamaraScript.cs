using UnityEngine;

public class CamaraScript : MonoBehaviour
{
    public Transform jugador;
    public float smoothSpeed = 5f;

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 targetPosition = new Vector3(
            jugador.position.x,
            jugador.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime);
    }
}
