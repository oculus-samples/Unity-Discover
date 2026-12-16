// Copyright (c) Meta Platforms, Inc. and affiliates.

using Oculus.Interaction;
using UnityEngine;

namespace MRBike
{
    /// <summary>
    /// Deactivates objects that may still be held by an Interaction SDK interactor.
    /// Deactivating a selected interactable directly makes the Interaction SDK force the unselect while the
    /// GameObject is already inactive: release callbacks then fail (TransformReset cannot start its coroutine,
    /// release audio cannot play) and the interactor is left in an inconsistent state.
    /// Instead, we first disable the interactables while the object is still active, so every interactor
    /// releases it cleanly, and only then deactivate the object.
    /// </summary>
    public static class GrabbableReleaseUtility
    {
        /// <summary>Force every interactor holding or hovering something under <paramref name="target"/> to release it.</summary>
        public static void ReleaseInteractables(GameObject target)
        {
            if (target == null || !target.activeInHierarchy)
            {
                return;
            }

            foreach (var interactable in target.GetComponentsInChildren<IInteractable>())
            {
                interactable.Disable();
            }
        }

        /// <summary>Release <paramref name="target"/> from any interactor, then deactivate it.</summary>
        public static void ReleaseAndDeactivate(GameObject target)
        {
            if (target == null)
            {
                return;
            }

            ReleaseInteractables(target);
            // Interactables re-enable themselves (Interactable.OnEnable) when the object is shown again.
            target.SetActive(false);
        }
    }
}
