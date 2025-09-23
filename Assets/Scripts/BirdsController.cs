using UnityEngine;

public class BirdsController : MonoBehaviour
{
    public Transform birdLeft;
    public Transform birdRight;

    public float moveSpeed = 2f;
    public float sideMoveSpeed = 5f;

    private float targetDistance = 10f; // Başlangıçta 10 ve -10
    private const float minDistance = 3f;
    private const float maxDistance = 10f;

    private Vector2 dragStartPos;
    private bool isDragging = false;

    private void Update()
    {
        // Kendini Z+ yönüne hareket ettir
        transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

        // Q - Mesafeyi küçült
        if (Input.GetKey(KeyCode.Q))
            targetDistance = Mathf.MoveTowards(targetDistance, minDistance, sideMoveSpeed * Time.deltaTime);

        // E - Mesafeyi büyüt
        if (Input.GetKey(KeyCode.E))
            targetDistance = Mathf.MoveTowards(targetDistance, maxDistance, sideMoveSpeed * Time.deltaTime);

#if UNITY_EDITOR || UNITY_STANDALONE
        // Mouse ile kontrol (PC test için)
        if (Input.GetMouseButtonDown(0))
        {
            dragStartPos = Input.mousePosition;
            isDragging = true;
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            float dragX = ((Vector2)Input.mousePosition).x - dragStartPos.x;
            float normalized = dragX / Screen.width;
            targetDistance = Mathf.Clamp(targetDistance + normalized * sideMoveSpeed, minDistance, maxDistance);
            dragStartPos = Input.mousePosition; // sürekli güncelle
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
#endif

#if UNITY_ANDROID || UNITY_IOS
        // Dokunmatik kontrol
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                dragStartPos = touch.position;
                isDragging = true;
            }
            else if (touch.phase == TouchPhase.Moved && isDragging)
            {
                float dragX = touch.position.x - dragStartPos.x;
                float normalized = dragX / Screen.width;
                targetDistance = Mathf.Clamp(targetDistance + normalized * sideMoveSpeed, minDistance, maxDistance);
                dragStartPos = touch.position; // sürekli güncelle
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }
        }
#endif

        // Sol kuş ve sağ kuş hedef pozisyonlara hareket eder
        if (birdLeft != null)
            birdLeft.localPosition = Vector3.MoveTowards(birdLeft.localPosition,
                new Vector3(-targetDistance, birdLeft.localPosition.y, birdLeft.localPosition.z),
                sideMoveSpeed * Time.deltaTime);

        if (birdRight != null)
            birdRight.localPosition = Vector3.MoveTowards(birdRight.localPosition,
                new Vector3(targetDistance, birdRight.localPosition.y, birdRight.localPosition.z),
                sideMoveSpeed * Time.deltaTime);
    }
}
