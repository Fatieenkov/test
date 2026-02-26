using UnityEngine;	
using UnityEngine.Events;

public class ButtonTrigger : MonoBehaviour
{
    public UnityEvent OnButtonPressed;

    public void Press()
    {
        Debug.Log("Button pressed");
        OnButtonPressed.Invoke();
    }
}
