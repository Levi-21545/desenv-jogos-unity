using UnityEngine;

public class Character : MonoBehaviour
{
    // Controla as animações do personagem
    public Animator charAnimator { get; set; }

    [SerializeField]
    protected float movementSpeed;

    protected bool facingRight;

    public bool Attack { get; set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public virtual void Start()
    {
        charAnimator = GetComponent<Animator>();

        facingRight = true;
    }

    // Update is called once per frame
    public virtual void Update()
    {
        
    }

    public void ChangeDirection()
    {
        facingRight = !facingRight;

        // Inverte a escala do personagem para mudar direcao
        transform.localScale = new Vector3(
            transform.localScale.x * -1.0f,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    public virtual void OnTriggerEnter2D(Collider2D collision) {}
    public virtual void OnTriggerStay2D(Collider2D collision) {}
    public virtual void OnTriggerExit2D(Collider2D collision) {}

    public virtual void OnCollisionEnter2D(Collision2D collision) {}
    public virtual void OnCollisionStay2D(Collision2D collision) {}
    public virtual void OnCollisionExit2D(Collision2D collision) {}
}
