using UnityEngine;

public class IzquierdaDerecha : MonoBehaviour
{
    public float speed = 5f;

    private Vector2 movement;
    private Animator animator;


    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        transform.position += (Vector3)movement.normalized * speed * Time.deltaTime;

        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);
    }
   
}
