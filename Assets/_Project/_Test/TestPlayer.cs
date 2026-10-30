using UnityEngine;
using UnityEngine.InputSystem;

public class TestPlayer : MonoBehaviour
{
    [SerializeField] private float speed = 10f;

    void Update()
    {

        if (Keyboard.current != null && Keyboard.current.wKey.isPressed)
        {
            transform.Translate(transform.forward * speed * Time.deltaTime);
        }
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("end"))
        {
            Debug.Log($"DETECTED: END TRIGGER");
            if (LevelManager.Instance != null)
                LevelManager.Instance.CompleteCurrentLevel();
        }else if (other.CompareTag("Fail"))
        {
            if(GameManager.Instance != null)
            {
                GameManager.Instance.FailLevel();
            }
        }
    }
}
