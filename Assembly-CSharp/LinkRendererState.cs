// Decompiled with JetBrains decompiler
// Type: LinkRendererState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
public class LinkRendererState : MonoBehaviour
{
  public Renderer parent;
  public Renderer child;

  private void Start() => this.UpdateLink();

  private void Update() => this.UpdateLink();

  private void UpdateLink()
  {
    if (!(bool) (Object) this.parent || !(bool) (Object) this.child || this.child.enabled == this.parent.enabled)
      return;
    this.child.enabled = this.parent.enabled;
  }
}
