// Decompiled with JetBrains decompiler
// Type: SetPosIfPlayerdataBool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class SetPosIfPlayerdataBool : MonoBehaviour
{
  public string playerDataBool;
  public bool setX;
  public float XPos;
  public bool setY;
  public float YPos;
  public bool onceOnly;
  private bool hasSet;
  private bool hasChecked;

  private void OnEnable()
  {
    foreach (SetPosIfPlayerdataBool component in this.GetComponents<SetPosIfPlayerdataBool>())
      component.DoCheck();
  }

  private void OnDisable() => this.hasChecked = false;

  private void DoCheck()
  {
    if (this.hasChecked)
      return;
    this.hasChecked = true;
    if (this.hasSet && this.onceOnly || !PlayerData.instance.GetBool(this.playerDataBool))
      return;
    if (this.setX)
      this.transform.localPosition = new Vector3(this.XPos, this.transform.localPosition.y, this.transform.localPosition.z);
    if (this.setY)
      this.transform.localPosition = new Vector3(this.transform.localPosition.x, this.YPos, this.transform.localPosition.z);
    this.hasSet = true;
  }
}
