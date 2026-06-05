// Decompiled with JetBrains decompiler
// Type: Inventor.DriveConstraintSettingsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComSourceInterfaces("Inventor.DriveConstraintSettingsSink\0\0")]
[ClassInterface(ClassInterfaceType.None)]
[Guid("88B090C2-BD7E-47CC-89D3-AA683A3E0297")]
[ComImport]
public class DriveConstraintSettingsClass : 
  DriveConstraintSettingsObject,
  DriveConstraintSettings,
  DriveConstraintSettingsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern DriveConstraintSettingsClass();

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(100700161 /*0x06009001*/)]
  public virtual extern bool CollisionDetection { [DispId(100700161 /*0x06009001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700161 /*0x06009001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100700162 /*0x06009002*/)]
  public virtual extern bool DriveAdaptivity { [DispId(100700162 /*0x06009002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700162 /*0x06009002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100700163 /*0x06009003*/)]
  public virtual extern string EndValue { [DispId(100700163 /*0x06009003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100700163 /*0x06009003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(100700164 /*0x06009004*/)]
  public virtual extern int FrameRate { [DispId(100700164 /*0x06009004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700164 /*0x06009004*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern AssemblyConstraint Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(100700165 /*0x06009005*/)]
  public virtual extern double PauseDelay { [DispId(100700165 /*0x06009005*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700165 /*0x06009005*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100700166 /*0x06009006*/)]
  public virtual extern int RepetitionCount { [DispId(100700166 /*0x06009006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700166 /*0x06009006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100700167 /*0x06009007*/)]
  public virtual extern bool RepetitionStartEndStart { [DispId(100700167 /*0x06009007*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(100700167 /*0x06009007*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  [DispId(100700168 /*0x06009008*/)]
  public virtual extern string StartValue { [DispId(100700168 /*0x06009008*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(100700168 /*0x06009008*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(2130706435 /*0x7F000003*/)]
  public virtual extern ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(100700169 /*0x06009009*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GetIncrement(
    out ConstraintIncrementTypeEnum IncrementType,
    [MarshalAs(UnmanagedType.BStr)] out string Increment);

  [DispId(100700170 /*0x0600900A*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GoToStart();

  [DispId(100700171 /*0x0600900B*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void GoToEnd();

  [DispId(100700172 /*0x0600900C*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void PlayForward();

  [DispId(100700173 /*0x0600900D*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void PlayReverse();

  [DispId(100700174 /*0x0600900E*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void SetIncrement(
    [In] ConstraintIncrementTypeEnum IncrementType,
    [MarshalAs(UnmanagedType.BStr), In] string Increment);

  [DispId(100700175 /*0x0600900F*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void StartAVIRecording(
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName,
    [MarshalAs(UnmanagedType.BStr), In] string Compressor = "",
    [In] int CompressionQuality = 75,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MoreOptions);

  [DispId(100700176 /*0x06009010*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void StartWMVRecording(
    [MarshalAs(UnmanagedType.BStr), In] string FullFileName,
    [In] int NetworkBandwidth = 250,
    [In] int ImageWidth = 176 /*0xB0*/,
    [In] int ImageHeight = 144 /*0x90*/,
    [In] bool AddMarkers = false,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MoreOptions);

  [DispId(100700177)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void StepForward();

  [DispId(100700178)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void StepReverse();

  [DispId(100700180)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void StopRecording();

  [DispId(100700181)]
  public virtual extern bool IsInitialized { [DispId(100700181), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnCollision(
    [In] DriveConstraintSettingsSink_OnCollisionEventHandler obj0);

  public virtual extern event DriveConstraintSettingsSink_OnCollisionEventHandler OnCollision;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnCollision(
    [In] DriveConstraintSettingsSink_OnCollisionEventHandler obj0);
}
