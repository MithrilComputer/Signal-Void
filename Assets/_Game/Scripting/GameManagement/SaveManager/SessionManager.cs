using Assets._Game.Scripting.Collections;
using UnityEngine;

namespace Assets._Game.Scripting.GameManagement.SaveManager
{
    public class SessionManager : MonoBehaviour
    {
        public static SessionManager Instance { get; private set; }

        public SessionState State { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            State = new SessionState();


        }


    }
}
