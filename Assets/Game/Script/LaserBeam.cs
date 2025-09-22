using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserBeam
{
    //Vector3 pos, dir;
    GameObject laserObj;
    LineRenderer laser;
    public List<Vector3> laserIndices = new List<Vector3>();
    public LaserBeam(Vector3 pos, Vector3 dir, Material material, GameObject gamee, LayerMask lm)
    {
        this.laserObj = gamee;        
        this.laser = this.laserObj.GetComponent(typeof(LineRenderer)) as LineRenderer;
        this.laser.startWidth = 0.1f;
        this.laser.endWidth = 0.1f;
        this.laser.material = material;
        this.laser.startColor = Color.green;
        this.laser.endColor = Color.green;

        CastRay(pos, dir, laser, lm);
    }
    void CastRay(Vector3 pos, Vector3 dir, LineRenderer laser, LayerMask lm)
    {
        laserIndices.Add(pos);
        Ray ray = new Ray(pos, dir);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 30, lm))
        {
            CheckHit(hit, dir, laser,lm);
        }
        else
        {
            laserIndices.Add(ray.GetPoint(30));
            UpdateLaser();
        }
    }
    void UpdateLaser()
    {
        int count = 0;
        laser.positionCount = laserIndices.Count;

        foreach (Vector3 idx in laserIndices)
        {
            laser.SetPosition(count, idx);
            count++;
        }
    }
    void CheckHit(RaycastHit hitInfo, Vector3 direction, LineRenderer laser, LayerMask ml)
    {
        //Debug.Log("RauycAst---------Hit----->" + hitInfo.collider.gameObject.tag);
        if (hitInfo.collider.gameObject.tag == "Mirror" && laserIndices.Count < Shoot.reflactionCount)
        {
            //Debug.Log("Enter-------Ray------->>");
            Vector3 pos = hitInfo.point;
            Vector3 dir = Vector3.Reflect(direction, hitInfo.normal);
            CastRay(pos, dir, laser, ml);
        }
        else
        {
            laserIndices.Add(hitInfo.point);
            UpdateLaser();
        }
    }
}
