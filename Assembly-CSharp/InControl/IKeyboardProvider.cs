// Decompiled with JetBrains decompiler
// Type: InControl.IKeyboardProvider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

#nullable disable
namespace InControl;

public interface IKeyboardProvider
{
  void Setup();

  void Reset();

  void Update();

  bool AnyKeyIsPressed();

  bool GetKeyIsPressed(Key control);

  string GetNameForKey(Key control);
}
