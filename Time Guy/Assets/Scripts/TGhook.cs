using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TGhook : MonoBehaviour
{
    public DistanceJoint2D joint;
    Vector3 targetPos;
    public float hookDis;
    public LayerMask hookMask;
    public Camera cam;
    public LineRenderer line;

    [SerializeField]
    private TGmove tgmove;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float inx = Input.GetAxis("Horizontal1");
        float iny = Input.GetAxis("Vertical1");
        bool isGamepad = (Mathf.Abs(inx) > 0.1f || Mathf.Abs(iny) > 0.1f);

        if (isGamepad)
        {
             Vector3 aimDir = new Vector3(inx, iny, 0).normalized;
             targetPos = transform.position + aimDir * 10f;
        }
        else
        {
             targetPos = cam.ScreenToWorldPoint(Input.mousePosition);
             targetPos.z = 0;
        }

        if (Input.GetMouseButtonDown(1) || Input.GetButtonDown("Fire2"))
        {
            Fire();
        }

        if (!Input.GetMouseButton(1) && !Input.GetButton("Fire2"))
        {
            //joint.enabled = false;
            //tgmove.groundSet(false);
        }
    }

    void Fire()
    {
        Debug.Log("Fire Hook");
        // targetPos is already set in Update
        RaycastHit2D hit = Physics2D.Raycast(transform.position, targetPos-transform.position, Mathf.Infinity, hookMask);

        if (hit.collider != null)
        {
            joint.enabled = true;    
            joint.connectedAnchor = hit.point;
            joint.distance = 10;
            //joint.distance = Mathf.Sqrt(Mathf.Abs(hit.point.x - transform.position.x) * Mathf.Abs(hit.point.x - transform.position.x)) + (Mathf.Abs(hit.point.y - transform.position.y) * Mathf.Abs(hit.point.y - transform.position.y));
            //tgmove.groundSet(true);
        }
        
        /*
        Vector3 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 dir = mousePos - transform.position;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, Mathf.Infinity, hookMask);

        if (hit.collider != null)
        {
            DistanceJoint2D newRope = gameObject.AddComponent<DistanceJoint2D>();
            newRope.enableCollision = false;
            newRope.connectedAnchor = hit.point;
            newRope.enabled = true;

            
            
        }
        */
    }
}
