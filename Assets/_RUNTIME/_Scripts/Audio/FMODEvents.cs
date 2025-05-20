using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{
    [field: Header("gun fire")]
    [field: SerializeField] public EventReference gun_fire { get; private set; }

    [field: Header("NoAmmo")]
    [field: SerializeField] public EventReference NoAmmo { get; private set; }

    [field: Header("BombExplode")]
    [field: SerializeField] public EventReference BombExplode { get; private set; }

    [field: Header("AmmoPickUp")]
    [field: SerializeField] public EventReference AmmoPickUp { get; private set; }

    [field: Header("SprayCan")]
    [field: SerializeField] public EventReference SprayCan { get; private set; }

    [field: Header("SprayReload")]
    [field: SerializeField] public EventReference SprayReload { get; private set; }

    [field: Header("SeenByCamera")]
    [field: SerializeField] public EventReference SeenByCamera { get; private set; }

    [field: Header("SeenByRobot")]
    [field: SerializeField] public EventReference SeenByRobot { get; private set; }

    [field: Header("robotMove")]
    [field: SerializeField] public EventReference robotMove { get; private set; }

    [field: Header("PlayerFootSteps")]
    [field: SerializeField] public EventReference PlayerFootSteps2 { get; private set; }

    [field: Header("PlayerHurt")]
    [field: SerializeField] public EventReference PlayerHurt { get; private set; }

    [field: Header("ButtonClick")]
    [field: SerializeField] public EventReference ButtonClick{ get; private set; }

    [field: Header("Door")]
    [field: SerializeField] public EventReference Door { get; private set; }

    [field: Header("robotGun")]
    [field: SerializeField] public EventReference robotGun { get; private set; }

    [field: Header("robotHit")]
    [field: SerializeField] public EventReference robotHit { get; private set; }

    [field: Header("PaintLight")]
    [field: SerializeField] public EventReference paintLight { get; private set; }

    [field: Header("robotChase")]
    [field: SerializeField] public EventReference robotChase { get; private set; }

    [field: Header("mainMenu")]
    [field: SerializeField] public EventReference mainMenu { get; private set; }

    [field: Header("levelMusic")]
    [field: SerializeField] public EventReference levelMusic { get; private set; }

    [field: Header("tutorialAudio")]
    [field: SerializeField] public EventReference tutorialAudio { get; private set; }

    [field: Header("button")]
    [field: SerializeField] public EventReference Button { get; private set; }

    [field: Header("ding")]
    [field: SerializeField] public EventReference Ding { get; private set; }


    public static FMODEvents instance { get; private set; }
    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("More than one FMOD events instance found.");
        }
        instance = this;

    }




}
