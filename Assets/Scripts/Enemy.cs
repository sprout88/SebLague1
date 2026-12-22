using UnityEngine;
using System.Collections;

[RequireComponent (typeof (UnityEngine.AI.NavMeshAgent))]
public class Enemy : LivingEntity {
    UnityEngine.AI.NavMeshAgent pathfinder;
    Transform target;

    protected override void Start() {
        base.Start();
        pathfinder = GetComponent<UnityEngine.AI.NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
        StartCoroutine(UpdatePath());
    }

    void Update() {
    }

    IEnumerator UpdatePath() {
        float refreshRate = 1;
        while (target != null){
            Vector3 targetPosition = new Vector3(target.position.x,0,target.position.z);
            if(!dead){
                pathfinder.SetDestination(target.position);
            }
            yield return new WaitForSeconds(refreshRate);
        }
    }
}
