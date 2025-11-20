using UnityEngine;

public class RotateWeapon : MonoBehaviour
{
    [SerializeField]
    public Transform circleTransform;
    public float rotationSpeed = 100f;
    public Vector3 rotationAxis = Vector3.up;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (circleTransform != null)
        {
            transform.RotateAround(circleTransform.position, new Vector3(rotationAxis.x, rotationAxis.y, rotationAxis.z), rotationSpeed * Time.deltaTime);
        } 
    }
}
