using Ilumisoft.RadarSystem.UI;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

namespace Ilumisoft.RadarSystem
{
    [AddComponentMenu("Radar System/Radar")]
    [DefaultExecutionOrder(-10)]
    public class Radar : MonoBehaviour
    {
        /// <summary>
        /// Dictionary allowing to access the icon of a locatable
        /// </summary>
        readonly Dictionary<LocatableComponent, LocatableIconComponent> locatableIconDictionary = new();

        [SerializeField] private bool scanActive = false;
        [SerializeField] private float scanRevealDuration = 5.0f;
        [SerializeField] private float scanFadeDuration = 3.0f;
        private float scanStartTime = -999f;

        [SerializeField]
        [Tooltip("The container icons will be added to")]
        private RectTransform iconContainer;

        [SerializeField, Min(1)]
        [Tooltip("The detection range of the radar in meter")]
        private float range = 20;

        [SerializeField]
        [Tooltip("Whether the radar should apply the roation of the player")]
        private bool applyRotation = true;

        /// <summary>
        /// The detection range of the radar
        /// </summary>
        public float Range { get => range; set => range = value; }

        /// <summary>
        /// Whether the radar rotates with the player or not
        /// </summary>
        public bool ApplyRotation { get=> applyRotation; set => applyRotation = value; }

        /// <summary>
        /// Reference to the player
        /// </summary>
        public GameObject Player;

        public GameObject HeadingTarget;

        public void RevealScan()
        {
            scanStartTime = Time.time;
        }

        private float ScanAlpha()
        {
            float t = Time.time - scanStartTime;
            if (t <= scanRevealDuration) return 1f;
            return Mathf.Clamp01(1f - (t - scanRevealDuration) / Mathf.Max(0.01f, scanFadeDuration));
        }

        private void OnEnable()
        {
            LocatableManager.OnLocatableAdded += OnLocatableAdded;
            LocatableManager.OnLocatableRemoved += OnLocatableRemoved;
        }

        private void OnDisable()
        {
            LocatableManager.OnLocatableAdded -= OnLocatableAdded;
            LocatableManager.OnLocatableRemoved -= OnLocatableRemoved;
        }

        /// <summary>
        /// Callback invoked when a locatable has been added
        /// </summary>
        /// <param name="locatable"></param>
        private void OnLocatableAdded(LocatableComponent locatable)
        {
            // Create the icon for the locatable and add a new entry to the dictionary
            if(locatable != null && !locatableIconDictionary.ContainsKey(locatable))
            {
                var icon = locatable.CreateIcon();

                icon.transform.SetParent(iconContainer.transform, false);

                locatableIconDictionary.Add(locatable, icon);
            }
        }

        /// <summary>
        /// Callback invoked when a locatable has been removed
        /// </summary>
        /// <param name="locatable"></param>
        private void OnLocatableRemoved(LocatableComponent locatable)
        {
            // Remove the locatable from the dictionary and destroy the icon
            if (locatable != null && locatableIconDictionary.TryGetValue(locatable, out LocatableIconComponent icon))
            {
                locatableIconDictionary.Remove(locatable);

                Destroy(icon.gameObject);
            }
        }

        private void Update()
        {
            if (Player != null)
            {
                UpdateLocatableIcons();
            }
        }

        /// <summary>
        /// Updates the position of all icons
        /// </summary>
       private void UpdateLocatableIcons()
        {
            float scanAlpha = ScanAlpha();
            scanActive = scanAlpha > 0f;

            foreach (var locatable in locatableIconDictionary.Keys)
            {
                if (locatableIconDictionary.TryGetValue(locatable, out var icon))
                {
                    if (TryGetIconLocation(locatable, out var iconLocation))
                    {
                        var rectTransform = icon.GetComponent<RectTransform>();
                        rectTransform.anchoredPosition = iconLocation;

                        if (locatable.gameObject == HeadingTarget)
                        {
                            rectTransform.localEulerAngles = new Vector3(0f, 0f, -HeadingTarget.transform.eulerAngles.y);


                        }

                        float alpha = scanAlpha;

                        if (locatable is Locatable radarLocatable && radarLocatable.Visibility == RadarVisibility.AlwaysVisible)
                        {
                            alpha = 1f;
                        }

                        var group = icon.GetComponent<CanvasGroup>();
                        if (group != null) group.alpha = alpha;
                        else icon.SetVisible(alpha > 0f);
                    }
                    else
                    {
                        icon.SetVisible(false);
                    }
                }
            }
        }

        /// <summary>
        /// Computes the location of the icon on the radar. Returns true if the icon is visible, false otherwise
        /// </summary>
        /// <param name="locatable"></param>
        /// <param name="iconLocation"></param>
        /// <returns></returns>
        private bool TryGetIconLocation(LocatableComponent locatable, out Vector2 iconLocation)
        {
            iconLocation = GetDistanceToPlayer(locatable);

            float radarSize = GetRadarUISize();

            var scale = radarSize / Range;

            iconLocation *= scale;

            // Rotate the icon by the players y rotation if enabled
            if(ApplyRotation)
            {
                // Get the forward vector of the player projected on the xz plane
                var playerForwardDirectionXZ = Vector3.ProjectOnPlane(Player.transform.forward, Vector3.up);

                // Create a roation from the direction
                var rotation = Quaternion.LookRotation(playerForwardDirectionXZ);

                // Mirror y rotation
                var euler = rotation.eulerAngles;
                euler.y = -euler.y;
                rotation.eulerAngles = euler;

                // Rotate the icon location in 3D space
                var rotatedIconLocation = rotation * new Vector3(iconLocation.x, 0.0f, iconLocation.y);

                // Convert from 3D to 2D
                iconLocation = new Vector2(rotatedIconLocation.x, rotatedIconLocation.z);
            }

            if (iconLocation.sqrMagnitude < radarSize*radarSize || locatable.ClampOnRadar)
            {
                // Make sure it is not shown outside the radar
                iconLocation = Vector2.ClampMagnitude(iconLocation, radarSize);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the size of the radar UI
        /// </summary>
        /// <returns></returns>
        private float GetRadarUISize()
        {
            return iconContainer.rect.width / 2;
        }

        /// <summary>
        /// Returns the distance to the player on the x,z plane
        /// </summary>
        /// <param name="locatable"></param>
        /// <returns></returns>
        private Vector2 GetDistanceToPlayer(LocatableComponent locatable)
        {
            Vector3 distanceToPlayer = locatable.transform.position - Player.transform.position;

            return new Vector2(distanceToPlayer.x, distanceToPlayer.z);
        }
    }
}