using System;
using UnityEngine;

namespace DefaultNamespace {
    public class Astronave : MonoBehaviour {
        private void Awake() {
            gameObject.transform.Translate(10, 5, 0);
        }
    }
}