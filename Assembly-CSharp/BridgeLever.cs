// Decompiled with JetBrains decompiler
// Type: BridgeLever
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;
using UnityEngine;

#nullable disable
public class BridgeLever : MonoBehaviour
{
  public string playerDataBool = "cityBridge1";
  public Collider2D bridgeCollider;
  [Space]
  public BridgeSection[] sections;
  [Space]
  public AudioSource audioPlayerPrefab;
  public AudioEvent switchSound;
  public GameObject strikeNailPrefab;
  public Transform hitOrigin;
  private tk2dSpriteAnimator anim;
  private AudioSource source;
  private bool activated;

  private void Awake()
  {
    this.anim = this.GetComponent<tk2dSpriteAnimator>();
    this.source = this.GetComponent<AudioSource>();
  }

  private void Start()
  {
    this.activated = GameManager.instance.playerData.GetBool(this.playerDataBool);
    if (this.activated)
    {
      this.bridgeCollider.enabled = true;
      foreach (BridgeSection section in this.sections)
        section.Open(this, false);
      this.anim.Play("Lever Activated");
    }
    else
      this.bridgeCollider.enabled = false;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (this.activated || !(collision.tag == "Nail Attack"))
      return;
    this.activated = true;
    this.StartCoroutine((IEnumerator) this.OpenBridge());
  }

  private IEnumerator OpenBridge()
  {
    GameManager.instance.playerData.SetBool(this.playerDataBool, true);
    this.switchSound.SpawnAndPlayOneShot(this.audioPlayerPrefab, this.transform.position);
    GameManager.instance.FreezeMoment(1);
    GameCameras.instance.cameraShakeFSM.SendEvent("EnemyKillShake");
    if ((bool) (Object) this.strikeNailPrefab)
      this.strikeNailPrefab.Spawn(this.hitOrigin.position);
    this.anim.Play("Lever Hit");
    this.bridgeCollider.enabled = true;
    yield return (object) new WaitForSeconds(0.1f);
    FSMUtility.SetBool(GameCameras.instance.cameraShakeFSM, "RumblingMed", true);
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(HeroController.instance.gameObject, "Roar Lock");
    if ((bool) (Object) fsmOnGameObject)
      fsmOnGameObject.FsmVariables.FindFsmGameObject("Roar Object").Value = this.gameObject;
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR ENTER");
    foreach (BridgeSection section in this.sections)
      section.Open(this);
    this.source.Play();
    yield return (object) new WaitForSeconds(3.25f);
    this.source.Stop();
    FSMUtility.SetBool(GameCameras.instance.cameraShakeFSM, "RumblingMed", false);
    GameCameras.instance.cameraShakeFSM.SendEvent("StopRumble");
    FSMUtility.SendEventToGameObject(HeroController.instance.gameObject, "ROAR EXIT");
  }
}
