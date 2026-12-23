// Decompiled with JetBrains decompiler
// Type: PersistentBoolItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class PersistentBoolItem : MonoBehaviour
{
  [SerializeField]
  public bool semiPersistent;
  [SerializeField]
  public PersistentBoolData persistentBoolData;
  private GameManager gm;
  private PlayMakerFSM myFSM;
  private bool started;

  public event PersistentBoolItem.BoolEvent OnSetSaveState;

  public event PersistentBoolItem.BoolRefEvent OnGetSaveState;

  private void Awake() => this.persistentBoolData.semiPersistent = this.semiPersistent;

  private void OnEnable()
  {
    this.gm = GameManager.instance;
    this.gm.SavePersistentObjects += new GameManager.SavePersistentState(this.SaveState);
    if (this.semiPersistent)
      this.gm.ResetSemiPersistentObjects += new GameManager.ResetSemiPersistentState(this.ResetState);
    if (this.OnGetSaveState != null)
      return;
    this.LookForMyFSM();
  }

  private void OnDisable()
  {
    if (!((Object) this.gm != (Object) null))
      return;
    this.gm.SavePersistentObjects -= new GameManager.SavePersistentState(this.SaveState);
    this.gm.ResetSemiPersistentObjects -= new GameManager.ResetSemiPersistentState(this.ResetState);
  }

  private void Start()
  {
    if (this.started)
      return;
    this.SetMyID();
    PersistentBoolData myState = SceneData.instance.FindMyState(this.persistentBoolData);
    if (myState != null)
    {
      this.persistentBoolData.activated = myState.activated;
      if (this.OnSetSaveState != null)
        this.OnSetSaveState(myState.activated);
      else if ((Object) this.myFSM != (Object) null)
        this.myFSM.FsmVariables.FindFsmBool("Activated").Value = myState.activated;
      else
        this.LookForMyFSM();
    }
    else if (this.OnGetSaveState != null)
      this.OnGetSaveState(ref this.persistentBoolData.activated);
    else
      this.UpdateActivatedFromFSM();
  }

  public void SaveState()
  {
    this.SetMyID();
    if (this.OnGetSaveState != null)
      this.OnGetSaveState(ref this.persistentBoolData.activated);
    else
      this.UpdateActivatedFromFSM();
    SceneData.instance.SaveMyState(this.persistentBoolData);
  }

  private void ResetState()
  {
    if (!this.semiPersistent)
      return;
    this.persistentBoolData.activated = false;
    if ((Object) this.myFSM != (Object) null)
      this.myFSM.SendEvent("RESET");
    else
      Debug.LogWarning((object) "Persistent Bool Item - Couldn't reset value on FSM because it's missing.");
  }

  private void SetMyID()
  {
    if (string.IsNullOrEmpty(this.persistentBoolData.id))
      this.persistentBoolData.id = this.name;
    if (!string.IsNullOrEmpty(this.persistentBoolData.sceneName))
      return;
    this.persistentBoolData.sceneName = GameManager.GetBaseSceneName(this.gameObject.scene.name);
  }

  public void PreSetup() => this.Start();

  private void UpdateActivatedFromFSM()
  {
    if ((Object) this.myFSM != (Object) null)
      this.persistentBoolData.activated = this.myFSM.FsmVariables.FindFsmBool("Activated").Value;
    else
      this.LookForMyFSM();
  }

  private void LookForMyFSM()
  {
    PlayMakerFSM[] components = this.GetComponents<PlayMakerFSM>();
    if (components == null)
    {
      Debug.LogErrorFormat("Persistent Bool Item ({0}) does not have a PlayMakerFSM attached to read state from.", (object) this.name);
    }
    else
    {
      this.myFSM = FSMUtility.FindFSMWithPersistentBool(components);
      if (!((Object) this.myFSM == (Object) null))
        return;
      Debug.LogErrorFormat("Persistent Bool Item ({0}) does not have a PlayMakerFSM attached to read state from.", (object) this.name);
    }
  }

  public delegate void BoolEvent(bool value);

  public delegate void BoolRefEvent(ref bool value);
}
