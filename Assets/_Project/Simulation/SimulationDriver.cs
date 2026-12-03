using UnityEngine;
using Radiation.Core.Particles;
using Radiation.Core.Objects;
using Radiation.View;
using Radiation.Simulation.Authoring;
using Unity.Mathematics;

namespace Radiation.Simulation
{
    public class SimulationDriver : MonoBehaviour
    {
        public ParticleRenderer Renderer;
        public Transform EmitterSpawnPoint;

        private ParticleSimulation _simulation;
        private float _logTimer;

        void Start()
        {
            _simulation = new ParticleSimulation((uint)System.DateTime.Now.Ticks);

            if (Renderer != null)
                Renderer.Initialize(_simulation);

            
            var objectsOnScene = FindObjectsOfType<FieldObjectView>();
            foreach (var obj in objectsOnScene)
            {
                _simulation.AddObject(obj.CoreObject);
            }

            
            var dosimeterViews = FindObjectsOfType<DosimeterView>();
            foreach (var dv in dosimeterViews)
            {
                var fov = dv.GetComponent<FieldObjectView>();
                if (fov != null && fov.CoreObject is Dosimeter dosimeter)
                {
                    dv.Initialize(dosimeter);
                }
            }

            
            var secondaryViews = FindObjectsOfType<SecondarySourceView>();
            foreach (var sv in secondaryViews)
            {
                var fov = sv.GetComponent<FieldObjectView>();
                if (fov != null && fov.CoreObject is SecondarySource source)
                {
                    sv.Initialize(source);
                }
            }
        }

        void Update()
        {
            if (EmitterSpawnPoint != null)
            {
                Vector3 p = EmitterSpawnPoint.position;
                _simulation.SetEmitterPosition(new float3(p.x, p.y, p.z));
            }

            _simulation.Tick(Time.deltaTime);

            _logTimer += Time.deltaTime;
            if (_logTimer >= 1f)
            {
                _logTimer = 0f;
                Debug.Log($"Частиц: {_simulation.Particles.Count} | Преград: {_simulation.Objects.Count}");
            }
        }
    }
}