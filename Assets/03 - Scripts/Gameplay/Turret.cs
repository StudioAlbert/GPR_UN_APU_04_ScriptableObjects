using UnityEngine;
using UnityEngine.InputSystem;

namespace Turrets
{
    /// <summary>
    /// Une tourelle automatique : elle vise la souris, tire devant elle, et lit
    /// toutes ses caractéristiques dans un <see cref="TurretProfile"/>.
    /// Aucun réglage numérique n'est écrit ici.
    /// </summary>
    public class Turret : MonoBehaviour
    {
        [Header("Profil")]
        [SerializeField, Tooltip("Le profil posé dans l'Inspector.")]
        private TurretProfile profile;
        [SerializeField, Tooltip("Optionnel : si renseigné, le profil acheté en boutique l'emporte.")]
        private TurretProfileVariable equipped;

        [Header("Données partagées")]
        [SerializeField, Tooltip("L'or, débité à chaque rechargement.")]
        private IntVariable gold;
        [SerializeField, Tooltip("Le temps restant ; à zéro, la tourelle cesse de tirer.")]
        private IntVariable timeLeft;

        [Header("Montage")]
        [SerializeField, Tooltip("Pivote en lacet vers la souris.")] private Transform head;
        [SerializeField, Tooltip("Origine et direction du tir.")] private Transform muzzle;
        [SerializeField] private ParticleSystem muzzleFlash;
        [SerializeField] private LineRenderer tracer;

        [Header("Réglages de montage")]
        [SerializeField, Min(1f)] private float turnSpeed = 540f;
        [SerializeField, Min(0.01f)] private float tracerDuration = 0.05f;
        [SerializeField] private LayerMask hittable = ~0;

        private int ammo;
        private float shotCooldown;
        private float reloadLeft;
        private float tracerLeft;
        private Camera view;

        /// <summary>Le profil qui fait foi : celui de la boutique s'il existe, sinon celui de l'Inspector.</summary>
        public TurretProfile Profile => equipped != null && equipped.Value != null ? equipped.Value : profile;

        public int Ammo => ammo;
        public int MagazineSize => Profile != null ? Profile.MagazineSize : 0;
        public bool IsReloading => reloadLeft > 0f;
        /// <summary>Chargeur vide et or insuffisant : la tourelle est muette.</summary>
        public bool IsOutOfGold => ammo == 0 && !IsReloading && Profile != null
                                   && gold != null && gold.Value < Profile.ReloadCost;

        private void Awake()
        {
            view = Camera.main;
            if (tracer != null) tracer.enabled = false;
        }

        private void Start()
        {
            if (Profile == null)
            {
                Debug.LogError($"{name} : aucun profil de tourelle assigné.", this);
                enabled = false;
                return;
            }

            ammo = Profile.MagazineSize;
            ApplyAccent();
        }

        private void Update()
        {
            AimAtPointer();
            FadeTracer();

            if (IsRunOver) return;

            if (IsReloading)
            {
                reloadLeft -= Time.deltaTime;
                if (reloadLeft <= 0f) ammo = Profile.MagazineSize;
                return;
            }

            if (ammo == 0)
            {
                TryStartReload();
                return;
            }

            shotCooldown -= Time.deltaTime;
            if (shotCooldown <= 0f)
            {
                Shoot();
                shotCooldown = Profile.ShotInterval;
            }
        }

        private bool IsRunOver => timeLeft != null && timeLeft.Value <= 0;

        /// <summary>Le pointeur est projeté sur le plan horizontal de la tête.</summary>
        private void AimAtPointer()
        {
            if (head == null || view == null || Mouse.current == null) return;

            var ground = new Plane(Vector3.up, head.position);
            var ray = view.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (!ground.Raycast(ray, out float distance)) return;

            var flat = ray.GetPoint(distance) - head.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f) return;

            head.rotation = Quaternion.RotateTowards(
                head.rotation, Quaternion.LookRotation(flat), turnSpeed * Time.deltaTime);
        }

        /// <summary>Tir factice : un raycast, un éclair au canon, un trait.</summary>
        private void Shoot()
        {
            ammo--;

            var origin = muzzle != null ? muzzle.position : transform.position;
            var direction = muzzle != null ? muzzle.forward : transform.forward;
            var end = origin + direction * Profile.Range;

            if (Physics.Raycast(origin, direction, out var hit, Profile.Range, hittable))
            {
                end = hit.point;

                var tower = hit.collider.GetComponentInParent<Tower>();
                if (tower != null)
                {
                    tower.TakeDamage(Profile.Damage);
                }
            }

            if (muzzleFlash != null) muzzleFlash.Play();
            ShowTracer(origin, end);
        }

        private void TryStartReload()
        {
            if (gold == null || Profile == null) return;
            if (!gold.TrySpend(Profile.ReloadCost)) return;   // Pas d'or, pas de munitions.

            reloadLeft = Profile.ReloadDuration;
        }

        private void ShowTracer(Vector3 from, Vector3 to)
        {
            if (tracer == null) return;

            tracer.enabled = true;
            tracer.positionCount = 2;
            tracer.SetPosition(0, from);
            tracer.SetPosition(1, to);
            tracerLeft = tracerDuration;
        }

        private void FadeTracer()
        {
            if (tracer == null || !tracer.enabled) return;

            tracerLeft -= Time.deltaTime;
            if (tracerLeft <= 0f) tracer.enabled = false;
        }

        /// <summary>
        /// La couleur du tir vient du profil : la donnée pilote aussi l'apparence.
        /// Le mesh Kenney garde sa texture, seuls le trait et l'éclair sont teintés.
        /// </summary>
        private void ApplyAccent()
        {
            if (tracer != null)
            {
                tracer.startColor = Profile.Accent;
                tracer.endColor = Profile.Accent;
            }

            if (muzzleFlash != null)
            {
                var main = muzzleFlash.main;
                main.startColor = Profile.Accent;
            }
        }
    }
}
