using UnityEngine;
using System;

public class Door : MonoBehaviour
{
    public Action OnDoorOpened;

    public void Open()
    {
	Debug.Log("Door is opened");
	OnDoorOpened?.Invoke();
    }
}

public class SoundSystem : MonoBehaviour
{
    public Door door;
   
    private void OnEnable()
    {
	door.OnDoorOpened += PlaySound;
    }
   
    private void OnDisable()
    {
	door.OnDoorOpened -= PlaySound;
    }

    private void PlaySound()
    {
	Debug.Log("Door made a sound");
    }
}