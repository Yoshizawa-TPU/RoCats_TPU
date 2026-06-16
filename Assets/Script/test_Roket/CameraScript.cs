using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    public float minX;
    public float maxX;
    public float minY;
    public float maxY;

    public float zoom = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        offset = transform.position - player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 targetPos = player.transform.position + offset;
        targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);
        transform.position = targetPos;

        //var scroll = Input.mouseScrollDelta.y;
        //offset += Vector3.forward * scroll * zoom * Time.deltaTime;

        //if (Input.GetKey(KeyCode.UpArrow))
        //{
        //    offset += Vector3.up * Time.deltaTime;
        //}
        //if (Input.GetKey(KeyCode.DownArrow))
        //{
        //    offset += Vector3.down * Time.deltaTime;
        //}
        //if (Input.GetKey(KeyCode.LeftArrow))
        //{
        //    offset += Vector3.left * Time.deltaTime;
        //}
        //if (Input.GetKey(KeyCode.RightArrow))
        //{
        //    offset += Vector3.right * Time.deltaTime;
        //}
    }
}
