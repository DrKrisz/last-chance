using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    [SerializeField] private Transform weaponPosition;
    [SerializeField] private GameObject weaponPrefab;
    [SerializeField] private GameObject currentWeapon;
    [SerializeField] private Camera mainCam;

    void Start() 
    {
        mainCam = Camera.main;
        currentWeapon = Instantiate(weaponPrefab, weaponPosition);
    }

    void Update()
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direction = mousePos - currentWeapon.transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        currentWeapon.transform.rotation = Quaternion.Euler(0,0,angle);

        Vector3 localScale = currentWeapon.transform.localScale;
        localScale.y = (angle > 90f || angle < -90f)
            ? -Mathf.Abs(localScale.y)
            : Mathf.Abs(localScale.y);
        currentWeapon.transform.localScale = localScale;

        /* Debug.Log("Mouse Position: " + mousePos);
        Debug.Log("Direction: " + direction);
        Debug.Log("Angle: " + angle); */
    }
}
