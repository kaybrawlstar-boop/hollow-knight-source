// Decompiled with JetBrains decompiler
// Type: HutongGames.PlayMaker.Actions.ComponentAction`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using UnityEngine;

#nullable disable
namespace HutongGames.PlayMaker.Actions;

public abstract class ComponentAction<T> : FsmStateAction where T : Component
{
  private GameObject cachedGameObject;
  private T component;

  protected Rigidbody rigidbody => (object) this.component as Rigidbody;

  protected Rigidbody2D rigidbody2d => (object) this.component as Rigidbody2D;

  protected Renderer renderer => (object) this.component as Renderer;

  protected Animation animation => (object) this.component as Animation;

  protected AudioSource audio => (object) this.component as AudioSource;

  protected Camera camera => (object) this.component as Camera;

  protected Light light => (object) this.component as Light;

  protected bool UpdateCache(GameObject go)
  {
    if ((Object) go == (Object) null)
      return false;
    if ((Object) this.component == (Object) null || (Object) this.cachedGameObject != (Object) go)
    {
      this.component = go.GetComponent<T>();
      this.cachedGameObject = go;
      if ((Object) this.component == (Object) null)
        this.LogWarning($"Missing component: {typeof (T).FullName} on: {go.name}");
    }
    return (Object) this.component != (Object) null;
  }
}
