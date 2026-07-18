using UnityEngine;
using UnityEngine.InputSystem;

public class Prova : MonoBehaviour {

    private string _prova = "Kekko gay;";

    private void Awake() {
        Debug.Log($"{gameObject.name} culo " );
        gameObject.transform.Translate(5, 0, 0);
    }
    
    private void Start() {
        Debug.Log(_prova);
    }

    private void Update() {
        if (Keyboard.current.wKey.isPressed ||  Keyboard.current.upArrowKey.isPressed) {
            Debug.Log("Su");
        }
        if (Keyboard.current.sKey.isPressed ||  Keyboard.current.downArrowKey.isPressed) {
            Debug.Log("Giù");
        }
        if (Keyboard.current.aKey.isPressed ||  Keyboard.current.leftArrowKey.isPressed) {
            Debug.Log("Sinistra");
        }
        if (Keyboard.current.dKey.isPressed ||  Keyboard.current.rightArrowKey.isPressed) {
            Debug.Log("Destra");
        }
    }
}
