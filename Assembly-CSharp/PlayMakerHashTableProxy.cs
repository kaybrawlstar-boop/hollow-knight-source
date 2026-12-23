// Decompiled with JetBrains decompiler
// Type: PlayMakerHashTableProxy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using System.Collections;

#nullable disable
public class PlayMakerHashTableProxy : PlayMakerCollectionProxy
{
  public Hashtable _hashTable;
  private Hashtable _snapShot;

  public Hashtable hashTable => this._hashTable;

  public void Awake()
  {
    this._hashTable = new Hashtable();
    this.PreFillHashTable();
    this.TakeSnapShot();
  }

  public bool isCollectionDefined() => this.hashTable != null;

  public void TakeSnapShot()
  {
    this._snapShot = new Hashtable();
    foreach (object key in (IEnumerable) this._hashTable.Keys)
      this._snapShot[key] = this._hashTable[key];
  }

  public void RevertToSnapShot()
  {
    this._hashTable = new Hashtable();
    foreach (object key in (IEnumerable) this._snapShot.Keys)
      this._hashTable[key] = this._snapShot[key];
  }

  public void InspectorEdit(int index) => this.dispatchEvent(this.setEvent, (object) index, "int");

  private void PreFillHashTable()
  {
    for (int index = 0; index < this.preFillKeyList.Count; ++index)
    {
      switch (this.preFillType)
      {
        case PlayMakerCollectionProxy.VariableEnum.GameObject:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillGameObjectList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Int:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillIntList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Float:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillFloatList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.String:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillStringList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Bool:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillBoolList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Vector3:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillVector3List[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Rect:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillRectList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Quaternion:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillQuaternionList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Color:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillColorList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Material:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillMaterialList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Texture:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillTextureList[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.Vector2:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillVector2List[index];
          break;
        case PlayMakerCollectionProxy.VariableEnum.AudioClip:
          this.hashTable[(object) this.preFillKeyList[index]] = (object) this.preFillAudioClipList[index];
          break;
      }
    }
  }
}
