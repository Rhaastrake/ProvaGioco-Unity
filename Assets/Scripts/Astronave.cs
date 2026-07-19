using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace {
    public class Astronave : MonoBehaviour {
        
        private Rigidbody2D _navicella;
        private float _movementForce = 250f;
        private float _torqueForce = 100f;
        
        private void Awake() {
            
            _navicella = GetComponent<Rigidbody2D>();
            Debug.Log($"{gameObject.name} culo " );

        }

        private void Start() {
            
        }
        
        private void FixedUpdate() {
        
            if (Keyboard.current.wKey.isPressed ||  Keyboard.current.upArrowKey.isPressed) {
                Debug.Log("Su");
                _navicella.AddForce(transform.up * (_movementForce * Time.fixedDeltaTime));
            }
            if (Keyboard.current.sKey.isPressed ||  Keyboard.current.downArrowKey.isPressed) {
                Debug.Log("Giù");
            }
            if (Keyboard.current.aKey.isPressed ||  Keyboard.current.leftArrowKey.isPressed) {
                Debug.Log("Sinistra");
                _navicella.AddTorque(+_torqueForce * Time.deltaTime);
            }
            if (Keyboard.current.dKey.isPressed ||  Keyboard.current.rightArrowKey.isPressed) {
                Debug.Log("Destra");
                _navicella.AddTorque(-_torqueForce * Time.deltaTime);
            }
        }
    }
}