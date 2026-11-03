using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Assets._Game.Scripting.Player
{
    internal class PlayerFootstepManager : MonoBehaviour
    {
        [SerializeField]
        private PlayerMovementController movementController;

        [SerializeField]
        private List<FootstepMaterial> footstepMaterials;

        private AudioSource audioSource;

        private AudioClip stepClipA;
        private AudioClip stepClipB;

        [SerializeField]
        private AudioClip defaultStepSound;

        private float distanceSinceStep = 0f;

        [SerializeField]
        private float stepDistance = 3f;

        [SerializeField]
        private float pitchVariation = 0.2f;

        private void Start()
        {
            movementController = GetComponent<PlayerMovementController>();
            audioSource = GetComponent<AudioSource>();
        }

        private void Update()
        {
            if (!movementController.IsMoving || !movementController.IsGrounded)
                return;

            distanceSinceStep += movementController.CurrentSpeed * Time.deltaTime;

            if (distanceSinceStep >= stepDistance)
            {
                distanceSinceStep %= stepDistance;
                PlayFootstepSound();
            }
        }

        private TerrainLayer GetTerrainLayer(Terrain terrain, Vector3 position)
        {
            TerrainData data = terrain.terrainData;

            Vector3 relative = position - terrain.transform.position;

            int x = Mathf.Clamp(Mathf.FloorToInt(relative.x / data.size.x * data.alphamapWidth), 0, data.alphamapWidth - 1);

            int z = Mathf.Clamp(Mathf.FloorToInt(relative.z / data.size.z * data.alphamapHeight), 0, data.alphamapHeight - 1);

            float[,,] weights = data.GetAlphamaps(x, z, 1, 1);

            int dominantLayer = 0;
            float highestWeight = 0f;

            for (int i = 0; i < data.alphamapLayers; i++)
            {
                if (weights[0, 0, i] > highestWeight)
                {
                    highestWeight = weights[0, 0, i];
                    dominantLayer = i;
                }
            }

            return data.terrainLayers[dominantLayer];
        }

        private void SetCurrentFootstepSound()
        {
            RaycastHit hit;

            if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.5f))
            {
                if (hit.collider is TerrainCollider terrainCollider)
                {
                    Terrain terrain = terrainCollider.GetComponent<Terrain>();

                    TerrainLayer layer = GetTerrainLayer(terrain, hit.point);

                    foreach (FootstepMaterial footstepMaterial in footstepMaterials)
                    {
                        if (footstepMaterial.terrainLayers.Contains(layer))
                        {
                            stepClipA = footstepMaterial.footstepSoundA;
                            stepClipB = footstepMaterial.footstepSoundB;
                            return;
                        }
                    }

                    stepClipA = defaultStepSound;
                    stepClipB = defaultStepSound;
                }
                else
                {
                    Renderer renderer = hit.collider.GetComponent<Renderer>();

                    if (renderer == null)
                    {
                        stepClipA = defaultStepSound;
                        stepClipB = defaultStepSound;
                        return;
                    }

                    Material material = renderer.sharedMaterial;

                    foreach (FootstepMaterial footstepMaterial in footstepMaterials)
                    {
                        if (footstepMaterial.materials.Contains(material))
                        {
                            stepClipA = footstepMaterial.footstepSoundA;
                            stepClipB = footstepMaterial.footstepSoundB;
                            return;
                        }
                    }

                    stepClipA = defaultStepSound;
                    stepClipB = defaultStepSound;
                }
            }
        }

        private void PlayFootstepSound()
        {
            SetCurrentFootstepSound();

            AudioClip clip = Random.Range(0f, 1f) > 0.5f ? stepClipA : stepClipB;

            audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

            if (clip != null)
                audioSource.PlayOneShot(clip);
        }
    }
}
