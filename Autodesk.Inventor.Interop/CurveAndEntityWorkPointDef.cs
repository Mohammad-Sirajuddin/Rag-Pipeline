// Decompiled with JetBrains decompiler
// Type: Inventor.CurveAndEntityWorkPointDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The CurveAndEntityWorkPointDefinition object that allows you to get and set the information that specifies a work point defined by a curve and another entity.</summary>
[Guid("FFFA6714-4FA1-4191-B746-8F0493DF7C06")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface CurveAndEntityWorkPointDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent WorkPoint object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkPoint Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns all of the data defining a work point defined by the intersection of a curve and an entity.</summary>
  /// <param name="CurveEntity">
  ///     <summary>Output object that returns the curve used in defining a work point at the intersection of a curve and entity. This object can be an or any 2d or 3d sketch object.</summary>
  /// </param>
  /// <param name="Entity">
  ///     <summary>Output object that returns the or WorkPlane object used in defining a work at the intersection of a curve and entity.</summary>
  /// </param>
  /// <returns />
  [DispId(83952129)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object CurveEntity, [MarshalAs(UnmanagedType.IDispatch)] out object Entity);

  /// <summary>Property that returns the curve of a curve and entity defined work point. . This object can be an Edge or any 2d or 3d sketch object.</summary>
  [DispId(83952131)]
  object CurveEntity { [DispId(83952131), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the Face or WorkPlane object used in defining a work at the intersection of a curve and entity.</summary>
  [DispId(83952132)]
  object Entity { [DispId(83952132), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
