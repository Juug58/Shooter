using UnityEngine;
using UnityEngine.AI;

public class Monster : MonoBehaviour
{
    public GameObject player;
    public NavMeshAgent navMesh;
    
    public float attackDistance = 7f; // Дистанция удара
    public float attackRate = 1.0f;    // Как часто бьет (раз в секунду)
    public float damage = 20f;         // Сколько ХП отнимает
    
    private float nextAttackTime;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("MainCamera");
        navMesh = GetComponent<NavMeshAgent>();
        
        if (navMesh != null) navMesh.speed = 5f; // Сделай его быстрее, если тупит
    }

    void Update()
    {
        if (player == null || navMesh == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance > attackDistance)
        {
            navMesh.isStopped = false;
            navMesh.SetDestination(player.transform.position);
        }
        else
        {
            navMesh.isStopped = true;
            if (Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackRate;
            }
        }
    }

    void AttackPlayer()
    {
        Life playerLife = player.GetComponent<Life>();
        if (playerLife != null)
        {
            playerLife.TakeDamage(damage); 
        }
    }
}