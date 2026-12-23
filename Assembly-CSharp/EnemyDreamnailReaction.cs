// Decompiled with JetBrains decompiler
// Type: EnemyDreamnailReaction
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using HutongGames.PlayMaker;
using UnityEngine;

#nullable disable
public class EnemyDreamnailReaction : MonoBehaviour
{
  private const int RegularMPGain = 33;
  private const int BoostedMPGain = 66;
  private const float AttackMagnitude = 2f;
  private const float CooldownDuration = 0.2f;
  [SerializeField]
  private int convoAmount;
  [SerializeField]
  private string convoTitle;
  [SerializeField]
  private bool startSuppressed;
  [SerializeField]
  private bool noSoul;
  [SerializeField]
  private GameObject dreamImpactPrefab;
  public bool allowUseChildColliders;
  private EnemyDreamnailReaction.States state;
  private float cooldownTimeRemaining;

  protected void Reset()
  {
    this.convoAmount = 8;
    this.convoTitle = "GENERIC";
    this.startSuppressed = false;
  }

  protected void Start()
  {
    this.state = this.startSuppressed ? EnemyDreamnailReaction.States.Suppressed : EnemyDreamnailReaction.States.Ready;
  }

  public void RecieveDreamImpact()
  {
    if (this.state != EnemyDreamnailReaction.States.Ready)
      return;
    if (!this.noSoul)
      HeroController.instance.AddMPCharge(GameManager.instance.playerData.GetBool("equippedCharm_30") ? 66 : 33);
    this.ShowConvo();
    if ((Object) this.dreamImpactPrefab != (Object) null)
      this.dreamImpactPrefab.Spawn().transform.position = this.transform.position;
    Recoil component1 = this.GetComponent<Recoil>();
    if ((Object) component1 != (Object) null)
    {
      bool flag = (double) HeroController.instance.transform.localScale.x <= 0.0;
      component1.RecoilByDirection(flag ? 0 : 2, 2f);
    }
    SpriteFlash component2 = this.gameObject.GetComponent<SpriteFlash>();
    if ((Object) component2 != (Object) null)
      component2.flashDreamImpact();
    this.state = EnemyDreamnailReaction.States.CoolingDown;
    this.cooldownTimeRemaining = 0.2f;
  }

  public void MakeReady()
  {
    if (this.state != EnemyDreamnailReaction.States.Suppressed)
      return;
    this.state = EnemyDreamnailReaction.States.Ready;
  }

  public void SetConvoTitle(string title) => this.convoTitle = title;

  private void ShowConvo()
  {
    PlayMakerFSM fsmOnGameObject = PlayMakerFSM.FindFsmOnGameObject(FsmVariables.GlobalVariables.GetFsmGameObject("Enemy Dream Msg").Value, "Display");
    fsmOnGameObject.FsmVariables.GetFsmInt("Convo Amount").Value = this.convoAmount;
    fsmOnGameObject.FsmVariables.GetFsmString("Convo Title").Value = this.convoTitle;
    fsmOnGameObject.SendEvent("DISPLAY ENEMY DREAM");
  }

  protected void Update()
  {
    if (this.state != EnemyDreamnailReaction.States.CoolingDown)
      return;
    this.cooldownTimeRemaining -= Time.deltaTime;
    if ((double) this.cooldownTimeRemaining > 0.0)
      return;
    this.state = EnemyDreamnailReaction.States.Ready;
  }

  private enum States
  {
    Suppressed,
    Ready,
    CoolingDown,
  }
}
