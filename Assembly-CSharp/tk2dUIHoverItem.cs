// Decompiled with JetBrains decompiler
// Type: tk2dUIHoverItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System;
using UnityEngine;

#nullable disable
[AddComponentMenu("2D Toolkit/UI/tk2dUIHoverItem")]
public class tk2dUIHoverItem : tk2dUIBaseItemControl
{
  public GameObject outStateGO;
  public GameObject overStateGO;
  private bool isOver;
  public string SendMessageOnToggleHoverMethodName = "";

  public event Action<tk2dUIHoverItem> OnToggleHover;

  public bool IsOver
  {
    get => this.isOver;
    set
    {
      if (this.isOver == value)
        return;
      this.isOver = value;
      this.SetState();
      if (this.OnToggleHover != null)
        this.OnToggleHover(this);
      this.DoSendMessage(this.SendMessageOnToggleHoverMethodName, (object) this);
    }
  }

  private void Start() => this.SetState();

  private void OnEnable()
  {
    if (!(bool) (UnityEngine.Object) this.uiItem)
      return;
    this.uiItem.OnHoverOver += new Action(this.HoverOver);
    this.uiItem.OnHoverOut += new Action(this.HoverOut);
  }

  private void OnDisable()
  {
    if (!(bool) (UnityEngine.Object) this.uiItem)
      return;
    this.uiItem.OnHoverOver -= new Action(this.HoverOver);
    this.uiItem.OnHoverOut -= new Action(this.HoverOut);
  }

  private void HoverOver() => this.IsOver = true;

  private void HoverOut() => this.IsOver = false;

  public void SetState()
  {
    tk2dUIBaseItemControl.ChangeGameObjectActiveStateWithNullCheck(this.overStateGO, this.isOver);
    tk2dUIBaseItemControl.ChangeGameObjectActiveStateWithNullCheck(this.outStateGO, !this.isOver);
  }
}
