using UnityEngine;

public class Player : MonoBehaviour
{
    private const string AxisHorizontal = "Horizontal";
    private const string AxisVertical = "Vertical";

    [Range(1f, 20f)]
    [SerializeField]
    private float Speed = 10f;

    [SerializeField]
    private float PaddingHorizontal = 1f;

    [SerializeField]
    private float PaddingVertical = 1f;

    private float xMinPosition;
    private float xMaxPosition;
    private float yMinPosition;
    private float yMaxPosition;

    private void Move()
    {
        var deltaX = Input.GetAxis(AxisHorizontal) * Time.deltaTime * Speed;
        var deltaY = Input.GetAxis(AxisVertical) * Time.deltaTime * Speed;

        var nextXPosition = Mathf.Clamp(transform.position.x + deltaX, xMinPosition, xMaxPosition);
        var nextYPosition = Mathf.Clamp(transform.position.y + deltaY, yMinPosition, yMaxPosition);

        transform.position = new Vector2(nextXPosition, nextYPosition);
    }

    private void SetUpMoveBoundaries()
    {
        Camera gameCamera = Camera.main;
        xMinPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + PaddingHorizontal;
        xMaxPosition = gameCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - PaddingHorizontal;
        yMinPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y + PaddingVertical;
        yMaxPosition = gameCamera.ViewportToWorldPoint(new Vector3(0, 1, 0)).y - PaddingVertical;
    }

    // Start is called before the first frame update
    private void Start()
    {
        SetUpMoveBoundaries();
    }

    // Update is called once per frame
    private void Update()
    {
        Move();
    }
}