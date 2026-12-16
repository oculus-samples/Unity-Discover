// Copyright (c) Meta Platforms, Inc. and affiliates.

using System.Collections;
using Meta.Utilities;
using Oculus.Interaction;
using UnityEngine;

namespace MRBike
{
    [RequireComponent(typeof(Grabbable))]
    public class TransformReset : MonoBehaviour
    {
        [SerializeField] private Transform m_returnHomeTarget;
        [SerializeField] private float m_returnHomeTime = 1.5f;

        [AutoSet]
        [SerializeField] private Grabbable m_grabbable;

        private Transform m_holdPoint;
        private Rigidbody m_rigidbody;
        private bool m_isGrabbed = false;
        private bool m_isReturningHome = false;

        // Home pose relative to the parent, captured once. A world-space pose re-captured on every OnEnable goes
        // stale when the parent moves, and is wrong if the object is re-enabled away from home (e.g. still in the
        // hand when an animation toggles its parent off and on), so the object would return to the wrong place.
        private bool m_homeCaptured = false;
        private Vector3 m_returnHomeLocalPosition;
        private Quaternion m_returnHomeLocalRotation;

        public Transform ReturnHomeTarget
        {
            set => m_returnHomeTarget = value;
        }

        private bool IsHeld => m_isGrabbed || (m_grabbable != null && m_grabbable.SelectingPointsCount > 0);

        private Vector3 HomePosition
        {
            get
            {
                if (m_returnHomeTarget != null)
                {
                    return m_returnHomeTarget.position;
                }
                var parent = transform.parent;
                return parent != null ? parent.TransformPoint(m_returnHomeLocalPosition) : m_returnHomeLocalPosition;
            }
        }

        private Quaternion HomeRotation
        {
            get
            {
                if (m_returnHomeTarget != null)
                {
                    return m_returnHomeTarget.rotation;
                }
                var parent = transform.parent;
                return parent != null ? parent.rotation * m_returnHomeLocalRotation : m_returnHomeLocalRotation;
            }
        }

        private void Awake()
        {
            // These parts must stay exactly where they are put: they have no gravity and no drag, so any push
            // (Grabbable's release throw, or physics depenetration when a part is activated overlapping the bike,
            // like the spin pedal handles) made them drift away until they could no longer be grabbed.
            // Keep them kinematic: Grabbable keeps them kinematic while selected and restores this state on release.
            m_rigidbody = GetComponent<Rigidbody>();
            if (m_rigidbody != null)
            {
                m_rigidbody.isKinematic = true;
            }
            // The throw would be ignored on a kinematic rigidbody, and the part returns home on release anyway.
            // Awake runs before Grabbable.Start, which reads this flag.
            if (m_grabbable == null)
            {
                m_grabbable = GetComponent<Grabbable>();
            }
            m_grabbable.InjectOptionalThrowWhenUnselected(false);
        }

        private void OnEnable()
        {
            if (!m_homeCaptured)
            {
                m_homeCaptured = true;
                var thisTransform = transform;
                m_returnHomeLocalPosition = thisTransform.localPosition;
                m_returnHomeLocalRotation = thisTransform.localRotation;
            }
            else if (m_returnHomeTarget == null && !IsHeld)
            {
                // Shown again: start from home, wherever it was when it was hidden.
                SnapHome();
            }
        }

        private void OnDisable()
        {
            // Coroutines stop when the object is disabled.
            m_isReturningHome = false;
        }

        public void Grabbed()
        {
            if (!m_isGrabbed)
            {
                m_isGrabbed = true;
            }
        }

        public void Released()
        {
            m_isGrabbed = false;

            if (m_grabbable.SelectingPointsCount == 0)
            {
                StartReturnHome();
            }
        }

        public void Released(bool isOwner)
        {
            m_isGrabbed = false;

            if (isOwner)
            {
                if (m_grabbable.SelectingPointsCount == 0)
                {
                    StartReturnHome();
                }
            }
        }

        private void StartReturnHome()
        {
            if (isActiveAndEnabled)
            {
                _ = StartCoroutine(ReturnHome());
            }
            else
            {
                // Coroutines can't run on an inactive object: go home right away.
                SnapHome();
            }
        }

        private IEnumerator ReturnHome()
        {
            m_isReturningHome = true;
            float timer = 0;
            var thisTransform = transform;
            while (timer < m_returnHomeTime)
            {
                if (IsHeld)
                {
                    // Grabbed again during the return: leave the object in the hand.
                    break;
                }

                timer += Time.deltaTime;
                var t = timer / m_returnHomeTime;
                thisTransform.position = Vector3.Lerp(thisTransform.position, HomePosition, t);
                thisTransform.rotation = Quaternion.Lerp(thisTransform.rotation, HomeRotation, t);
                yield return null;
            }

            m_isReturningHome = false;

            if (!IsHeld)
            {
                SnapHome();
            }
        }

        private void SnapHome()
        {
            transform.SetPositionAndRotation(HomePosition, HomeRotation);
        }
    }
}
