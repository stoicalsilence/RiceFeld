using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Unit : MonoBehaviour
{
    [Header("Team")]
    public int team; // 0 = neutral, 1 = player, 234... other teams

    [Header("Information")]
    public string unitName;
    public string description;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public Vector3 anchorPosition;
    public float unitY;
    public float rotationSpeed = 8f;

    private Vector3 roamTarget;
    private float nextRoamTime;

    [Header("Combat")]
    public float visionRange = 8f;
    public float attackRange = 2f;
    public float damage = 10f;
    public float attackCooldown = 1f;
    public Health health;

    private float lastAttackTime;
    private Transform currentTarget;

    [Header("Detection")]
    public float scanInterval = 0.5f;
    private float nextScanTime;

    [Header("Selection")]
    public bool isSelected;
    public GameObject selectGraphic;

    private Animator anim;
    public AnimationClip attackAnim;
    private Rigidbody rb;
    private Vector3 lastPosition;

    public enum UnitState
    {
        Idle,
        Chasing,
        Attacking,
        Returning
    }

    public UnitState state;

    private void Start()
    {
        anim = GetComponent<Animator>();
        health = GetComponent<Health>();
        rb = GetComponent<Rigidbody>();
        anchorPosition = transform.position;
        anchorPosition.y = unitY;

        transform.position = new Vector3(transform.position.x, unitY, transform.position.z);
    }

    void Update()
    {
        ScanForEnemies();

        RotateTowardsTarget();

        float movement = (transform.position - lastPosition).magnitude;

        anim.SetBool("IsMoving", movement > 0.001f);

        lastPosition = transform.position;

        switch (state)
        {
            case UnitState.Idle:
                IdleUpdate();
                break;

            case UnitState.Chasing:
                ChaseUpdate();
                break;

            case UnitState.Attacking:
                AttackUpdate();
                break;

            case UnitState.Returning:
                ReturnUpdate();
                break;
        }
    }

    void ScanForEnemies()
    {
        if (Time.time < nextScanTime) return;
        nextScanTime = Time.time + scanInterval;

        Collider[] hits = Physics.OverlapSphere(transform.position, visionRange);

        foreach (Collider c in hits)
        {
            Unit other = c.GetComponent<Unit>();

            if (other != null && other.team != team)
            {
                currentTarget = other.transform;
                state = UnitState.Chasing;
                return;
            }
        }
    }

    void IdleUpdate()
    {
        float dist = Vector3.Distance(transform.position, anchorPosition);

        if (dist > 0.2f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                anchorPosition,
                moveSpeed * Time.deltaTime
            );
        }

        if (currentTarget != null)
            state = UnitState.Chasing;
    }

    void ChaseUpdate()
    { 
        if (currentTarget == null)
        {
            state = UnitState.Returning;
            return;
        }

        float dist = Vector3.Distance(transform.position, currentTarget.position);

        if (dist <= attackRange)
        {
            state = UnitState.Attacking;
            return;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            currentTarget.position,
            moveSpeed * Time.deltaTime
        );

        if (dist > visionRange)
        {
            currentTarget = null;
            state = UnitState.Returning;
        }
    }

    void AttackUpdate()
    {
        if (currentTarget == null)
        {
            state = UnitState.Returning;
            return;
        }

        float dist = Vector3.Distance(transform.position, currentTarget.position);

        if (dist > attackRange)
        {
            state = UnitState.Chasing;
            return;
        }

        if (Time.time - lastAttackTime > attackCooldown)
        {
            anim.Play(attackAnim.name);
            currentTarget.GetComponent<Health>().TakeDamage(damage);
            lastAttackTime = Time.time;
        }
    }

    void ReturnUpdate()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            anchorPosition,
            moveSpeed * Time.deltaTime
        );

        float dist = Vector3.Distance(transform.position, anchorPosition);

        if (dist < 0.1f)
        {
            state = UnitState.Idle;
        }
    }

    public void SetSelected(bool value)
    {
        isSelected = value;

        if (isSelected)
        {
            selectGraphic.SetActive(true);
        }
        else
        {
            selectGraphic.SetActive(false);
        }
    }

    void RotateTowardsTarget()
    {
        Vector3 targ = currentTarget ? currentTarget.position : anchorPosition;

        Vector3 direction = (targ - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            targetRotation *= Quaternion.Euler(0f, -180f, 0f);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime / 10
            );
        }
    }
}
