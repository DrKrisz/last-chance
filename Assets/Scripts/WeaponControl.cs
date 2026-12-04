using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    [SerializeField] private Transform weaponPosition;
    [SerializeField] private GameObject weaponPrefab;
    [SerializeField] private float weaponDistance = 1.5f;

    private GameObject currentWeapon;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        currentWeapon = Instantiate(weaponPrefab, weaponPosition);
    }

    void Update()
    {
        if (currentWeapon == null || mainCam == null) return;

        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = 
            ((Vector2)mousePos - (Vector2)transform.position).normalized;

        float angle = Mathf.Atan2(direction.y, direction.x) 
            * Mathf.Rad2Deg;

        weaponPosition.position = 
            transform.position + (Vector3)direction * weaponDistance;

        weaponPosition.rotation = Quaternion.Euler(0f, 0f, angle);

        Vector3 localScale = currentWeapon.transform.localScale;

        localScale.y = direction.x < 0
            ? -Mathf.Abs(localScale.y)
            : Mathf.Abs(localScale.y);

        currentWeapon.transform.localScale = localScale;
    }
}