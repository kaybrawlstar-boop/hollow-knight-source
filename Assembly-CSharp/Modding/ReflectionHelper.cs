// Decompiled with JetBrains decompiler
// Type: Modding.ReflectionHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2B54CDAF-7A93-4F0E-B297-D50C4090EA9F
// Assembly location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.dll
// XML documentation location: D:\SteamLibrary\steamapps\common\Hollow Knight\hollow_knight_Data\Managed\Assembly-CSharp.xml

using JetBrains.Annotations;
using MonoMod.Utils;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading.Tasks;

#nullable disable
namespace Modding;

/// <summary>A class to aid in reflection while caching it.</summary>
public static class ReflectionHelper
{
  private static readonly ConcurrentDictionary<System.Type, ConcurrentDictionary<string, FieldInfo>> Fields = new ConcurrentDictionary<System.Type, ConcurrentDictionary<string, FieldInfo>>();
  private static readonly ConcurrentDictionary<FieldInfo, Delegate> FieldGetters = new ConcurrentDictionary<FieldInfo, Delegate>();
  private static readonly ConcurrentDictionary<FieldInfo, Delegate> FieldSetters = new ConcurrentDictionary<FieldInfo, Delegate>();
  private static readonly ConcurrentDictionary<System.Type, ConcurrentDictionary<string, PropertyInfo>> Properties = new ConcurrentDictionary<System.Type, ConcurrentDictionary<string, PropertyInfo>>();
  private static readonly ConcurrentDictionary<PropertyInfo, Delegate> PropertyGetters = new ConcurrentDictionary<PropertyInfo, Delegate>();
  private static readonly ConcurrentDictionary<PropertyInfo, Delegate> PropertySetters = new ConcurrentDictionary<PropertyInfo, Delegate>();
  private static readonly ConcurrentDictionary<System.Type, ConcurrentDictionary<string, MethodInfo>> Methods = new ConcurrentDictionary<System.Type, ConcurrentDictionary<string, MethodInfo>>();
  private static readonly ConcurrentDictionary<MethodInfo, FastReflectionDelegate> MethodsDelegates = new ConcurrentDictionary<MethodInfo, FastReflectionDelegate>();
  private static bool _preloaded;

  /// <summary>
  ///     Caches all fields on a type to frontload cost of reflection
  /// </summary>
  /// <typeparam name="T">The type to cache</typeparam>
  private static void CacheFields<T>()
  {
    System.Type t = typeof (T);
    ConcurrentDictionary<string, FieldInfo> tFields;
    if (!ReflectionHelper.Fields.TryGetValue(t, out tFields))
      tFields = new ConcurrentDictionary<string, FieldInfo>();
    MethodInfo getInstanceFieldGetter = typeof (ReflectionHelper).GetMethod("GetInstanceFieldGetter", BindingFlags.Static | BindingFlags.NonPublic);
    MethodInfo getStaticFieldGetter = typeof (ReflectionHelper).GetMethod("GetStaticFieldGetter", BindingFlags.Static | BindingFlags.NonPublic);
    MethodInfo getInstanceFieldSetter = typeof (ReflectionHelper).GetMethod("GetInstanceFieldSetter", BindingFlags.Static | BindingFlags.NonPublic);
    MethodInfo getStaticFieldSetter = typeof (ReflectionHelper).GetMethod("GetStaticFieldSetter", BindingFlags.Static | BindingFlags.NonPublic);
    Parallel.ForEach<FieldInfo>((IEnumerable<FieldInfo>) t.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic), (Action<FieldInfo>) (field =>
    {
      tFields[field.Name] = field;
      if (field.IsLiteral)
        return;
      object[] parameters = new object[1]{ (object) field };
      if (field.IsStatic)
        getStaticFieldGetter?.MakeGenericMethod(field.FieldType).Invoke((object) null, parameters);
      else
        getInstanceFieldGetter?.MakeGenericMethod(t, field.FieldType).Invoke((object) null, parameters);
      if (field.IsInitOnly)
        return;
      if (field.IsStatic)
        getStaticFieldSetter?.MakeGenericMethod(field.FieldType).Invoke((object) null, parameters);
      else
        getInstanceFieldSetter?.MakeGenericMethod(t, field.FieldType).Invoke((object) null, parameters);
    }));
  }

  internal static void PreloadCommonTypes()
  {
    if (ReflectionHelper._preloaded)
      return;
    Stopwatch stopwatch = new Stopwatch();
    stopwatch.Start();
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated field
    Parallel.Invoke(ReflectionHelper.\u003C\u003EO.\u003C0\u003E__CacheFields ?? (ReflectionHelper.\u003C\u003EO.\u003C0\u003E__CacheFields = new Action(ReflectionHelper.CacheFields<PlayerData>)), ReflectionHelper.\u003C\u003EO.\u003C1\u003E__CacheFields ?? (ReflectionHelper.\u003C\u003EO.\u003C1\u003E__CacheFields = new Action(ReflectionHelper.CacheFields<HeroController>)), ReflectionHelper.\u003C\u003EO.\u003C2\u003E__CacheFields ?? (ReflectionHelper.\u003C\u003EO.\u003C2\u003E__CacheFields = new Action(ReflectionHelper.CacheFields<HeroControllerStates>)), ReflectionHelper.\u003C\u003EO.\u003C3\u003E__CacheFields ?? (ReflectionHelper.\u003C\u003EO.\u003C3\u003E__CacheFields = new Action(ReflectionHelper.CacheFields<GameManager>)), ReflectionHelper.\u003C\u003EO.\u003C4\u003E__CacheFields ?? (ReflectionHelper.\u003C\u003EO.\u003C4\u003E__CacheFields = new Action(ReflectionHelper.CacheFields<UIManager>)));
    stopwatch.Stop();
    Logger.APILogger.Log($"Preloaded reflection in {stopwatch.ElapsedMilliseconds}ms");
    ReflectionHelper._preloaded = true;
  }

  /// <summary>Gets a field on a type</summary>
  /// <param name="t">Type</param>
  /// <param name="field">Field name</param>
  /// <param name="instance"></param>
  /// <returns>FieldInfo for field or null if field does not exist.</returns>
  [PublicAPI]
  public static FieldInfo GetFieldInfo(System.Type t, string field, bool instance = true)
  {
    ConcurrentDictionary<string, FieldInfo> concurrentDictionary;
    if (!ReflectionHelper.Fields.TryGetValue(t, out concurrentDictionary))
      ReflectionHelper.Fields[t] = concurrentDictionary = new ConcurrentDictionary<string, FieldInfo>();
    FieldInfo fieldInfo;
    if (concurrentDictionary.TryGetValue(field, out fieldInfo))
      return fieldInfo;
    FieldInfo field1 = t.GetField(field, (BindingFlags) (48 /*0x30*/ | (instance ? 4 : 8)));
    if (field1 != (FieldInfo) null)
      concurrentDictionary.TryAdd(field, field1);
    return field1;
  }

  /// <summary>Gets delegate getting field on type</summary>
  /// <param name="fi">FieldInfo for field.</param>
  /// <returns>Function which gets value of field</returns>
  private static Delegate GetInstanceFieldGetter<TType, TField>(FieldInfo fi)
  {
    Delegate instanceFieldGetter1;
    if (ReflectionHelper.FieldGetters.TryGetValue(fi, out instanceFieldGetter1))
      return instanceFieldGetter1;
    if (fi.IsLiteral)
      throw new ArgumentException("Field cannot be const", nameof (fi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"FieldAccess{fi.DeclaringType?.Name}{fi.Name}", typeof (TField), new System.Type[1]
    {
      typeof (TType)
    });
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Ldfld, fi);
    if (fi.FieldType.IsValueType && typeof (TField) == typeof (object))
      ilGenerator.Emit(OpCodes.Box, fi.FieldType);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate instanceFieldGetter2 = methodDefinition.Generate().CreateDelegate(typeof (Func<TType, TField>));
    ReflectionHelper.FieldGetters[fi] = instanceFieldGetter2;
    return instanceFieldGetter2;
  }

  private static Delegate GetStaticFieldGetter<TField>(FieldInfo fi)
  {
    Delegate staticFieldGetter1;
    if (ReflectionHelper.FieldGetters.TryGetValue(fi, out staticFieldGetter1))
      return staticFieldGetter1;
    if (fi.IsLiteral)
      throw new ArgumentException("Field cannot be const", nameof (fi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"FieldAccess{fi.DeclaringType?.Name}{fi.Name}", typeof (TField), System.Type.EmptyTypes);
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldsfld, fi);
    if (fi.FieldType.IsValueType && typeof (TField) == typeof (object))
      ilGenerator.Emit(OpCodes.Box, fi.FieldType);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate staticFieldGetter2 = methodDefinition.Generate().CreateDelegate(typeof (Func<TField>));
    ReflectionHelper.FieldGetters[fi] = staticFieldGetter2;
    return staticFieldGetter2;
  }

  /// <summary>Gets delegate setting field on type</summary>
  /// <param name="fi">FieldInfo for field.</param>
  /// <returns>Function which sets field passed as FieldInfo</returns>
  private static Delegate GetInstanceFieldSetter<TType, TField>(FieldInfo fi)
  {
    Delegate instanceFieldSetter1;
    if (ReflectionHelper.FieldSetters.TryGetValue(fi, out instanceFieldSetter1))
      return instanceFieldSetter1;
    if (fi.IsLiteral || fi.IsInitOnly)
      throw new ArgumentException("Field cannot be readonly or const", nameof (fi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"FieldSet{fi.DeclaringType?.Name}{fi.Name}", typeof (void), new System.Type[2]
    {
      typeof (TType),
      typeof (TField)
    });
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Ldarg_1);
    if (fi.FieldType.IsValueType && typeof (TField) == typeof (object))
      ilGenerator.Emit(OpCodes.Unbox_Any, fi.FieldType);
    ilGenerator.Emit(OpCodes.Stfld, fi);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate instanceFieldSetter2 = methodDefinition.Generate().CreateDelegate(typeof (Action<TType, TField>));
    ReflectionHelper.FieldSetters[fi] = instanceFieldSetter2;
    return instanceFieldSetter2;
  }

  private static Delegate GetStaticFieldSetter<TField>(FieldInfo fi)
  {
    Delegate staticFieldSetter1;
    if (ReflectionHelper.FieldSetters.TryGetValue(fi, out staticFieldSetter1))
      return staticFieldSetter1;
    if (fi.IsLiteral || fi.IsInitOnly)
      throw new ArgumentException("Field cannot be readonly or const", nameof (fi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"FieldSet{fi.DeclaringType?.Name}{fi.Name}", typeof (void), new System.Type[1]
    {
      typeof (TField)
    });
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    if (fi.FieldType.IsValueType && typeof (TField) == typeof (object))
      ilGenerator.Emit(OpCodes.Unbox_Any, fi.FieldType);
    ilGenerator.Emit(OpCodes.Stsfld, fi);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate staticFieldSetter2 = methodDefinition.Generate().CreateDelegate(typeof (Action<TField>));
    ReflectionHelper.FieldSetters[fi] = staticFieldSetter2;
    return staticFieldSetter2;
  }

  /// <summary>
  ///     Get a field on an object using a string. Cast to TCast before returning and if field doesn't exist return default.
  /// </summary>
  /// <param name="obj">Object/Object of type which the field is on</param>
  /// <param name="name">Name of the field</param>
  /// <param name="default">Default return</param>
  /// <typeparam name="TField">Type of field</typeparam>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  /// <typeparam name="TCast">Type of return.</typeparam>
  /// <returns>The value of a field on an object/type</returns>
  [PublicAPI]
  public static TCast GetField<TObject, TField, TCast>(TObject obj, string name, TCast @default = null)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(typeof (TObject), name);
    return !(fieldInfo == (FieldInfo) null) ? (TCast) (object) ((Func<TObject, TField>) ReflectionHelper.GetInstanceFieldGetter<TObject, TField>(fieldInfo))(obj) : @default;
  }

  /// <summary>Get a field on an object using a string.</summary>
  /// <param name="obj">Object/Object of type which the field is on</param>
  /// <param name="name">Name of the field</param>
  /// <typeparam name="TField">Type of field</typeparam>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  /// <returns>The value of a field on an object/type</returns>
  [PublicAPI]
  public static TField GetField<TObject, TField>(TObject obj, string name)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(typeof (TObject), name);
    if ((object) fieldInfo == null)
      throw new MissingFieldException($"Field {name} does not exist!");
    return ((Func<TObject, TField>) ReflectionHelper.GetInstanceFieldGetter<TObject, TField>(fieldInfo))(obj);
  }

  /// <summary>Get a static field on an type using a string.</summary>
  /// <param name="name">Name of the field</param>
  /// <typeparam name="TType">Type which static field resides upon</typeparam>
  /// <typeparam name="TField">Type of field</typeparam>
  /// <returns>The value of a field on an object/type</returns>
  [PublicAPI]
  public static TField GetField<TType, TField>(string name)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(typeof (TType), name, false);
    if ((object) fieldInfo == null)
      throw new MissingFieldException($"Field {name} does not exist!");
    return ((Func<TField>) ReflectionHelper.GetStaticFieldGetter<TField>(fieldInfo))();
  }

  /// <summary>
  ///     Get a static field on an type using a string. (for static classes)
  /// </summary>
  /// <param name="type">Static Type which static field resides upon</param>
  /// <param name="name">Name of the field</param>
  /// <typeparam name="TField">Type of field</typeparam>
  /// <returns>The value of a field on an object/type</returns>
  [PublicAPI]
  public static TField GetField<TField>(System.Type type, string name)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(type, name, false);
    if ((object) fieldInfo == null)
      throw new MissingFieldException($"Field {name} does not exist!");
    return ((Func<TField>) ReflectionHelper.GetStaticFieldGetter<TField>(fieldInfo))();
  }

  /// <summary>Set a field on an object using a string.</summary>
  /// <param name="obj">Object/Object of type which the field is on</param>
  /// <param name="name">Name of the field</param>
  /// <param name="value">Value to set the field to</param>
  /// <typeparam name="TField">Type of field</typeparam>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  [PublicAPI]
  public static void SetFieldSafe<TObject, TField>(TObject obj, string name, TField value)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(typeof (TObject), name);
    if (fieldInfo == (FieldInfo) null)
      return;
    ((Action<TObject, TField>) ReflectionHelper.GetInstanceFieldSetter<TObject, TField>(fieldInfo))(obj, value);
  }

  /// <summary>Set a field on an object using a string.</summary>
  /// <param name="obj">Object/Object of type which the field is on</param>
  /// <param name="name">Name of the field</param>
  /// <param name="value">Value to set the field to</param>
  /// <typeparam name="TField">Type of field</typeparam>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  [PublicAPI]
  public static void SetField<TObject, TField>(TObject obj, string name, TField value)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(typeof (TObject), name);
    if ((object) fieldInfo == null)
      throw new MissingFieldException($"Field {name} does not exist!");
    ((Action<TObject, TField>) ReflectionHelper.GetInstanceFieldSetter<TObject, TField>(fieldInfo))(obj, value);
  }

  /// <summary>Set a static field on an type using a string.</summary>
  /// <param name="name">Name of the field</param>
  /// <param name="value">Value to set the field to</param>
  /// <typeparam name="TType">Type which static field resides upon</typeparam>
  /// <typeparam name="TField">Type of field</typeparam>
  [PublicAPI]
  public static void SetField<TType, TField>(string name, TField value)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(typeof (TType), name, false);
    if ((object) fieldInfo == null)
      throw new MissingFieldException($"Field {name} does not exist!");
    ((Action<TField>) ReflectionHelper.GetInstanceFieldSetter<TType, TField>(fieldInfo))(value);
  }

  /// <summary>
  ///     Set a static field on an type using a string. (for static classes)
  /// </summary>
  /// <param name="type">Static Type which static field resides upon</param>
  /// <param name="name">Name of the field</param>
  /// <param name="value">Value to set the field to</param>
  /// <typeparam name="TField">Type of field</typeparam>
  [PublicAPI]
  public static void SetField<TField>(System.Type type, string name, TField value)
  {
    FieldInfo fieldInfo = ReflectionHelper.GetFieldInfo(type, name, false);
    if ((object) fieldInfo == null)
      throw new MissingFieldException($"Field {name} does not exist!");
    ((Action<TField>) ReflectionHelper.GetStaticFieldSetter<TField>(fieldInfo))(value);
  }

  /// <summary>Gets a property on a type</summary>
  /// <param name="t">Type</param>
  /// <param name="property">Property name</param>
  /// <param name="instance"></param>
  /// <returns>PropertyInfo for property or null if property does not exist.</returns>
  [PublicAPI]
  public static PropertyInfo GetPropertyInfo(System.Type t, string property, bool instance = true)
  {
    ConcurrentDictionary<string, PropertyInfo> concurrentDictionary;
    if (!ReflectionHelper.Properties.TryGetValue(t, out concurrentDictionary))
      ReflectionHelper.Properties[t] = concurrentDictionary = new ConcurrentDictionary<string, PropertyInfo>();
    PropertyInfo propertyInfo;
    if (concurrentDictionary.TryGetValue(property, out propertyInfo))
      return propertyInfo;
    PropertyInfo property1 = t.GetProperty(property, (BindingFlags) (48 /*0x30*/ | (instance ? 4 : 8)));
    if (property1 != (PropertyInfo) null)
      concurrentDictionary.TryAdd(property, property1);
    return property1;
  }

  /// <summary>Get a property on an object using a string.</summary>
  /// <param name="obj">Object/Object of type which the property is on</param>
  /// <param name="name">Name of the property</param>
  /// <typeparam name="TProperty">Type of property</typeparam>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  /// <returns>The value of a property on an object/type</returns>
  [PublicAPI]
  public static TProperty GetProperty<TObject, TProperty>(TObject obj, string name)
  {
    PropertyInfo propertyInfo = ReflectionHelper.GetPropertyInfo(typeof (TObject), name);
    if ((object) propertyInfo == null)
      throw new MissingFieldException($"Property {name} does not exist!");
    return ((Func<TObject, TProperty>) ReflectionHelper.GetInstancePropertyGetter<TObject, TProperty>(propertyInfo))(obj);
  }

  /// <summary>Get a static property on an type using a string.</summary>
  /// <param name="name">Name of the property</param>
  /// <typeparam name="TType">Type which static property resides upon</typeparam>
  /// <typeparam name="TProperty">Type of property</typeparam>
  /// <returns>The value of a property on an object/type</returns>
  [PublicAPI]
  public static TProperty GetProperty<TType, TProperty>(string name)
  {
    PropertyInfo propertyInfo = ReflectionHelper.GetPropertyInfo(typeof (TType), name, false);
    return !(propertyInfo == (PropertyInfo) null) ? ((Func<TProperty>) ReflectionHelper.GetStaticPropertyGetter<TProperty>(propertyInfo))() : default (TProperty);
  }

  /// <summary>
  ///     Get a static property on an type using a string. (for static classes)
  /// </summary>
  /// <param name="type">Static Type which static property resides upon</param>
  /// <param name="name">Name of the property</param>
  /// <typeparam name="TProperty">Type of property</typeparam>
  /// <returns>The value of a property on an object/type</returns>
  [PublicAPI]
  public static TProperty GetProperty<TProperty>(System.Type type, string name)
  {
    PropertyInfo propertyInfo = ReflectionHelper.GetPropertyInfo(type, name, false);
    return !(propertyInfo == (PropertyInfo) null) ? ((Func<TProperty>) ReflectionHelper.GetStaticPropertyGetter<TProperty>(propertyInfo))() : default (TProperty);
  }

  /// <summary>Set a property on an object using a string.</summary>
  /// <param name="obj">Object/Object of type which the property is on</param>
  /// <param name="name">Name of the property</param>
  /// <param name="value">Value to set the property to</param>
  /// <typeparam name="TProperty">Type of property</typeparam>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  [PublicAPI]
  public static void SetProperty<TObject, TProperty>(TObject obj, string name, TProperty value)
  {
    PropertyInfo propertyInfo = ReflectionHelper.GetPropertyInfo(typeof (TObject), name);
    if ((object) propertyInfo == null)
      throw new MissingFieldException($"Property {name} does not exist!");
    ((Action<TObject, TProperty>) ReflectionHelper.GetInstancePropertySetter<TObject, TProperty>(propertyInfo))(obj, value);
  }

  /// <summary>Set a static property on an type using a string.</summary>
  /// <param name="name">Name of the property</param>
  /// <param name="value">Value to set the property to</param>
  /// <typeparam name="TType">Type which static property resides upon</typeparam>
  /// <typeparam name="TProperty">Type of property</typeparam>
  [PublicAPI]
  public static void SetProperty<TType, TProperty>(string name, TProperty value)
  {
    PropertyInfo propertyInfo = ReflectionHelper.GetPropertyInfo(typeof (TType), name, false);
    if ((object) propertyInfo == null)
      throw new MissingFieldException($"Property {name} does not exist!");
    ((Action<TProperty>) ReflectionHelper.GetStaticPropertySetter<TProperty>(propertyInfo))(value);
  }

  /// <summary>
  ///     Set a static property on an type using a string. (for static classes)
  /// </summary>
  /// <param name="type">Static Type which static property resides upon</param>
  /// <param name="name">Name of the property</param>
  /// <param name="value">Value to set the property to</param>
  /// <typeparam name="TProperty">Type of property</typeparam>
  [PublicAPI]
  public static void SetProperty<TProperty>(System.Type type, string name, TProperty value)
  {
    PropertyInfo propertyInfo = ReflectionHelper.GetPropertyInfo(type, name, false);
    if ((object) propertyInfo == null)
      throw new MissingFieldException($"Property {name} does not exist!");
    ((Action<TProperty>) ReflectionHelper.GetStaticPropertySetter<TProperty>(propertyInfo))(value);
  }

  private static Delegate GetInstancePropertyGetter<TType, TProperty>(PropertyInfo pi)
  {
    Delegate instancePropertyGetter1;
    if (ReflectionHelper.PropertyGetters.TryGetValue(pi, out instancePropertyGetter1))
      return instancePropertyGetter1;
    if (!pi.CanRead)
      throw new ArgumentException("Property doesn't have Get method", nameof (pi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"PropertyAccess{pi.DeclaringType?.Name}{pi.Name}", typeof (TProperty), new System.Type[1]
    {
      typeof (TType)
    });
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Call, pi.GetMethod);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate instancePropertyGetter2 = methodDefinition.Generate().CreateDelegate(typeof (Func<TType, TProperty>));
    ReflectionHelper.PropertyGetters[pi] = instancePropertyGetter2;
    return instancePropertyGetter2;
  }

  private static Delegate GetStaticPropertyGetter<TProperty>(PropertyInfo pi)
  {
    Delegate staticPropertyGetter1;
    if (ReflectionHelper.PropertyGetters.TryGetValue(pi, out staticPropertyGetter1))
      return staticPropertyGetter1;
    if (!pi.CanRead)
      throw new ArgumentException("Property doesn't have Get method", nameof (pi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"PropertyAccess{pi.DeclaringType?.Name}{pi.Name}", typeof (TProperty), System.Type.EmptyTypes);
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Call, pi.GetMethod);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate staticPropertyGetter2 = methodDefinition.Generate().CreateDelegate(typeof (Func<TProperty>));
    ReflectionHelper.PropertyGetters[pi] = staticPropertyGetter2;
    return staticPropertyGetter2;
  }

  private static Delegate GetInstancePropertySetter<TType, TProperty>(PropertyInfo pi)
  {
    Delegate instancePropertySetter1;
    if (ReflectionHelper.PropertySetters.TryGetValue(pi, out instancePropertySetter1))
      return instancePropertySetter1;
    if (!pi.CanWrite)
      throw new ArgumentException("Property doesn't have a Set method", nameof (pi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"PropertySet{pi.DeclaringType?.Name}{pi.Name}", typeof (void), new System.Type[2]
    {
      typeof (TType),
      typeof (TProperty)
    });
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Ldarg_1);
    ilGenerator.Emit(OpCodes.Call, pi.SetMethod);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate instancePropertySetter2 = methodDefinition.Generate().CreateDelegate(typeof (Action<TType, TProperty>));
    ReflectionHelper.PropertySetters[pi] = instancePropertySetter2;
    return instancePropertySetter2;
  }

  private static Delegate GetStaticPropertySetter<TProperty>(PropertyInfo pi)
  {
    Delegate staticPropertySetter1;
    if (ReflectionHelper.PropertySetters.TryGetValue(pi, out staticPropertySetter1))
      return staticPropertySetter1;
    if (!pi.CanWrite)
      throw new ArgumentException("Property doesn't have a Set method", nameof (pi));
    DynamicMethodDefinition methodDefinition = new DynamicMethodDefinition($"PropertySet{pi.DeclaringType?.Name}{pi.Name}", typeof (void), new System.Type[1]
    {
      typeof (TProperty)
    });
    ILGenerator ilGenerator = methodDefinition.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Call, pi.SetMethod);
    ilGenerator.Emit(OpCodes.Ret);
    Delegate staticPropertySetter2 = methodDefinition.Generate().CreateDelegate(typeof (Action<TProperty>));
    ReflectionHelper.PropertySetters[pi] = staticPropertySetter2;
    return staticPropertySetter2;
  }

  /// <summary>Gets a method on a type</summary>
  /// <param name="t">Type</param>
  /// <param name="method">Method name</param>
  /// <param name="instance"></param>
  /// <returns>MethodInfo for method or null if method does not exist.</returns>
  [PublicAPI]
  public static MethodInfo GetMethodInfo(System.Type t, string method, bool instance = true)
  {
    ConcurrentDictionary<string, MethodInfo> concurrentDictionary;
    if (!ReflectionHelper.Methods.TryGetValue(t, out concurrentDictionary))
      ReflectionHelper.Methods[t] = concurrentDictionary = new ConcurrentDictionary<string, MethodInfo>();
    MethodInfo methodInfo;
    if (concurrentDictionary.TryGetValue(method, out methodInfo))
      return methodInfo;
    MethodInfo method1 = t.GetMethod(method, (BindingFlags) (48 /*0x30*/ | (instance ? 4 : 8)));
    if (method1 != (MethodInfo) null)
      concurrentDictionary.TryAdd(method, method1);
    return method1;
  }

  private static FastReflectionDelegate GetFastReflectionDelegate(MethodInfo mi)
  {
    FastReflectionDelegate reflectionDelegate;
    if (ReflectionHelper.MethodsDelegates.TryGetValue(mi, out reflectionDelegate))
      return reflectionDelegate;
    FastReflectionDelegate fastDelegate = mi.GetFastDelegate();
    ReflectionHelper.MethodsDelegates[mi] = fastDelegate;
    return fastDelegate;
  }

  /// <summary>Call an instance method with a return type</summary>
  /// <param name="obj">Object of type which the method is on</param>
  /// <param name="name">Name of the method</param>
  /// <param name="param">The paramters that need to be passed into the method.</param>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  /// <typeparam name="TReturn">The return type of the method</typeparam>
  /// <returns>The specified return type</returns>
  [PublicAPI]
  public static TReturn CallMethod<TObject, TReturn>(
    TObject obj,
    string name,
    params object[] param)
  {
    MethodInfo methodInfo = ReflectionHelper.GetMethodInfo(typeof (TObject), name);
    if ((object) methodInfo == null)
      throw new MissingFieldException($"Method {name} does not exist!");
    return (TReturn) ReflectionHelper.GetFastReflectionDelegate(methodInfo)((object) obj, param.Length == 0 ? (object[]) null : param);
  }

  /// <summary>Call an instance method without a return type</summary>
  /// <param name="obj">Object of type which the method is on</param>
  /// <param name="name">Name of the method</param>
  /// <param name="param">The paramters that need to be passed into the method.</param>
  /// <typeparam name="TObject">Type of object being passed in</typeparam>
  /// <returns>None</returns>
  [PublicAPI]
  public static void CallMethod<TObject>(TObject obj, string name, params object[] param)
  {
    MethodInfo methodInfo = ReflectionHelper.GetMethodInfo(typeof (TObject), name);
    if ((object) methodInfo == null)
      throw new MissingFieldException($"Method {name} does not exist!");
    object obj1 = ReflectionHelper.GetFastReflectionDelegate(methodInfo)((object) obj, param.Length == 0 ? (object[]) null : param);
  }

  /// <summary>Call a static method with a return type</summary>
  /// <param name="name">Name of the method</param>
  /// <param name="param">The paramters that need to be passed into the method.</param>
  /// <typeparam name="TType">The Type which static method resides upon</typeparam>
  /// <typeparam name="TReturn">The return type of the method</typeparam>
  /// <returns>The specified return type</returns>
  [PublicAPI]
  public static TReturn CallMethod<TType, TReturn>(string name, params object[] param)
  {
    return ReflectionHelper.CallMethod<TReturn>(typeof (TType), name, param);
  }

  /// <summary>Call a static method without a return type</summary>
  /// <param name="name">Name of the method</param>
  /// <param name="param">The paramters that need to be passed into the method.</param>
  /// <typeparam name="TType">The Type which static method resides upon</typeparam>
  /// <returns>None</returns>
  [PublicAPI]
  public static void CallMethod<TType>(string name, params object[] param)
  {
    ReflectionHelper.CallMethod(typeof (TType), name, param);
  }

  /// <summary>
  ///     Call a static method with a return type (for static classes)
  /// </summary>
  /// <param name="type">Static Type which static method resides upon</param>
  /// <param name="name">Name of the method</param>
  /// <param name="param">The paramters that need to be passed into the method.</param>
  /// <typeparam name="TReturn">The return type of the method</typeparam>
  /// <returns>The specified return type</returns>
  [PublicAPI]
  public static TReturn CallMethod<TReturn>(System.Type type, string name, params object[] param)
  {
    MethodInfo methodInfo = ReflectionHelper.GetMethodInfo(type, name, false);
    if ((object) methodInfo == null)
      throw new MissingFieldException($"Method {name} does not exist!");
    return (TReturn) ReflectionHelper.GetFastReflectionDelegate(methodInfo)((object) null, param.Length == 0 ? (object[]) null : param);
  }

  /// <summary>
  ///     Call a static method without a return type (for static classes)
  /// </summary>
  /// <param name="type">Static Type which static method resides upon</param>
  /// <param name="name">Name of the method</param>
  /// <param name="param">The paramters that need to be passed into the method.</param>
  /// <returns>None</returns>
  [PublicAPI]
  public static void CallMethod(System.Type type, string name, params object[] param)
  {
    MethodInfo methodInfo = ReflectionHelper.GetMethodInfo(type, name, false);
    if ((object) methodInfo == null)
      throw new MissingFieldException($"Method {name} does not exist!");
    object obj = ReflectionHelper.GetFastReflectionDelegate(methodInfo)((object) null, param.Length == 0 ? (object[]) null : param);
  }
}
