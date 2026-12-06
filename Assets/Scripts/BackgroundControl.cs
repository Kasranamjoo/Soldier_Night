
using UnityEngine;

public class BackgroundControl : MonoBehaviour
{
    [SerializeField] float speed = 0.3f;

    private Vector3 lastPlayerPos;

    Material mat;

    Transform player;

    Vector3 lastPos, nextPos;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        mat = GetComponent<SpriteRenderer>().material;
        lastPlayerPos = player.position;
    }

    void Update()
    {
        
        float deltaX = player.position.x - lastPlayerPos.x;
        float deltay = player.position.x - lastPlayerPos.x;

        mat.mainTextureOffset += new Vector2(deltaX * speed, deltay * speed);

        lastPlayerPos = player.position;
        
    }
}
