using UnityEngine;
using UnityEngine.InputSystem;

public class Prova : MonoBehaviour {

    private string _prova = "Kekko gay;";

    private void Awake() {
        Debug.Log($"{gameObject.name} culo");
    }
    
    private void Start() {
        Debug.Log(_prova);
    }

    private void Update() {
        
    }
}
