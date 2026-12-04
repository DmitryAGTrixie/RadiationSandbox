using UnityEngine;
using Radiation.Core.Particles;
using Radiation.Core.Objects;
using Radiation.Core.Events;
using Radiation.View;
using Radiation.Simulation.Authoring;
using Unity.Mathematics;

namespace Radiation.Simulation
{
    public class SimulationDriver : MonoBehaviour
    {
        public ParticleRenderer Renderer;
        public Transform EmitterSpawnPoint;

        [Header("Настройки направления")]
        public Transform EmitterDirectionTarget;

        [Header("Настройки стартового режима")]
        public EmissionMode StartingMode = EmissionMode.Omnidirectional;

        private ParticleSimulation _simulation;
        private float _logTimer;

        public bool IsPaused { get; set; } = false;
        public float TimeScale { get; set; } = 1f;

        void Start()
        {
            _simulation = new ParticleSimulation((uint)System.DateTime.Now.Ticks);
            _simulation.SetEmitterMode(StartingMode);

            if (Renderer != null)
                Renderer.Initialize(_simulation);

            var objectsOnScene = FindObjectsOfType<FieldObjectView>();
            foreach (var obj in objectsOnScene)
                _simulation.AddObject(obj.CoreObject);

            var dosimeterViews = FindObjectsOfType<DosimeterView>();
            foreach (var dv in dosimeterViews)
            {
                var fov = dv.GetComponent<FieldObjectView>();
                if (fov != null && fov.CoreObject is Dosimeter dosimeter) dv.Initialize(dosimeter);
            }

            var secondaryViews = FindObjectsOfType<SecondarySourceView>();
            foreach (var sv in secondaryViews)
            {
                var fov = sv.GetComponent<FieldObjectView>();
                if (fov != null && fov.CoreObject is SecondarySource source) sv.Initialize(source);
            }
        }

        void Update()
        {
            
            if (EmitterSpawnPoint != null)
            {
                Vector3 p = EmitterSpawnPoint.position;
                _simulation.SetEmitterPosition(new float3(p.x, p.y, p.z));
            }

            
            if (EmitterDirectionTarget != null && EmitterSpawnPoint != null)
            {
                Vector3 dir = (EmitterDirectionTarget.position - EmitterSpawnPoint.position).normalized;
                _simulation.SetEmitterDirection(new float3(dir.x, dir.y, dir.z));
            }

            if (!IsPaused)
            {
                _simulation.Tick(Time.deltaTime * TimeScale);
            }

            _logTimer += Time.deltaTime;
            if (_logTimer >= 1f)
            {
                _logTimer = 0f;

                float fps = 1f / Time.deltaTime;
                float cpuLoad = SystemInfo.processorCount > 0 ? (Time.deltaTime * 1000f / 16.6f) * 100f : 0;
                float gpuLoad = 50f;
                if (cpuLoad > 100f) cpuLoad = 100f;

                SimulationEvents.OnStatsUpdated?.Invoke(fps, cpuLoad, gpuLoad, _simulation.Particles.Count, _simulation.Objects.Count);
            }
        }

        public void RestartSimulation() => UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        public void TogglePause() => IsPaused = !IsPaused;
        public void SetEmitterMode(int modeIndex) => _simulation.SetEmitterMode((EmissionMode)modeIndex);
    }
}