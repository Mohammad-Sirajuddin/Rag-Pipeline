// Decompiled with JetBrains decompiler
// Type: Inventor.FlatBendResult
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The FlatBendResult object represents a single bend instance in the flat. A bend instance can result from a feature placed either in the folded model or in the flat pattern. A bend feature may define multiple bends, and every one of the resulting bend instances is represented by a FlatBendResult object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("F7EC4513-DB91-4D3D-ABB6-699D301F4387")]
[ComImport]
public interface FlatBendResult
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent FlatPattern object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  FlatPattern Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a string that uniquely identifies a bend instance within the flat pattern.</summary>
  [DispId(151005953)]
  string InternalName { [DispId(151005953), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the edge in the flat pattern that belongs to the bend result.</summary>
  [DispId(151005954)]
  Edge Edge { [DispId(151005954), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns whether the direction of the bend is up or down.</summary>
  [DispId(151005956)]
  bool IsDirectionUp { [DispId(151005956), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the angle of the bend.</summary>
  [DispId(151005957)]
  double Angle { [DispId(151005957), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the inner radius of the bend.</summary>
  [DispId(151005958)]
  double InnerRadius { [DispId(151005958), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns whether this bend result is on the bottom face of the flat pattern. Every bend has two coresponding bend results on the flat pattern one on the top face and one on the bottom face.</summary>
  [DispId(151005959)]
  bool IsOnBottomFace { [DispId(151005959), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-only property that returns the K-Factor value associated with this bend.</summary>
  [DispId(151005960)]
  double kFactor { [DispId(151005960), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the Bend object associated with this bend result.</summary>
  [DispId(151005961)]
  Bend Bend { [DispId(151005961), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the bend order for this bend result.</summary>
  /// <param name="BenderOrder">
  ///     <summary>Output Long that defines the order of this bend.</summary>
  /// </param>
  /// <param name="BendOrderSourceType">
  ///                 <summary>Output BendOrderSourceTypeEnum value that defines how the bend order value has been defined. Valid values and their meaning is described below.
  /// kDefaultBendOrder - The original bend order as determined by Inventor.
  /// kOverrideBendOrder - The bend order has been assigned by the end-user and has overridden the default value.
  /// kDuplicateOverrideBendOrder - The bend order has been assigned by the end-user and has overridden the default value. It is also has a duplicate value as another bend.</summary>
  ///             </param>
  /// <returns />
  [DispId(151005962)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetBendOrder(out int BenderOrder, out BendOrderSourceTypeEnum BendOrderSourceType);

  /// <summary>Method that sets the bend order for this bend result. This will define a bend order override for this bend result.</summary>
  /// <param name="BenderOrder">
  ///     <summary>Input Long that defines the order of this bend.</summary>
  /// </param>
  /// <param name="AllowDuplicate">
  ///     <summary>Input Boolean that indicates if duplicate bend order values are allowed. If True and the specified bend order value already exists on another bend result, the same bend order will be assigned to this bend result and both bend results will be defined to have an duplicate override bend order. If False and the value specified already exists then the bend values on the other bend results will modified to make room for this value.</summary>
  /// </param>
  /// <returns />
  [DispId(151005963)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetBendOrder([In] int BenderOrder, [In] bool AllowDuplicate);
}
