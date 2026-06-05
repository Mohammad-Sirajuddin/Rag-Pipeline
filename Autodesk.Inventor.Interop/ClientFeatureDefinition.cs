// Decompiled with JetBrains decompiler
// Type: Inventor.ClientFeatureDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The ClientFeatureDefinition object is used to define and query all the inputs of a ClientFeature.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("0A1F6F03-BA19-49CD-8376-93A85FB08A2A")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ClientFeatureDefinition
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent ClientFeature object. The property returns Nothing in the forward create scenario (i.e. when the object is created using ClientFeatures.CreateDefinition method).</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  ClientFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the ClientFeatureElements collection object that defines the Inventor objects composited by this feature.</summary>
  [DispId(83988993)]
  ClientFeatureElements ClientFeatureElements { [DispId(83988993), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that defines the naming of the client feature in the browser. This property returns a non-localized string supplied during the creation.</summary>
  [DispId(83988994)]
  string FeatureType { [DispId(83988994), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the ClientGraphicsCollection object. These graphics are persisted with the document.</summary>
  [DispId(83988995)]
  ClientGraphicsCollection ClientGraphicsCollection { [DispId(83988995), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the objects that are inputs to the client feature.</summary>
  [DispId(83988996)]
  ObjectCollection FeatureInputs { [DispId(83988996), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(83988996), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  [DispId(83988997)]
  bool IsCustomSolved { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(83988997), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83988997), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that adds an upstream Inventor object as a dependency of the client feature.</summary>
  /// <param name="Dependency">
  ///     <summary>Input Object that specifies the dependency. This can be any of the following: Parameter, PartFeature, Sketch, Sketch3D, WorkPlane, WorkPoint, WorkAxis, DerivedPartComponent and DerivedAssemblyComponent. If a Parameter is input, the parameter is deleted when the client feature is deleted (unless the parameter has dependents other than the client feature).</summary>
  /// </param>
  /// <returns />
  [DispId(83988998)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddDependency([MarshalAs(UnmanagedType.IDispatch), In] object Dependency);

  /// <summary>Method that removes a dependency of the client feature.</summary>
  /// <param name="Dependency">
  ///     <summary>Input Object that specifies the dependency. This can be any of the following: Parameter, PartFeature, Sketch, Sketch3D, WorkPlane, WorkPoint, WorkAxis, DerivedPartComponent and DerivedAssemblyComponent.</summary>
  /// </param>
  /// <returns />
  [DispId(83988999)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveDependency([MarshalAs(UnmanagedType.IDispatch), In] object Dependency);

  /// <summary>Read-write property that gets and sets whether client graphics owned by this feature should be pre-highlighted, highlighted or selected with the client feature.</summary>
  [DispId(83989000)]
  bool HighlightClientGraphicsWithFeature { [DispId(83989000), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83989000), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-only property that returns the GraphicsDataSetsCollection object.</summary>
  [DispId(83989001)]
  GraphicsDataSetsCollection GraphicsDataSetsCollection { [DispId(83989001), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
