using UnityEngine;
using System.Collections;

public class LookMoveTo : MonoBehaviour
{
    public GameObject ground;
    private Transform _camera;

    void Start()
    {
        _camera = Camera.main.transform;
    }


    void Update()
    {
        Ray ray;
        RaycastHit[] hits;
        GameObject hitObject;

        Debug.DrawRay(_camera.position, _camera.rotation *
           Vector3.forward * 100.0f);

        ray = new Ray(_camera.position, _camera.rotation *
           Vector3.forward);
        hits = Physics.RaycastAll(ray);
        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit hit = hits[i];
            hitObject = hit.collider.gameObject;
            if (hitObject == ground)
            {
                Debug.Log("Hit (x,y,z): " + hit.point.ToString("F2"));
                transform.position = hit.point;
            }
        }
    }
}
