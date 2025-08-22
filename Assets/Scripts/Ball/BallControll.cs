using System.Collections;
using UnityEngine;

public class BallControll : MonoBehaviour
{
    [Header("config")]
    [SerializeField] private GameInformation gameInformation;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private SoundEffectManager soundEffectManager;


    private bool CanStartTheGame;

    [Header("Physics Settings")]
    public float gravityScale = 1f;
    public float throwForceMultiplier = 5f;
    public float minDragDistance = 0.5f;

    [Header("Drag Settings")]
    public float maxDragDistance = 3f;
    public LineRenderer dragLine;
    public float dragTimeLimit = 1f;
    public float dragCooldown = 1f;

    private Rigidbody2D rb;
    private Vector2 dragStartPosition;
    private bool isDragging = false;
    private bool FirstDrag = true;
    private int? touchId = null;
    private float cooldownTimer;
    private bool isBallSelected = false;
    private float dragTimer;
    private bool isOnCooldown = false;

    void Start()
    {
        cooldownTimer = dragCooldown;
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        if (dragLine != null)
        {
            dragLine.positionCount = 2;
            dragLine.enabled = false;
        }

        CanStartTheGame = true;
    }

    void Update()
    {
        if (FindObjectOfType<GameManager>().heartChecker())
        {
            FindObjectOfType<GameManager>().NoHeartsToStartTheGame();
            return;
        }

        if (!CanStartTheGame) return;

        if (isOnCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0)
            {
                isOnCooldown = false;
                cooldownTimer = dragCooldown;
            }
        }

        HandleInput();


        if (isDragging)
        {
            if (FirstDrag) return;
            dragTimer += Time.deltaTime;
            if (dragTimer >= dragTimeLimit)
            {
                Vector2 currentPos = GetCurrentInputPosition();
                EndDrag(currentPos);
                isBallSelected = false;
            }
        }

        if (transform.position.y < -10f)
        {
            ResetBall();
        }
    }

    Vector2 GetCurrentInputPosition()
    {
        if (Application.isMobilePlatform && touchId.HasValue)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.fingerId == touchId.Value)
                {
                    return Camera.main.ScreenToWorldPoint(touch.position);
                }
            }
        }
        return Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    void HandleInput()
    {
        if (isOnCooldown) return;

        if (Application.isMobilePlatform)
        {
            HandleTouchInput();
        }
        else
        {
            HandleMouseInput();
        }
    }

    void HandleMouseInput()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                isBallSelected = true;
                StartDrag(mousePos);
            }
        }
        else if (Input.GetMouseButtonUp(0) && isDragging && isBallSelected)
        {
            EndDrag(mousePos);
            isBallSelected = false;
        }
        else if (isDragging && isBallSelected)
        {
            ContinueDrag(mousePos);
        }
    }

    void HandleTouchInput()
    {
        foreach (Touch touch in Input.touches)
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(touch.position);

            if (touch.phase == TouchPhase.Began && !touchId.HasValue && !isOnCooldown)
            {
                RaycastHit2D hit = Physics2D.Raycast(touchPos, Vector2.zero);
                if (hit.collider != null && hit.collider.gameObject == gameObject)
                {
                    touchId = touch.fingerId;
                    isBallSelected = true;
                    StartDrag(touchPos);
                    break;
                }
            }
            else if ((touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) &&
                    isDragging && touchId == touch.fingerId && isBallSelected)
            {
                ContinueDrag(touchPos);
            }
            else if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) &&
                    isDragging && touchId == touch.fingerId && isBallSelected)
            {
                EndDrag(touchPos);
                touchId = null;
                isBallSelected = false;
                break;
            }
        }
    }

    void StartDrag(Vector2 startPos)
    {
        if (isOnCooldown) return;

        if (FindObjectOfType<GameManager>().InDragHeartsEnded())
            return;


        FindObjectOfType<MenuManager>().HideMainMune();
        GetComponent<Animator>().enabled = false;
        GameManager.IsGameStarted = true;

        isDragging = true;
        dragStartPosition = transform.position;
        dragTimer = 0f;

        if (dragLine != null)
        {
            dragLine.enabled = true;
            dragLine.SetPosition(0, transform.position);
            dragLine.SetPosition(1, transform.position);
        }

        rb.gravityScale = 0;
        rb.velocity = Vector2.zero;
    }

    void ContinueDrag(Vector2 currentPos)
    {
        if (dragLine != null)
        {
            dragLine.SetPosition(0, transform.position);
            dragLine.SetPosition(1, currentPos);
        }
    }

    void EndDrag(Vector2 endPos)
    {
        if (!isDragging) return;

        gameManager.ScoreIncreaser(gameInformation.ScoreGain);
        soundEffectManager.BallBounceAudioPlay();

        isDragging = false;
        isOnCooldown = true;

        if (dragLine != null)
        {
            dragLine.enabled = false;
        }

        Vector2 dragDirection = (Vector2)transform.position - endPos;
        float dragDistance = dragDirection.magnitude;

        if (dragDistance >= minDragDistance)
        {
            rb.gravityScale = gameInformation.BallGravitysclae;
            float forceMagnitude = Mathf.Min(dragDistance, maxDragDistance) * throwForceMultiplier;
            rb.AddForce(dragDirection.normalized * forceMagnitude, ForceMode2D.Impulse);
        }
        else
        {
            rb.gravityScale = gameInformation.BallGravitysclae;
        }

        FirstDrag = false;
    }

    public void ResetBall()
    {
        GetComponent<TrailRenderer>().enabled = false;
        transform.position = Vector3.zero;
        rb.velocity = Vector2.zero;
        rb.gravityScale = 0f;
        isDragging = false;
        touchId = null;

        if (dragLine != null)
        {
            dragLine.enabled = false;
        }
        transform.rotation = Quaternion.identity;
        StartCoroutine(reset());
    }

    public void GameOverReset()
    {
        transform.position = Vector2.zero + new Vector2(10, 10);
        rb.gravityScale = 0f;
        GetComponent<TrailRenderer>().enabled = false;
        rb.velocity = Vector2.zero;
        isDragging = false;
        touchId = null;
    }

    private IEnumerator reset()
    {
        rb.freezeRotation = true;
        GetComponent<TrailRenderer>().enabled = false;
        yield return new WaitForSeconds(1f);
        GetComponent<TrailRenderer>().enabled = true;
        rb.freezeRotation = false;
    }


    public void CanStartTheGameMethod(string status)
    {
        if (status == "Active")
        {
            CanStartTheGame = true;
        }
        else if (status == "DeActive")
        {
            CanStartTheGame = false;
        }
    }

}