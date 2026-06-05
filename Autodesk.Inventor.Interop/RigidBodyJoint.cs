// Decompiled with JetBrains decompiler
// Type: Inventor.RigidBodyJoint
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>RigidBodyJoint Object.</summary>
[Guid("1C0E39F2-15F3-41EA-94C1-62AD59AD25D9")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RigidBodyJoint
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  RigidBodyJoints Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns a collection containing the original assembly constraints that were used to derived this particular joint.</summary>
  [DispId(100698625)]
  AssemblyConstraintsEnumerator Constraints { [DispId(100698625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns a collection containing the original assembly joints that were used to derived this particular joint.</summary>
  [DispId(100698630)]
  AssemblyJointsEnumerator Joints { [DispId(100698630), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that returns the information associated with this joint.</summary>
  /// <param name="GeometryOne">
  ///     <summary>Output geometry object that helps to define the joint.</summary>
  /// </param>
  /// <param name="GeometryTwo">
  ///     <summary>Output geometry object that helps to define the joint.</summary>
  /// </param>
  /// <param name="AdditionalInfo">
  ///                 <summary>Output NameValueMap that contains additional information about the joint. This is used for some joints where the geometry information is not enough to completely define the joint. For most joint types the NameValueMap that is passed back will be empty. Below are the cases where additional information is passed back through this argument.
  /// * For distance constraints the name 'Distance' is passed back with a corresponding Double value that specifies the distance. * For gear constraints the name 'Ratio' is passed back with a corresponding Double value specifying the gear ration. Also the name 'GearType' is passed back with a corresponding String indicating the type of gear; 'Rotational' or 'RackAndPinion'.</summary>
  ///             </param>
  /// <returns />
  [DispId(100698626)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetJointData(
    [MarshalAs(UnmanagedType.IDispatch)] out object GeometryOne,
    [MarshalAs(UnmanagedType.IDispatch)] out object GeometryTwo,
    [MarshalAs(UnmanagedType.Interface)] out NameValueMap AdditionalInfo);

  /// <summary>Property that returns the type of joint.</summary>
  [DispId(100698627)]
  RigidBodyJointTypeEnum JointType { [DispId(100698627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the first of the two groups this joint is between.</summary>
  [DispId(100698628)]
  RigidBodyGroup GroupOne { [DispId(100698628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the second of the two groups this joint is between.</summary>
  [DispId(100698629)]
  RigidBodyGroup GroupTwo { [DispId(100698629), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
