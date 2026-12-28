using UnityEngine;

namespace DUMod
{
    public class Immortality : MonoBehaviour
    {
        private PersonBehaviour person;

        private void Awake()
        {
            person = GetComponent<PersonBehaviour>();
        }

        private void OnEnable()
        {
            UpdateLimbs(false);
        }

        private void UpdateLimbs(bool heal)
        {
            if (person == null || person.Limbs == null) return;

            foreach (var limb in person.Limbs)
            {
                if (limb == null) continue;

                limb.ImmuneToDamage = true;
                limb.BreakingThreshold = float.PositiveInfinity;
                limb.ShotDamageMultiplier = 0f;
                limb.ImpactDamageMultiplier = 0f;
                limb.ImpactPainMultiplier = 0f;

                if (limb.CirculationBehaviour != null)
                {
                    limb.CirculationBehaviour.ImmuneToDamage = true;
                }

                if (!heal) continue;
                limb.Health = limb.InitialHealth;
                limb.Numbness = 0f;
                limb.HealBone();

                if (limb.CirculationBehaviour != null)
                {
                    limb.CirculationBehaviour.HealBleeding();
                }

                if (limb.PhysicalBehaviour != null)
                {
                    limb.PhysicalBehaviour.BurnProgress = 0f;
                }

                if (limb.SkinMaterialHandler != null)
                {
                    limb.SkinMaterialHandler.AcidProgress = 0f;
                    limb.SkinMaterialHandler.RottenProgress = 0f;
                }
            }
        }

        private void FixedUpdate()
        {
            if (person == null)
            {
                person = GetComponent<PersonBehaviour>();
                if (person == null) return;
            }

            person.Consciousness = 1f;
            person.ShockLevel = 0f;
            person.PainLevel = 0f;
            person.OxygenLevel = 1f;

            UpdateLimbs(true);
        }
    }
}
