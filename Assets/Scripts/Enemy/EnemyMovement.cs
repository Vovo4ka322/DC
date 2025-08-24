using UnityEngine;

public class EnemyMovement
{
   public void Move(Transform enemy, Transform target, float speed)
   {
       if(target == null)
           return;
       
       enemy.position = Vector3.MoveTowards(enemy.position, target.position, Time.deltaTime * speed);
   }
}
