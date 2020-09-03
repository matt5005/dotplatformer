using Assets.Scripts;
using UnityEngine;

public class Attacker : MonoBehaviour
{
    [Range(0f, 2f)]
    [SerializeField]
    private float Speed = 1f;

    // Start is called before the first frame update
    private void Start()
    {
    }

    // Update is called once per frame
    private void Update()
    {
        transform.Translate(Vector2.down * Time.deltaTime * Speed);
    }
}