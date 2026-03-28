using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class ProceduralCreatureController_Avatar : MonoBehaviour
{
    [Header("Configuración de Estados")]
    public LocomotionMode currentMode = LocomotionMode.Biped;
    public float transitionSpeed = 2f;

    [Header("Referencias del Avatar")]
    public Animator animator;
    public Transform rootBone; // Asignar manualmente desde el avatar

    [Header("Sistemas Simplificados")]
    public FootPlacementSystem_Avatar footPlacement;
    public SpineController_Avatar spineController;
    public LookAtController_Avatar lookAtController;
    public LocomotionStateMachine_Avatar stateMachine;

    // Bones que se obtienen automáticamente del avatar
    [HideInInspector] public Transform leftFoot;
    [HideInInspector] public Transform rightFoot;
    [HideInInspector] public Transform leftHand;
    [HideInInspector] public Transform rightHand;
    [HideInInspector] public Transform head;
    [HideInInspector] public Transform spine;
    [HideInInspector] public Transform chest;
    [HideInInspector] public Transform neck;

    private void Start()
    {
        AutoFindAvatarBones();
        InitializeSystems();
    }

    /// <summary>
    /// Busca automáticamente los bones del avatar usando HumanBodyBones
    /// </summary>
    private void AutoFindAvatarBones()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        // Obtener bones usando el sistema de Avatar de Unity
        leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
        rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
        leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
        rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        head = animator.GetBoneTransform(HumanBodyBones.Head);
        neck = animator.GetBoneTransform(HumanBodyBones.Neck);
        spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        chest = animator.GetBoneTransform(HumanBodyBones.Chest);

        // Si no se encuentra el chest, usar upper chest
        if (chest == null)
        {
            chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
        }

        // Log de bones encontrados para debugging
        LogFoundBones();
    }

    private void LogFoundBones()
    {
        Debug.Log($"Bones encontrados: " +
                 $"LeftFoot: {(leftFoot != null ? "Si" : "No")} " +
                 $"RightFoot: {(rightFoot != null ? "Si" : "No")} " +
                 $"LeftHand: {(leftHand != null ? "Si" : "No")} " +
                 $"RightHand: {(rightHand != null ? "Si" : "No")} " +
                 $"Head: {(head != null ? "Si" : "No")} " +
                 $"Spine: {(spine != null ? "Si" : "No")}");
    }

    private void InitializeSystems()
    {
        footPlacement.Initialize(this);
        spineController.Initialize(this);
        lookAtController.Initialize(this);
        stateMachine.Initialize(this);
    }

    private void Update()
    {
        stateMachine.UpdateState();
    }

    private void LateUpdate()
    {
        // Aplicar modificaciones procedurales
        footPlacement.UpdateFootPlacement();
        spineController.UpdateSpineBending();
        lookAtController.UpdateLookAt();
    }
}