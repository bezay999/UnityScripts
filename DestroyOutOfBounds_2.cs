using System;
using UnityEngine;

public class DestroyOutOfBounds_2 : MonoBehaviour
{
 private static int livesOfPlayer = 3;

 
 private float topBound = 30;
 private float lowerBound = -10;
 private float rightBound = 25;

 private void LivesCounter() // this function shows in console how many lives you have 
 {
  if (livesOfPlayer > 0)
  {
   livesOfPlayer--;
   Debug.Log("You left 1 life. You still have: " + livesOfPlayer);
  }
  else
  {
   Debug.Log("Game Over");
  }
 }
 
 private void Update()
 {
  if (transform.position.z > topBound)
  {
   Destroy(gameObject);
   LivesCounter();
  }
  else if (transform.position.z < lowerBound)
   
  {
   Destroy(gameObject);
   LivesCounter();
  }
  else if(transform.position.x > rightBound)

  {
   Destroy(gameObject);
   LivesCounter();
  }
 }
}
