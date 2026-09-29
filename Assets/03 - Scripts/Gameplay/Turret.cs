using System.Collections;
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
        [Header("References")] [SerializeField]
        MousePointer _mousePointer;

        [Header("Profil")] [SerializeField, Tooltip("Le profil posé dans l'Inspector.")]
        private TurretProfile _profile;

        [SerializeField, Tooltip("Optionnel : si renseigné, le profil acheté en boutique l'emporte.")]
        private TurretProfileVariable _equipped;

        [Header("Données partagées")] [SerializeField, Tooltip("L'or, débité à chaque rechargement.")]
        private IntVariable _gold;

        [SerializeField, Tooltip("Le temps restant ; à zéro, la tourelle cesse de tirer.")]
        private IntVariable _timeLeft;

        [Header("Montage")] [SerializeField, Tooltip("Pivote en lacet vers la souris.")]
        private Transform _head;

        [SerializeField, Tooltip("Origine et direction du tir.")]
        private Transform _muzzle;

        [SerializeField] private ParticleSystem _muzzleFlash;
        [SerializeField] private LineRenderer _traceLine;

        [Header("Réglages de montage")] [SerializeField, Min(1f)]
        private float _turnSpeed = 540f;

        [SerializeField, Min(0.01f)] private float _tracerDuration = 0.05f;
        [SerializeField] private LayerMask _hittable = ~0;

        private int _ammo;
        private float _shotCooldown;
        private float _reloadLeft;
        private float _tracerLeft;
        private Camera _mainCamera;
        private Coroutine _startShootCoroutine;

        /// <summary>Le profil qui fait foi : celui de la boutique s'il existe, sinon celui de l'Inspector.</summary>
        public TurretProfile Profile => _equipped != null && _equipped.Value != null ? _equipped.Value : _profile;

        public int Ammo => _ammo;
        public int MagazineSize => Profile != null ? Profile.MagazineSize : 0;
        public bool IsReloading => _reloadLeft > 0f;

        /// <summary>Chargeur vide et or insuffisant : la tourelle est muette.</summary>
        public bool IsOutOfGold => _ammo == 0 && !IsReloading && Profile != null
                                   && _gold != null && _gold.Value < Profile.ReloadCost;

        private void Awake()
        {
            // _mainCamera = Camera.main;
            if (_traceLine != null) _traceLine.enabled = false;
        }

        private void Start()
        {
            if (Profile == null)
            {
                Debug.LogError($"{name} : aucun profil de tourelle assigné.", this);
                enabled = false;
                return;
            }
            else
            {
                Debug.Log($"Loading {_profile.DisplayName} Profile in {gameObject.name}");
            }

            _startShootCoroutine = null;
            _ammo = Profile.MagazineSize;
            ApplyAccent();
        }

        private void Update()
        {
            AimAtPointer();
            FadeTracer();

            if (IsRunOver) return;

            if (_mousePointer.Touched)
                StartShootCoroutine();
            else
                StopShootCoroutine();
            
            if (IsReloading)
            {
                StopShootCoroutine();
                _reloadLeft -= Time.deltaTime;
                if (_reloadLeft <= 0f) _ammo = Profile.MagazineSize;
                return;
            }

            if (_ammo <= 0)
            {
                TryStartReload();
                return;
            }
            
        }

        private void StopShootCoroutine()
        {
            if(_startShootCoroutine != null)
            {
                StopCoroutine(_startShootCoroutine);
            }
            _startShootCoroutine = null;
        }

        private void StartShootCoroutine()
        {
            if(_startShootCoroutine  == null) _startShootCoroutine = StartCoroutine(Shoot_CO());
        }

        private bool IsRunOver => _timeLeft != null && _timeLeft.Value <= 0;

        /// <summary>Le pointeur est projeté sur le plan horizontal de la tête.</summary>
        private void AimAtPointer()
        {
            if (_head == null || _mousePointer == null) return;
            if (!_mousePointer.Touched) return;

            var flat = _mousePointer.PointerPosition - _head.position;
            flat.y = 0f;
            if (flat.sqrMagnitude < 0.0001f) return;

            _head.rotation = Quaternion.RotateTowards(
                _head.rotation, Quaternion.LookRotation(flat), _turnSpeed * Time.deltaTime);
        }

        private IEnumerator Shoot_CO()
        {
            while (true)
            {
                Shoot();
                Debug.Log("Shooooooooooooooooooooooooooot...................");
                yield return new WaitForSeconds(Profile.ShotInterval);
            }
        }

        /// <summary>Tir factice : un raycast, un éclair au canon, un trait.</summary>
        private void Shoot()
        {
            _ammo--;

            var origin = _muzzle != null ? _muzzle.position : transform.position;
            var direction = _muzzle != null ? _muzzle.forward : transform.forward;
            var end = origin + direction * Profile.Range;

            if (Physics.Raycast(origin, direction, out var hit, Profile.Range, _hittable))
            {
                end = hit.point;

                var tower = hit.collider.GetComponentInParent<Tower>();
                if (tower != null)
                {
                    tower.TakeDamage(Profile.Damage);
                }
            }

            if (_muzzleFlash != null) _muzzleFlash.Play();
            ShowTracer(origin, end);
        }

        private void TryStartReload()
        {
            if (_gold == null || Profile == null) return;
            if (!_gold.TrySpend(Profile.ReloadCost)) return; // Pas d'or, pas de munitions.

            _reloadLeft = Profile.ReloadDuration;
        }

        private void ShowTracer(Vector3 from, Vector3 to)
        {
            if (_traceLine == null) return;

            _traceLine.enabled = true;
            _traceLine.positionCount = 2;
            _traceLine.SetPosition(0, from);
            _traceLine.SetPosition(1, to);
            _tracerLeft = _tracerDuration;
        }

        private void FadeTracer()
        {
            if (_traceLine == null || !_traceLine.enabled) return;

            _tracerLeft -= Time.deltaTime;
            if (_tracerLeft <= 0f) _traceLine.enabled = false;
        }

        /// <summary>
        /// La couleur du tir vient du profil : la donnée pilote aussi l'apparence.
        /// Le mesh Kenney garde sa texture, seuls le trait et l'éclair sont teintés.
        /// </summary>
        private void ApplyAccent()
        {
            if (_traceLine != null)
            {
                _traceLine.startColor = Profile.Color;
                _traceLine.endColor = Profile.Color;
            }

            if (_muzzleFlash != null)
            {
                var main = _muzzleFlash.main;
                main.startColor = Profile.Color;
            }
        }
    }
}