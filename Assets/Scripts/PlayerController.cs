using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float maxX;
    [Header(" Contol Settings ")]
    private float clickedScreenX;
    private float clickedPlayerX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        ManageContol();
    }

    private void ManageContol()
    {
        if (Input.GetMouseButtonDown(0))
        {
            clickedScreenX = Input.mousePosition.x;
            clickedPlayerX = transform.position.x;
        }else if(Input.GetMouseButton(0)){
            float XDiference = Input.mousePosition.x - clickedScreenX;
            XDiference /= Screen.width;
            XDiference *= moveSpeed;
            float newXPossition = Mathf.Clamp(clickedPlayerX + XDiference, -maxX, maxX);
            transform.position = new Vector2(newXPossition, transform.position.y);
            Debug.Log("X diference = " + XDiference);
        }
    }
}
