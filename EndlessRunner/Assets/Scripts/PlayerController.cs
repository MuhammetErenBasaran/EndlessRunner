using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Şerit Ayarları")]
    public float laneDistance = 2.5f;
    public float lateralSpeed = 12f;

    [Header("Durum")]
    public bool isAlive = true;

    public Animator anim;

    private int currentLane = 1;
    private Rigidbody rb;
    private Vector3 targetPos;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = false;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        if (anim == null)
            anim = GetComponentInChildren<Animator>();
    }

    void Update()
{
    if (!isAlive) return;
    HandleInput();

    // TEST: Space'e basınca ölüm animasyonu
    if (Input.GetKeyDown(KeyCode.Space))
    {
        Die();
    }
}
    void FixedUpdate()
    {
        if (!isAlive) return;

        float targetX = (currentLane - 1) * laneDistance;
        Vector3 current = rb.position;
        Vector3 target = new Vector3(targetX, current.y, current.z);
        Vector3 newPos = Vector3.MoveTowards(current, target, lateralSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
    }

    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
            currentLane = Mathf.Clamp(currentLane - 1, 0, 2);

        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
            currentLane = Mathf.Clamp(currentLane + 1, 0, 2);
    }

    void OnCollisionEnter(Collision collision)
{
    if (!isAlive) return; // ← Zaten ölüyse hiçbir şey yapma

    string tag = collision.gameObject.tag;
    string name = collision.gameObject.name;

    if (tag == "Ground") return;
    if (tag == "Untagged") return;

    Debug.Log("ÇARPIŞMA: " + name + " TAG: " + tag);

    if (tag == "Obstacle") Die();
    if (tag == "Enemy") Die();
}
    void OnTriggerEnter(Collider other)
{
    Debug.Log("Trigger: " + other.gameObject.name);

    if (other.CompareTag("Finish"))
    {
        Debug.Log("FİNİŞ!");
        GameManager.instance.WinGame();
    }
}

    public void Die()
{
    if (!isAlive) return;
    isAlive = false;

    rb.linearVelocity = Vector3.zero;
    rb.isKinematic = true;

    if (anim != null)
    {
        anim.enabled = true;
        anim.ResetTrigger("Die");
        anim.SetTrigger("Die");
        Debug.Log("Trigger gönderildi! Animator enabled: " + anim.enabled + " Controller: " + anim.runtimeAnimatorController);
    }

    if (GameManager.instance != null)
        GameManager.instance.GameOver();
}
}