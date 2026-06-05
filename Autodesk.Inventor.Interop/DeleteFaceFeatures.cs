// Decompiled with JetBrains decompiler
// Type: Inventor.DeleteFaceFeatures
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The DeleteFaceFeatures object represents a collection of objects on a part.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("91BDBCAB-AC12-4216-ACE4-4F561D7DD4BD")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DeleteFaceFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  DeleteFaceFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a new DeleteFaceFeature. The new created DeleteFaceFeature is returned.</summary>
  /// <param name="FacesToDelete">
  ///     <summary>Input object that defines the faces to be deleted. This can either be a FaceCollection or a FaceShell object. If a FaceShell is specified, and it defines a void, this method deletes the void and restores mass to the model. If the FaceShell does not define a void, it results in the deletion of all the faces of the lump that this FaceShell belongs to.</summary>
  /// </param>
  /// <param name="Heal">
  ///     <summary>Optional input Boolean that specifies whether or not to attempt to heal gaps by extending adjacent faces until they intersect. If specified, this input is used only if a collection of faces is provided in the Faces argument. The default value is False indicating that the faces will not be healed.</summary>
  /// </param>
  /// <returns />
  [DispId(83953409)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  DeleteFaceFeature Add([MarshalAs(UnmanagedType.IDispatch), In] object FacesToDelete, [In] bool Heal = false);
}
