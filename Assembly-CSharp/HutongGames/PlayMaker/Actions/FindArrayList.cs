// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.FindArrayList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

[ActionCategory("ArrayMaker/ArrayList")]
[HutongGames.PlayMaker.Tooltip("Finds an ArrayList by reference. Warning: this function can be very slow.")]
public class FindArrayList : CollectionsActions
{
  [ActionSection("Set up")]
  [RequiredField]
  [UIHint(UIHint.FsmString)]
  [HutongGames.PlayMaker.Tooltip("Author defined Reference of the PlayMaker ArrayList Proxy component")]
  public FsmString ArrayListReference;
  [ActionSection("Result")]
  [RequiredField]
  [HutongGames.PlayMaker.Tooltip("Store the GameObject hosting the PlayMaker ArrayList Proxy component here")]
  public FsmGameObject store;
  public FsmEvent foundEvent;
  public FsmEvent notFoundEvent;

  public override void Reset()
  {
    this.ArrayListReference = (FsmString) "";
    this.store = (FsmGameObject) null;
    this.foundEvent = (FsmEvent) null;
    this.notFoundEvent = (FsmEvent) null;
  }

  public override void OnEnter()
  {
    foreach (PlayMakerArrayListProxy makerArrayListProxy in UnityEngine.Object.FindObjectsOfType((System.Type) typeof (PlayMakerArrayListProxy)) as PlayMakerArrayListProxy[])
    {
      if (makerArrayListProxy.referenceName == this.ArrayListReference.Value)
      {
        this.store.Value = makerArrayListProxy.gameObject;
        this.Fsm.Event(this.foundEvent);
        return;
      }
    }
    this.store.Value = (GameObject) null;
    this.Fsm.Event(this.notFoundEvent);
    this.Finish();
  }
}
