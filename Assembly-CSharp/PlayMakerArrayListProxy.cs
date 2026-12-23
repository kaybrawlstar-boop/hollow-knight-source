// Decompiled with JetBrains decompiler
// Type: PlayMakerArrayListProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;

#nullable disable
public class PlayMakerArrayListProxy : PlayMakerCollectionProxy
{
  public ArrayList _arrayList;
  private ArrayList _snapShot;

  public ArrayList arrayList => this._arrayList;

  public void Awake()
  {
    this._arrayList = new ArrayList();
    this.PreFillArrayList();
    this.TakeSnapShot();
  }

  public bool isCollectionDefined() => this.arrayList != null;

  public void TakeSnapShot()
  {
    this._snapShot = new ArrayList();
    this._snapShot.AddRange((ICollection) this._arrayList);
  }

  public void RevertToSnapShot()
  {
    this._arrayList = new ArrayList();
    this._arrayList.AddRange((ICollection) this._snapShot);
  }

  public void Add(object value, string type, bool silent = false)
  {
    this.arrayList.Add(value);
    if (silent)
      return;
    this.dispatchEvent(this.addEvent, value, type);
  }

  public int AddRange(ICollection collection, string type)
  {
    this.arrayList.AddRange(collection);
    return this.arrayList.Count;
  }

  public void InspectorEdit(int index) => this.dispatchEvent(this.setEvent, (object) index, "int");

  public void Set(int index, object value, string type)
  {
    this.arrayList[index] = value;
    this.dispatchEvent(this.setEvent, (object) index, "int");
  }

  public bool Remove(object value, string type, bool silent = false)
  {
    if (!this.arrayList.Contains(value))
      return false;
    this.arrayList.Remove(value);
    if (!silent)
      this.dispatchEvent(this.removeEvent, value, type);
    return true;
  }

  private void PreFillArrayList()
  {
    switch (this.preFillType)
    {
      case PlayMakerCollectionProxy.VariableEnum.GameObject:
        this.arrayList.InsertRange(0, (ICollection) this.preFillGameObjectList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Int:
        this.arrayList.InsertRange(0, (ICollection) this.preFillIntList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Float:
        this.arrayList.InsertRange(0, (ICollection) this.preFillFloatList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.String:
        this.arrayList.InsertRange(0, (ICollection) this.preFillStringList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Bool:
        this.arrayList.InsertRange(0, (ICollection) this.preFillBoolList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Vector3:
        this.arrayList.InsertRange(0, (ICollection) this.preFillVector3List);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Rect:
        this.arrayList.InsertRange(0, (ICollection) this.preFillRectList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Quaternion:
        this.arrayList.InsertRange(0, (ICollection) this.preFillQuaternionList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Color:
        this.arrayList.InsertRange(0, (ICollection) this.preFillColorList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Material:
        this.arrayList.InsertRange(0, (ICollection) this.preFillMaterialList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Texture:
        this.arrayList.InsertRange(0, (ICollection) this.preFillTextureList);
        break;
      case PlayMakerCollectionProxy.VariableEnum.Vector2:
        this.arrayList.InsertRange(0, (ICollection) this.preFillVector2List);
        break;
      case PlayMakerCollectionProxy.VariableEnum.AudioClip:
        this.arrayList.InsertRange(0, (ICollection) this.preFillAudioClipList);
        break;
    }
  }
}
