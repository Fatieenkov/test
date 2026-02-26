using UnityEngine;

public class Player : MonoBehaviour
{
   public delegate void DamageEvent(int damage);
   public event DamageEvent OnDamageTaken;

   public void TakeDamage(int damage)
   {
	OnDamageTaken?.Invoke(damage);
   }
}

public class UIHealth : MonoBehaviour
{
    public Player player;
    
    private void OnEnable()
    {
	player.OnDamageTaken += UpdateUI;
    }
   
    private void OnDisable()
    {
	player.OnDamageTaken -= UpdateUI;
    }
 
    private void UpdateUI(int damage)
    {
	Debug.Log("Damage given: " + damage);
    }
}