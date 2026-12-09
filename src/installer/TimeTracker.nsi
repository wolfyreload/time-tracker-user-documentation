; Per-user Windows installer for Time Tracker. Built on Linux by .mise/scripts/publish.sh:
;   makensis -DVERSION=1.9.3-1-gabc -DNUMVERSION=1.9.3.0 -DSRCDIR=... -DICON=... -DOUTFILE=... TimeTracker.nsi

!macro RequireDefine NAME
  !ifndef ${NAME}
    !error "Pass -D${NAME}=... to makensis"
  !endif
!macroend
!insertmacro RequireDefine VERSION
!insertmacro RequireDefine NUMVERSION
!insertmacro RequireDefine SRCDIR
!insertmacro RequireDefine ICON
!insertmacro RequireDefine OUTFILE

!define APPNAME "Time Tracker"
!define APPEXE "TimeTrackerService.exe"
!define PUBLISHER "wolfyreload"
!define HELPURL "https://wolfyreload.github.io/time-tracker-user-documentation/"
!define REGKEY "Software\TimeTracker"
!define UNINSTKEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\TimeTracker"

Unicode true
ManifestDPIAware true
SetCompressor /SOLID lzma
RequestExecutionLevel user

Name "${APPNAME}"
OutFile "${OUTFILE}"
InstallDir "$LOCALAPPDATA\Programs\TimeTracker"
InstallDirRegKey HKCU "${REGKEY}" "InstallDir"
BrandingText "${APPNAME} ${VERSION}"

VIProductVersion "${NUMVERSION}"
VIAddVersionKey "ProductName" "${APPNAME}"
VIAddVersionKey "ProductVersion" "${VERSION}"
VIAddVersionKey "FileVersion" "${NUMVERSION}"
VIAddVersionKey "FileDescription" "${APPNAME} Setup"
VIAddVersionKey "CompanyName" "${PUBLISHER}"
VIAddVersionKey "LegalCopyright" "${PUBLISHER}"

!include "MUI2.nsh"
!include "FileFunc.nsh"

!define MUI_ICON "${ICON}"
!define MUI_UNICON "${ICON}"
!define MUI_ABORTWARNING
!define MUI_COMPONENTSPAGE_NODESC
!define MUI_UNCOMPONENTSPAGE_NODESC

!define MUI_FINISHPAGE_RUN "$INSTDIR\App\${APPEXE}"
!define MUI_FINISHPAGE_RUN_PARAMETERS "--UpdateAutoStartShortcut"
!define MUI_FINISHPAGE_RUN_TEXT "Launch ${APPNAME}"
!define MUI_FINISHPAGE_LINK "Read the ${APPNAME} documentation"
!define MUI_FINISHPAGE_LINK_LOCATION "${HELPURL}"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_COMPONENTS
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "English"

!macro StopTimeTracker
  nsExec::Exec 'taskkill /im "${APPEXE}" /F'
  Pop $0
  ; Give Windows a moment to release file handles held by the killed process
  Sleep 1000
!macroend

Section "${APPNAME}" SecApp
  SectionIn RO

  !insertmacro StopTimeTracker

  ; Remove the previous version's files so stale assemblies don't linger after an upgrade
  RMDir /r "$INSTDIR\App"

  SetOutPath "$INSTDIR"
  File /r "${SRCDIR}/App"
  File "${SRCDIR}/TimeTrackerService.bat"
  File "${SRCDIR}/README.txt"
  File "/oname=TimeTracker.ico" "${ICON}"

  WriteUninstaller "$INSTDIR\uninstall.exe"

  SetOutPath "$INSTDIR\App"
  CreateShortCut "$SMPROGRAMS\${APPNAME}.lnk" "$INSTDIR\App\${APPEXE}" "--UpdateAutoStartShortcut" "$INSTDIR\TimeTracker.ico"

  WriteRegStr HKCU "${REGKEY}" "InstallDir" "$INSTDIR"

  WriteRegStr HKCU "${UNINSTKEY}" "DisplayName" "${APPNAME}"
  WriteRegStr HKCU "${UNINSTKEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${UNINSTKEY}" "Publisher" "${PUBLISHER}"
  WriteRegStr HKCU "${UNINSTKEY}" "DisplayIcon" "$INSTDIR\TimeTracker.ico"
  WriteRegStr HKCU "${UNINSTKEY}" "HelpLink" "${HELPURL}"
  WriteRegStr HKCU "${UNINSTKEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${UNINSTKEY}" "UninstallString" '"$INSTDIR\uninstall.exe"'
  WriteRegStr HKCU "${UNINSTKEY}" "QuietUninstallString" '"$INSTDIR\uninstall.exe" /S'
  WriteRegDWORD HKCU "${UNINSTKEY}" "NoModify" 1
  WriteRegDWORD HKCU "${UNINSTKEY}" "NoRepair" 1

  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  IntFmt $0 "0x%08X" $0
  WriteRegDWORD HKCU "${UNINSTKEY}" "EstimatedSize" "$0"
SectionEnd

Section "Desktop shortcut" SecDesktop
  SetOutPath "$INSTDIR\App"
  CreateShortCut "$DESKTOP\${APPNAME}.lnk" "$INSTDIR\App\${APPEXE}" "--UpdateAutoStartShortcut" "$INSTDIR\TimeTracker.ico"
SectionEnd

Section "un.${APPNAME}" UnSecApp
  SectionIn RO

  !insertmacro StopTimeTracker

  Delete "$SMPROGRAMS\${APPNAME}.lnk"
  Delete "$DESKTOP\${APPNAME}.lnk"
  Delete "$SMSTARTUP\TimeTrackerService.lnk"

  ; Only remove files we installed, in case the user picked a shared folder as the install directory
  RMDir /r "$INSTDIR\App"
  Delete "$INSTDIR\TimeTrackerService.bat"
  Delete "$INSTDIR\README.txt"
  Delete "$INSTDIR\TimeTracker.ico"
  Delete "$INSTDIR\uninstall.exe"
  RMDir "$INSTDIR"

  DeleteRegKey HKCU "${UNINSTKEY}"
  DeleteRegKey HKCU "${REGKEY}"
SectionEnd

Section /o "un.Delete my tracked time, settings and screenshots" UnSecData
  RMDir /r "$LOCALAPPDATA\TimeTracker"
SectionEnd
