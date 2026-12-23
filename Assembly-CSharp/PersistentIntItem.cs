// Decompiled with JetBrains decompiler
// Type: PersistentIntItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class PersistentIntItem : MonoBehaviour
{
  [SerializeField]
  [Tooltip("If checked, this object will reset its state under certain circumstances such as hero death.")]
  public bool semiPersistent;
  [SerializeField]
  public PersistentIntData persistentIntData;
  private GameManager gm;
  private PlayMakerFSM myFSM;

  private void Awake() => this.persistentIntData.semiPersistent = this.semiPersistent;

  private void OnEnable()
  {
    this.gm = GameManager.instance;
    this.gm.SavePersistentObjects += new GameManager.SavePersistentState(this.SaveState);
    if (this.semiPersistent)
      this.gm.ResetSemiPersistentObjects += new GameManager.ResetSemiPersistentState(this.ResetState);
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
    this.SetMyID();
    PersistentIntData myState = SceneData.instance.FindMyState(this.persistentIntData);
    if (myState != null)
    {
      this.persistentIntData.value = myState.value;
      if ((Object) this.myFSM != (Object) null)
        this.myFSM.FsmVariables.GetFsmInt("Value").Value = myState.value;
      else
        this.LookForMyFSM();
    }
    else
      this.UpdateValueFromFSM();
  }

  private void SaveState()
  {
    this.SetMyID();
    this.UpdateValueFromFSM();
    SceneData.instance.SaveMyState(this.persistentIntData);
  }

  private void ResetState()
  {
    if (!this.semiPersistent)
      return;
    this.persistentIntData.value = -1;
    if ((Object) this.myFSM != (Object) null)
      this.myFSM.SendEvent("RESET");
    else
      Debug.LogError((object) "Persistent Bool Item - Couldn't reset value on FSM because it's missing.");
  }

  private void SetMyID()
  {
    if (string.IsNullOrEmpty(this.persistentIntData.id))
      this.persistentIntData.id = this.name;
    if (!string.IsNullOrEmpty(this.persistentIntData.sceneName))
      return;
    this.persistentIntData.sceneName = GameManager.GetBaseSceneName(this.gameObject.scene.name);
  }

  private void UpdateValueFromFSM()
  {
    if ((Object) this.myFSM != (Object) null)
      this.persistentIntData.value = this.myFSM.FsmVariables.GetFsmInt("Value").Value;
    else
      this.LookForMyFSM();
  }

  private void SetValueOnFSM(int newValue)
  {
    if (!((Object) this.myFSM != (Object) null))
      return;
    this.myFSM.FsmVariables.GetFsmInt("Value").Value = newValue;
  }

  private void LookForMyFSM()
  {
    PlayMakerFSM[] components = this.GetComponents<PlayMakerFSM>();
    if (components == null)
    {
      Debug.LogErrorFormat("Persistent Int Item ({0}) does not have a PlayMakerFSM attached to read state from.", (object) this.name);
    }
    else
    {
      this.myFSM = FSMUtility.FindFSMWithPersistentInt(components);
      if (!((Object) this.myFSM == (Object) null))
        return;
      Debug.LogErrorFormat("Persistent Int Item ({0}) does not have a PlayMakerFSM attached to read state from.", (object) this.name);
    }
  }
}
