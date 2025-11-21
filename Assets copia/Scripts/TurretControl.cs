using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class TurretControl : MonoBehaviour
{
    [SerializeField] float firerate;
    [SerializeField] int Hp;
    [SerializeField] GameObject Target;
    [SerializeField] float FireRange;
    [SerializeField] float NextShootTimer;

    private bool InRange = false;


    protected virtual void Start()
    {
        NextShootTimer = 0f;
    }
    protected virtual void Update()
    {
        if (Target == null)
        {
            Target = GameObject.FindWithTag("Player");
            if (Target == null) return;
        }
        RotateToTarget();
        IsInRange();

        NextShootTimer -= Time.deltaTime;
        if (NextShootTimer <= 0f && InRange)
        {
            Fire();
            NextShootTimer = 1f / firerate;
        }
    }

    public bool IsInRange()
    {
        if (Vector3.Distance(transform.position, Target.transform.position) <= FireRange)
        {
            Debug.Log("Si");
            InRange = true;
            return true;
        }
        Debug.Log("no");
        return false;
    }

    protected void RotateToTarget()
    {
        Vector3 direction = Target.transform.position - transform.position;
        direction.y = 0f;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Lerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    protected abstract void Fire();

}
