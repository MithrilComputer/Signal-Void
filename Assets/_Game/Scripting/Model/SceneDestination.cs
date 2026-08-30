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

        public GameScenes Scene => scene;
        public int SpawnPointID => spawnPointID;
    }
}