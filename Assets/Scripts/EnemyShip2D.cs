using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyShip2D : Ship2D
{
    [SerializeField] private float sensorDistance = 1.0f;

    private Ship2D targetShip = null;
    void Update()
    {
        //targetShip = UpdateRayCastSensor();
        targetShip = UpdateCircleSensor();
        transform.Translate(transform.right * speed * Time.deltaTime, Space.World);

        float angle = transform.eulerAngles.z;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        StartCoroutine(ShootCR());
    }

    Ship2D UpdateRayCastSensor()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, transform.right, sensorDistance);
        Debug.DrawRay(transform.position, transform.right * sensorDistance);

        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent<Ship2D>(out Ship2D ship))
            {
                return ship;
            }
        }

        return null;
    }

    Ship2D UpdateCircleSensor()
    {
        Collider2D collider = Physics2D.OverlapCircle(transform.position, sensorDistance);
        Debug.DrawRay(transform.position, transform.right * sensorDistance);

        if (collider != null)
        {
            if (collider.TryGetComponent<Ship2D>(out Ship2D ship))
            {
                return ship;
            }
        }

        return null;
    }

    public IEnumerator ShootCR()
    {
        yield return new WaitForSeconds(2.0f);
        Instantiate(missilePrefab, emission.position, transform.rotation);
       

    }
}
