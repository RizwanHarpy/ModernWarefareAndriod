/// ---------------------------------------------
/// Ultimate Character Controller
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateCharacterController.UI
{
    using Opsive.Shared.Events;
    using Opsive.Shared.Game;
    using Opsive.UltimateCharacterController.Camera;
    using Opsive.UltimateCharacterController.Character;
    using Opsive.UltimateCharacterController.Character.Abilities.Items;
    using Opsive.UltimateCharacterController.Items;
    using Opsive.UltimateCharacterController.Utility;
    using UnityEngine;
    using UnityEngine.UI;

    public class CrosshairsMonitor : CharacterMonitor
    {
#if UNITY_EDITOR
        [Tooltip("Draw a debug line to see the direction that the crosshairs is looking (editor only).")]
        [SerializeField] protected bool m_DebugDrawLookRay;
#endif
        [Tooltip("Should the crosshairs automatically set the target on the on the AimAssit component?")]
        [SerializeField] protected bool m_AutoAssignAimAssistTarget = true;
        [Tooltip("Should the weapon automatically fire when an enemy is within the crosshairs?")]
        [SerializeField] protected bool m_AutoShoot = true;
        [Tooltip("The radius of the crosshair's collision sphere to detect if it is targetting an enemy.")]
        [SerializeField] protected float m_CollisionRadius = 0.05f;
        [Tooltip("The maximum number of colliders that the crosshairs can detect.")]
        [SerializeField] protected int m_MaxCollisionCount = 40;
        [Tooltip("Specifies if the crosshairscan detect triggers.")]
        [SerializeField] protected QueryTriggerInteraction m_TriggerInteraction = QueryTriggerInteraction.Ignore;
        [Tooltip("Should the crosshairs move with the crosshairs?")]
        [SerializeField] protected bool m_MoveWithCursor;
        [Tooltip("The amount of spread to add based on the character's movement speed.")]
        [Range(0, 360)][SerializeField] protected float m_MovementSpread;
        [Tooltip("The maximum squared magnitude of the character. The spread will be at the max value when the character is moving at this magnitude.")]
        [SerializeField] protected float m_MaxSpreadVelocitySqrMagnitude = 50;
        [Tooltip("The speed at which the spread value should change values.")]
        [SerializeField] protected float m_MovementSpreadSpeed = 6;
        [Tooltip("The crosshairs used when the item doesn't specify a crosshairs.")]
        [SerializeField] protected Sprite m_DefaultSprite;
        [Tooltip("The default color of the crosshairs.")]
        [SerializeField] protected Color m_DefaultColor = Color.white;
        [Tooltip("The color of the crosshairs when a target is in sight.")]
        [SerializeField] protected Color m_TargetColor = Color.red;
        [Tooltip("A reference to the image used for the center crosshairs.")]
        [SerializeField] protected Image m_CenterCrosshairsImage;
        [Tooltip("A reference to the image used for the left crosshairs.")]
        [SerializeField] protected Image m_LeftCrosshairsImage;
        [Tooltip("A reference to the image used for the top crosshairs.")]
        [SerializeField] protected Image m_TopCrosshairsImage;
        [Tooltip("A reference to the image used for the right crosshairs.")]
        [SerializeField] protected Image m_RightCrosshairsImage;
        [Tooltip("A reference to the image used for the bottom crosshairs.")]
        [SerializeField] protected Image m_BottomCrosshairsImage;
        [Tooltip("Should the crosshairs be disabled when the character dies?")]
        [SerializeField] protected bool m_DisableOnDeath = true;

        public bool AutoAssignAimAssistTarget { get { return m_AutoAssignAimAssistTarget; } set { m_AutoAssignAimAssistTarget = value; } }
        public bool AutoShoot { get { return m_AutoShoot; } set { m_AutoShoot = value; } }

        private GameObject m_GameObject;
        private UnityEngine.Camera m_Camera;
        private CameraController m_CameraController;
        private AimAssist m_AimAssist;
        private Transform m_CharacterTransform;
        private CharacterLayerManager m_CharacterLayerManager;
        private UltimateCharacterLocomotion m_CharacterLocomotion;
        private Shared.Input.PlayerInput m_PlayerInput;
        private Use[] m_UseAbilities;

        private RectTransform m_RectTransform;
        private RectTransform m_CenterRectTransform;
        private RectTransform m_LeftRectTransform;
        private RectTransform m_TopRectTransform;
        private RectTransform m_RightRectTransform;
        private RectTransform m_BottomRectTransform;

        private RaycastHit[] m_RaycastHits;
        private UnityEngineUtility.RaycastHitComparer m_RaycastHitComparer = new UnityEngineUtility.RaycastHitComparer();
        private Item m_EquippedItem;
        private float m_CurrentCrosshairsSpread;
        private float m_TargetCrosshairsSpread;
        private float m_CrosshairsSpreadVelocity;
        private bool m_Aiming;
        private bool m_EnableImage;
        private int m_EquippedItemCount;
        private float m_SmoothedMovementVelocity;
        private Vector3 m_OriginalPosition;

        private bool m_IsAutoFiring;
        // Add this static variable to control visibility globally
        public static bool s_TutorialUnlocked = true;
        protected override void Awake()
        {
            base.Awake();
            m_GameObject = gameObject;
            m_RectTransform = GetComponent<RectTransform>();
            if (m_CenterCrosshairsImage == null) m_CenterCrosshairsImage = GetComponent<Image>();
            m_CenterCrosshairsImage.sprite = m_DefaultSprite;
            m_CenterRectTransform = m_CenterCrosshairsImage.GetComponent<RectTransform>();
            if ((m_CenterCrosshairsImage.enabled = (m_DefaultSprite != null)) == true)
            {
                UnityEngineUtility.SizeSprite(m_CenterCrosshairsImage.sprite, m_CenterRectTransform);
            }
            if (m_LeftCrosshairsImage != null) m_LeftRectTransform = m_LeftCrosshairsImage.GetComponent<RectTransform>();
            if (m_TopCrosshairsImage != null) m_TopRectTransform = m_TopCrosshairsImage.GetComponent<RectTransform>();
            if (m_RightCrosshairsImage != null) m_RightRectTransform = m_RightCrosshairsImage.GetComponent<RectTransform>();
            if (m_BottomCrosshairsImage != null) m_BottomRectTransform = m_BottomCrosshairsImage.GetComponent<RectTransform>();
            m_RaycastHits = new RaycastHit[m_MaxCollisionCount];
            ResetMonitor();
        }

        protected override void OnAttachCharacter(GameObject character)
        {
            if (m_Character != null)
            {
                EventHandler.UnregisterEvent<Item, int>(m_Character, "OnAbilityWillEquipItem", OnEquipItem);
                EventHandler.UnregisterEvent<Item, bool>(m_Character, "OnItemUpdateDominantItem", OnUpdateDominantItem);
                EventHandler.UnregisterEvent<Item, int>(m_Character, "OnAbilityUnequipItemComplete", OnUnequipItem);
                EventHandler.UnregisterEvent<Item, int>(m_Character, "OnInventoryRemoveItem", OnUnequipItem);
                EventHandler.UnregisterEvent<bool, bool>(m_Character, "OnAddCrosshairsSpread", OnAddCrosshairsSpread);
                EventHandler.UnregisterEvent<bool, bool>(m_Character, "OnAimAbilityStart", OnAim);
                EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>(m_Character, "OnDeath", OnDeath);
                EventHandler.UnregisterEvent(m_Character, "OnRespawn", OnRespawn);
                ResetMonitor();
            }

            base.OnAttachCharacter(character);
            if (m_Character == null) return;

            m_Camera = Shared.Camera.CameraUtility.FindCamera(m_Character);
            m_CameraController = m_Camera.gameObject.GetCachedComponent<CameraController>();
            m_CameraController.SetCrosshairs(transform);
            m_AimAssist = m_Camera.GetComponent<AimAssist>();
            m_CharacterTransform = m_Character.transform;
            m_CharacterLayerManager = m_Character.GetCachedComponent<CharacterLayerManager>();
            m_CharacterLocomotion = m_Character.GetCachedComponent<UltimateCharacterLocomotion>();
            m_PlayerInput = m_Character.GetCachedComponent<Shared.Input.PlayerInput>();

            m_UseAbilities = m_CharacterLocomotion.GetAbilities<Use>();

            m_EnableImage = false;
            gameObject.SetActive(CanShowUI());

            EventHandler.RegisterEvent<Item, int>(m_Character, "OnAbilityWillEquipItem", OnEquipItem);
            EventHandler.RegisterEvent<Item, bool>(m_Character, "OnItemUpdateDominantItem", OnUpdateDominantItem);
            EventHandler.RegisterEvent<Item, int>(m_Character, "OnAbilityUnequipItemComplete", OnUnequipItem);
            EventHandler.RegisterEvent<Item, int>(m_Character, "OnInventoryRemoveItem", OnUnequipItem);
            EventHandler.RegisterEvent<bool, bool>(m_Character, "OnAddCrosshairsSpread", OnAddCrosshairsSpread);
            EventHandler.RegisterEvent<bool, bool>(m_Character, "OnAimAbilityStart", OnAim);
            EventHandler.RegisterEvent<Vector3, Vector3, GameObject>(m_Character, "OnDeath", OnDeath);
            EventHandler.RegisterEvent(m_Character, "OnRespawn", OnRespawn);
        }

        /// <summary>
        /// Fixed: Required by FirstPerson.cs to calculate camera bob/sway.
        /// </summary>
        public float GetMovementSpread()
        {
            var modifier = Mathf.Clamp01(m_CharacterLocomotion.LocalLocomotionVelocity.sqrMagnitude / m_MaxSpreadVelocitySqrMagnitude);
            return (m_MovementSpread / 360) * modifier;
        }

        private void Update()
        {
            var crosshairsColor = m_DefaultColor;
            var crosshairsRay = m_Camera.ScreenPointToRay(m_CenterRectTransform.position);
            Transform target = null;
            bool enemyInSight = false;

            if (!m_CharacterLocomotion.FirstPersonPerspective)
            {
                var direction = m_CharacterTransform.InverseTransformPoint(crosshairsRay.origin);
                direction.y = 0;
                crosshairsRay.origin = crosshairsRay.GetPoint(direction.magnitude);
            }

            var hitCount = Physics.SphereCastNonAlloc(crosshairsRay, m_CollisionRadius, m_RaycastHits, m_CameraController.LookDirectionDistance, m_CharacterLayerManager.IgnoreInvisibleLayers, m_TriggerInteraction);

            if (hitCount > 0)
            {
                for (int i = 0; i < hitCount; ++i)
                {
                    var closestRaycastHit = QuickSelect.SmallestK(m_RaycastHits, hitCount, i, m_RaycastHitComparer);
                    var closestRaycastHitTransform = closestRaycastHit.transform;
                    if (closestRaycastHitTransform.IsChildOf(m_CharacterTransform)) continue;

                    if (MathUtility.InLayerMask(closestRaycastHitTransform.gameObject.layer, m_CharacterLayerManager.EnemyLayers))
                    {
                        target = closestRaycastHitTransform;
                        crosshairsColor = m_TargetColor;
                        enemyInSight = true;
                    }
                    break;
                }
            }

            // ================================================================
            // HIGH-SPEED AUTO-SHOOT LOGIC
            // ================================================================
            if (m_AutoShoot && m_EquippedItem != null)
            {
                if (enemyInSight)
                {
                    m_IsAutoFiring = true;
                    for (int i = 0; i < m_UseAbilities.Length; i++)
                    {
                        if (m_UseAbilities[i].SlotID == m_EquippedItem.SlotID)
                        {
                            // If the weapon is automatic, this keeps the trigger held.
                            // If the weapon is semi-auto, this fires as fast as the weapon allows.
                            m_CharacterLocomotion.TryStartAbility(m_UseAbilities[i]);
                        }
                    }
                }
                else if (m_IsAutoFiring)
                {
                    for (int i = 0; i < m_UseAbilities.Length; i++)
                    {
                        if (m_UseAbilities[i].SlotID == m_EquippedItem.SlotID)
                        {
                            m_CharacterLocomotion.TryStopAbility(m_UseAbilities[i]);
                        }
                    }
                    m_IsAutoFiring = false;
                }
            }
            // ================================================================

            m_CenterCrosshairsImage.color = crosshairsColor;
            UpdateCrosshairsSpread(crosshairsColor);

            if (m_AutoAssignAimAssistTarget && m_AimAssist != null) m_AimAssist.SetTarget(target);
            if (m_MoveWithCursor && ControlFreak2.CFCursor.visible)
            {
                m_RectTransform.position = new Vector3(m_PlayerInput.GetMousePosition().x, m_PlayerInput.GetMousePosition().y, 0);
            }

            var enableImage = !m_Aiming || (m_EquippedItem != null && m_EquippedItem.ShowCrosshairsOnAim);
            if (enableImage != m_EnableImage)
            {
                m_EnableImage = enableImage;
                EnableCrosshairsImage(enableImage);
            }
        }

        private void UpdateCrosshairsSpread(Color crosshairsColor)
        {
            if (m_EquippedItem == null) return;
            if (m_MovementSpread > 0)
            {
                var velocity = Mathf.Clamp01(m_CharacterLocomotion.LocalLocomotionVelocity.sqrMagnitude / m_MaxSpreadVelocitySqrMagnitude);
                m_SmoothedMovementVelocity = Mathf.SmoothStep(m_SmoothedMovementVelocity, velocity, m_MovementSpreadSpeed * Time.deltaTime);
            }
            var movementSpread = (((m_MovementSpread / 360) + m_SmoothedMovementVelocity) / 2) * m_EquippedItem.MaxQuadrantSpread;
            m_CurrentCrosshairsSpread = Mathf.SmoothDamp(m_CurrentCrosshairsSpread, Mathf.Clamp(m_TargetCrosshairsSpread + movementSpread, 0, m_EquippedItem.MaxQuadrantSpread), ref m_CrosshairsSpreadVelocity, m_EquippedItem.QuadrantSpreadDamping);

            UpdateImageColorAndPos(m_LeftCrosshairsImage, m_LeftRectTransform, crosshairsColor, -m_EquippedItem.QuadrantOffset - m_CurrentCrosshairsSpread, 0);
            UpdateImageColorAndPos(m_TopCrosshairsImage, m_TopRectTransform, crosshairsColor, 0, m_EquippedItem.QuadrantOffset + m_CurrentCrosshairsSpread);
            UpdateImageColorAndPos(m_RightCrosshairsImage, m_RightRectTransform, crosshairsColor, m_EquippedItem.QuadrantOffset + m_CurrentCrosshairsSpread, 0);
            UpdateImageColorAndPos(m_BottomCrosshairsImage, m_BottomRectTransform, crosshairsColor, 0, -m_EquippedItem.QuadrantOffset - m_CurrentCrosshairsSpread);
        }

        private void UpdateImageColorAndPos(Image img, RectTransform rect, Color c, float x, float y)
        {
            if (img != null && img.enabled)
            {
                img.color = c;
                PositionSprite(rect, x, y);
            }
        }

        private void OnEquipItem(Item item, int slotID)
        {
            if (!item.DominantItem) return;
            m_CurrentCrosshairsSpread = m_TargetCrosshairsSpread = 0;
            m_EquippedItem = item;
            m_CenterCrosshairsImage.sprite = m_EquippedItem.CenterCrosshairs != null ? m_EquippedItem.CenterCrosshairs : m_DefaultSprite;
            if (m_CenterCrosshairsImage.sprite != null)
            {
                m_CenterCrosshairsImage.enabled = !m_Aiming || m_EquippedItem.ShowCrosshairsOnAim;
                UnityEngineUtility.SizeSprite(m_CenterCrosshairsImage.sprite, m_CenterRectTransform);
            }
            else m_CenterCrosshairsImage.enabled = false;

            SetupQuadrant(m_LeftCrosshairsImage, m_LeftRectTransform, m_EquippedItem.LeftCrosshairs, -m_EquippedItem.QuadrantOffset, 0);
            SetupQuadrant(m_TopCrosshairsImage, m_TopRectTransform, m_EquippedItem.TopCrosshairs, 0, m_EquippedItem.QuadrantOffset);
            SetupQuadrant(m_RightCrosshairsImage, m_RightRectTransform, m_EquippedItem.RightCrosshairs, m_EquippedItem.QuadrantOffset, 0);
            SetupQuadrant(m_BottomCrosshairsImage, m_BottomRectTransform, m_EquippedItem.BottomCrosshairs, 0, -m_EquippedItem.QuadrantOffset);
            m_EquippedItemCount++;
        }

        private void SetupQuadrant(Image img, RectTransform rect, Sprite sprite, float x, float y)
        {
            if (img == null) return;
            img.sprite = sprite;
            if (sprite != null)
            {
                img.enabled = !m_Aiming || m_EquippedItem.ShowCrosshairsOnAim;
                PositionSprite(rect, x, y);
                UnityEngineUtility.SizeSprite(sprite, rect);
            }
            else img.enabled = false;
        }

        private void OnUpdateDominantItem(Item item, bool dominantItem)
        {
            if (item.DominantItem && item.IsActive()) OnEquipItem(item, -1);
            else if (m_EquippedItem == item)
            {
                m_EquippedItemCount--;
                if (m_EquippedItemCount == 0) ResetMonitor();
            }
        }

        private void OnUnequipItem(Item item, int slotID)
        {
            if (item == m_EquippedItem)
            {
                m_EquippedItemCount--;
                if (m_EquippedItemCount == 0) ResetMonitor();
            }
        }

        private void ResetMonitor()
        {
            m_EquippedItem = null;
            m_EquippedItemCount = 0;
            m_CenterCrosshairsImage.sprite = m_DefaultSprite;
            m_CenterCrosshairsImage.enabled = m_DefaultSprite != null;
            if (m_LeftCrosshairsImage != null) m_LeftCrosshairsImage.enabled = false;
            if (m_TopCrosshairsImage != null) m_TopCrosshairsImage.enabled = false;
            if (m_RightCrosshairsImage != null) m_RightCrosshairsImage.enabled = false;
            if (m_BottomCrosshairsImage != null) m_BottomCrosshairsImage.enabled = false;
        }

        private void PositionSprite(RectTransform spriteRectTransform, float xPosition, float yPosition)
        {
            var position = spriteRectTransform.localPosition;
            position.x = xPosition;
            position.y = yPosition;
            spriteRectTransform.localPosition = position;
        }

        private void OnAddCrosshairsSpread(bool start, bool fromRecoil)
        {
            if (m_EquippedItem == null) return;
            if (start)
            {
                m_CurrentCrosshairsSpread = fromRecoil ? m_EquippedItem.MaxQuadrantSpread : 0;
                m_TargetCrosshairsSpread = fromRecoil ? 0 : m_EquippedItem.MaxQuadrantSpread;
            }
            else m_TargetCrosshairsSpread = 0;
        }

        private void OnAim(bool aim, bool inputStart)
        {
            if (inputStart) m_Aiming = aim;
        }

        private void EnableCrosshairsImage(bool enable)
        {
            m_CenterCrosshairsImage.enabled = enable && m_CenterCrosshairsImage.sprite != null;
            if (m_LeftCrosshairsImage != null) m_LeftCrosshairsImage.enabled = enable && m_LeftCrosshairsImage.sprite != null;
            if (m_TopCrosshairsImage != null) m_TopCrosshairsImage.enabled = enable && m_TopCrosshairsImage.sprite != null;
            if (m_RightCrosshairsImage != null) m_RightCrosshairsImage.enabled = enable && m_RightCrosshairsImage.sprite != null;
            if (m_BottomCrosshairsImage != null) m_BottomCrosshairsImage.enabled = enable && m_BottomCrosshairsImage.sprite != null;
            if (!enable) m_TargetCrosshairsSpread = m_CurrentCrosshairsSpread = 0;
        }

        private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
        {
            m_IsAutoFiring = false;
            if (m_DisableOnDeath) m_GameObject.SetActive(false);
        }

        private void OnRespawn()
        {
            if (m_DisableOnDeath && base.CanShowUI()) m_GameObject.SetActive(true);
            Update();
        }

        // Update this method to check for the tutorial lock
        protected override bool CanShowUI() => base.CanShowUI() && s_TutorialUnlocked && (!m_DisableOnDeath || (m_CharacterLocomotion != null && m_CharacterLocomotion.Alive));
    }
}