using System.Collections.Generic;
using Unity.Mathematics;
using Random = Unity.Mathematics.Random;
using Radiation.Core.Objects;

namespace Radiation.Core.Particles
{
    public class ParticleSimulation
    {
        public List<Particle> Particles { get; private set; } = new List<Particle>();
        public List<FieldObject> Objects { get; private set; } = new List<FieldObject>();

        private Emitter _emitter;
        private Random _rng;
        private float _emissionAccumulator;

        public float ParticlesPerSecond = 500f;

        public ParticleSimulation(uint seed)
        {
            _rng = new Random(seed);
            _emitter = new Emitter();
        }

        public void SetEmitter(Emitter emitter) => _emitter = emitter;
        public void SetEmitterPosition(float3 position) => _emitter.Position = position;
        public void SetEmitterMode(EmissionMode mode) => _emitter.Mode = mode;
        public void SetEmitterDirection(float3 direction) => _emitter.Direction = direction;
        public void SetEmitterRate(float rate) => ParticlesPerSecond = rate;

        public void AddObject(FieldObject obj) => Objects.Add(obj);

        private void RemoveParticleFast(int index)
        {
            int lastIndex = Particles.Count - 1;
            Particles[index] = Particles[lastIndex];
            Particles.RemoveAt(lastIndex);
        }

        public void Tick(float deltaTime)
        {
            if (deltaTime <= 0f) return;

            _emissionAccumulator += ParticlesPerSecond * deltaTime;
            int spawnCount = (int)_emissionAccumulator;
            if (spawnCount > 0)
            {
                _emissionAccumulator -= spawnCount;
                for (int i = 0; i < spawnCount; i++)
                    Particles.Add(_emitter.CreateParticle(ref _rng));
            }

            for (int i = Particles.Count - 1; i >= 0; i--)
            {
                Particle p = Particles[i];

                if (p.State != ParticleState.Alive)
                {
                    RemoveParticleFast(i);
                    continue;
                }

                p.Age += deltaTime;
                if (p.Age >= p.Lifetime)
                {
                    RemoveParticleFast(i);
                    continue;
                }

                float currentSpeed = math.length(p.Velocity);
                if (currentSpeed > 50f) p.Velocity = math.normalize(p.Velocity) * 50f;

                float distanceThisFrame = math.length(p.Velocity * deltaTime);
                float3 direction = math.normalize(p.Velocity);

                if (math.any(math.isnan(direction)) || currentSpeed < 0.001f)
                {
                    RemoveParticleFast(i);
                    continue;
                }

                bool hitBlocker = false;

                foreach (var obj in Objects)
                {
                    if (obj.Size.x < 0.01f || obj.Size.y < 0.01f || obj.Size.z < 0.01f) continue;

                    if (obj.Intersect(p.Position, direction, distanceThisFrame, out float entry, out float exit))
                    {
                        if (obj is Blocker)
                        {
                            RemoveParticleFast(i);
                            hitBlocker = true;
                            break;
                        }
                        else if (obj is Attenuator attenuator)
                        {
                            float thickness = exit - entry;
                            float absorption = math.exp(-attenuator.AttenuationCoeff * attenuator.Density * thickness);
                            p.Energy *= absorption;
                            p.Velocity *= absorption;

                            if (p.Energy < 0.1f)
                            {
                                RemoveParticleFast(i);
                                hitBlocker = true;
                                break;
                            }
                        }
                        else if (obj is Mirror mirror)
                        {
                            p.Position += direction * entry;
                            p.Velocity = mirror.Reflect(direction, mirror.HitNormal) * math.length(p.Velocity);
                            p.Position += math.normalize(p.Velocity) * 0.01f;
                            break;
                        }
                        else if (obj is SecondarySource secondary)
                        {
                            
                            if (!p.IsSecondary)
                            {
                                secondary.AccumulatedDose += p.Energy * deltaTime;
                            }
                        }
                        else if (obj is Dosimeter dosimeter)
                        {
                            dosimeter.AccumulatedDose += p.Energy * deltaTime;
                        }
                        else if (obj is Magnet magnet)
                        {
                            float3 lorentzForce = math.cross(p.Velocity, magnet.MagneticField) * magnet.Strength;
                            p.Velocity += lorentzForce * deltaTime;
                        }
                        else if (obj is Moderator moderator)
                        {
                            float dragFactor = math.max(0f, 1f - moderator.Drag * deltaTime);
                            p.Velocity *= dragFactor;

                            if (math.length(p.Velocity) < 0.1f)
                            {
                                RemoveParticleFast(i);
                                hitBlocker = true;
                                break;
                            }
                        }
                    }
                }

                if (hitBlocker) continue;

                p.Position += p.Velocity * deltaTime;

                if (math.any(math.isnan(p.Position)))
                {
                    RemoveParticleFast(i);
                    continue;
                }

                Particles[i] = p;
            }

            foreach (var obj in Objects)
            {
                if (obj is SecondarySource source)
                {
                    source.AccumulatedDose -= source.CooldownRate * deltaTime;
                    if (source.AccumulatedDose < 0) source.AccumulatedDose = 0;

                    if (source.IsEmitting)
                    {
                        float spawnAmount = source.EmissionRate * deltaTime;
                        int count = (int)spawnAmount;
                        if (_rng.NextFloat() < (spawnAmount - count)) count++;

                        for (int k = 0; k < count; k++)
                        {
                            float3 randomDir = _rng.NextFloat3Direction();
                            Particles.Add(new Particle
                            {
                                
                                Position = source.Position + randomDir * 0.2f,
                                Velocity = randomDir * _rng.NextFloat(5f, 10f),
                                Energy = 50f,
                                Age = 0f,
                                Lifetime = _rng.NextFloat(2f, 4f),
                                State = ParticleState.Alive,
                                IsSecondary = true 
                            });
                        }
                    }
                }
            }
        }
    }
}