using UnityEditor.Build;
using UnityEngine;

namespace SignalVoid.Model
{
    [System.Serializable]
    public class SceneDestination
    {
        [SerializeField]
        private GameScenes scene;

        [SerializeField]
        private int spawnPointID;

        [SerializeField]
        private bool isInside;

        public GameScenes Scene => scene;
        public int SpawnPointID => spawnPointID;
        public bool IsInside => isInside;
    }
}