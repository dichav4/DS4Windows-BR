using DS4Windows;
using DS4Windows.InputDevices;
using DS4WinWPF.Translations;

namespace DS4WinWPF.DS4Forms.ViewModels
{
    internal enum ControllerMicrophoneUiStatus
    {
        Ready,
        OfflineConfiguration,
        UsbLegacyRoute,
        RequiresCompatibleController,
        RequiresBluetooth,
        RequiresPlayStationOutput,
        OutputStarting,
    }

    internal readonly struct ControllerMicrophoneUiState
    {
        internal ControllerMicrophoneUiState(ControllerMicrophoneUiStatus status,
            bool canEnable, string message)
        {
            Status = status;
            CanEnable = canEnable;
            Message = message ?? string.Empty;
        }

        internal ControllerMicrophoneUiStatus Status { get; }
        internal bool CanEnable { get; }
        internal string Message { get; }
        internal bool ShowMessage => !string.IsNullOrEmpty(Message);
        internal bool CanChange(bool currentlyEnabled) =>
            CanEnable || currentlyEnabled;
        internal bool CanAdjustLevel(bool currentlyEnabled) =>
            CanEnable && currentlyEnabled;
    }

    /// <summary>
    /// Keeps physical-controller presentation decisions in one place. Profile
    /// settings remain stored for every controller, while the frontend only
    /// advertises hardware features that the selected physical pad can use.
    /// </summary>
    internal sealed class ControllerUiCapabilities
    {
        private ControllerUiCapabilities(InputDeviceType? deviceType,
            string controllerName, string imageResourceName,
            bool isPlayStationController, bool showControllerAudioSettings,
            bool showDualSenseHardwareControls, string feedbackLabel,
            string audioHeader, string audioDescription,
            string microphoneToggleLabel,
            string microphoneDescription)
        {
            DeviceType = deviceType;
            ControllerName = controllerName;
            ImageResourceName = imageResourceName;
            IsPlayStationController = isPlayStationController;
            ShowControllerAudioSettings = showControllerAudioSettings;
            ShowDualSenseHardwareControls = showDualSenseHardwareControls;
            FeedbackLabel = feedbackLabel;
            AudioHeader = audioHeader;
            AudioDescription = audioDescription;
            MicrophoneToggleLabel = microphoneToggleLabel;
            MicrophoneDescription = microphoneDescription;
        }

        internal InputDeviceType? DeviceType { get; }
        internal string ControllerName { get; }
        internal string ImageResourceName { get; }
        internal bool HasControllerArtwork => ImageResourceName != null;
        internal bool IsPlayStationController { get; }
        internal bool IsDualShock4 => DeviceType == InputDeviceType.DS4;
        internal bool IsDualSense => DeviceType == InputDeviceType.DualSense;
        internal bool IsSwitch2 => DeviceType is
                InputDeviceType.Switch2Pro or
                InputDeviceType.Switch2JoyConLeft or
                InputDeviceType.Switch2JoyConRight or
                InputDeviceType.Switch2JoyConJoined;
        internal ConnectionType? ConnectionType { get; private set; }
        internal int? VendorId { get; private set; }
        internal int? ProductId { get; private set; }
        internal bool PhysicalIdentityKnown { get; private set; }
        internal bool ShowControllerAudioSettings { get; }
        internal bool ShowDualSenseHardwareControls { get; }
        internal bool ShowPlayStationControllerSettings =>
            ShowControllerAudioSettings || ShowDualSenseHardwareControls;
        internal bool ShowSwitch2Controls => DeviceType == null || IsSwitch2 ||
            DeviceType == InputDeviceType.SwitchPro && ProductId == 0x2069;
        internal bool ShowSwitch2StandaloneJoyConControls =>
            DeviceType == null || DeviceType is
                InputDeviceType.Switch2JoyConLeft or
                InputDeviceType.Switch2JoyConRight;
        internal bool ShowSwitch2JoyConControls => DeviceType == null ||
            DeviceType is InputDeviceType.Switch2JoyConLeft or
                InputDeviceType.Switch2JoyConRight or InputDeviceType.Switch2JoyConJoined;
        // Help for Windows' native USB audio, not an opt-in to Sony's audio
        // transport. Show it on Bluetooth too so users know to connect USB.
        internal bool ShowSwitch2UsbHeadsetHelp => DeviceType == null ||
            DeviceType == InputDeviceType.Switch2Pro ||
            DeviceType == InputDeviceType.SwitchPro &&
                VendorId == 0x057E && ProductId == 0x2069;
        // With no physical controller selected, keep the complete profile
        // surface available so offline profile editing never loses features.
        internal bool SupportsAdaptiveTriggers => DeviceType == null || IsDualSense;
        internal bool SupportsAdvancedHaptics => DeviceType == null || IsDualSense;
        internal bool SupportsMuteButton => DeviceType == null || IsDualSense;
        internal string FeedbackLabel { get; }
        internal string AudioHeader { get; }
        internal string AudioDescription { get; }
        internal string MicrophoneToggleLabel { get; }
        internal string MicrophoneDescription { get; }

        internal bool IsGenuineSonyController => PhysicalIdentityKnown &&
            ControllerAudioCapabilityPolicy.IsSupportedSonyController(
                DeviceType, VendorId, ProductId);

        internal bool SupportsControllerAudio
        {
            get
            {
                if (!PhysicalIdentityKnown)
                {
                    return DeviceType == InputDeviceType.DS4 || IsDualSense;
                }

                return ControllerAudioCapabilityPolicy.SupportsControllerAudio(
                    DeviceType, ConnectionType, VendorId, ProductId);
            }
        }

        internal bool ShowUsbDualSenseSpeakerSelector => IsDualSense &&
            PhysicalIdentityKnown && IsGenuineSonyController &&
            ConnectionType == DS4Windows.ConnectionType.USB;

        internal bool ShowLegacyMicrophoneRouting => DeviceType == null ||
            IsDualSense && PhysicalIdentityKnown && IsGenuineSonyController &&
            ConnectionType == DS4Windows.ConnectionType.USB;

        internal ControllerMicrophoneUiState GetMicrophoneUiState(
            OutContType outputType, bool activeStreamSupportsMicrophone,
            bool requireActiveStream)
        {
            if (DeviceType == null || !PhysicalIdentityKnown)
            {
                return new ControllerMicrophoneUiState(
                    ControllerMicrophoneUiStatus.OfflineConfiguration,
                    canEnable: true,
                    Tr.S("UI.MicOfflineConfig_0b48", "These settings will activate when the profile is used with a compatible PlayStation controller."));
            }

            if (!IsGenuineSonyController ||
                (!IsDualShock4 && !IsDualSense))
            {
                return new ControllerMicrophoneUiState(
                    ControllerMicrophoneUiStatus.RequiresCompatibleController,
                    canEnable: false,
                    Tr.S("UI.MicNeedsGenuine_f466", "Controller microphone routing requires a genuine Sony DualShock 4 or DualSense."));
            }

            if (IsDualSense &&
                ConnectionType == DS4Windows.ConnectionType.USB)
            {
                return new ControllerMicrophoneUiState(
                    ControllerMicrophoneUiStatus.UsbLegacyRoute,
                    canEnable: true,
                    Tr.S("UI.MicUsbDualSense_d997", "USB DualSense microphone routing uses the capture and virtual-output endpoints in Advanced audio."));
            }

            if (ConnectionType != DS4Windows.ConnectionType.BT)
            {
                return new ControllerMicrophoneUiState(
                    ControllerMicrophoneUiStatus.RequiresBluetooth,
                    canEnable: false,
                    Tr.S("UI.MicNeedsBluetooth_eb62", "Direct controller microphone input requires a Bluetooth DualShock 4 or DualSense."));
            }

            if (!ControllerMicrophoneRoutePolicy
                .SupportsVirtualMicrophoneOutput(outputType))
            {
                return new ControllerMicrophoneUiState(
                    ControllerMicrophoneUiStatus.RequiresPlayStationOutput,
                    canEnable: false,
                    Tr.S("UI.MicNeedsViiper_4c70", "A VIIPER PlayStation audio interface is required to expose the controller microphone."));
            }

            if (requireActiveStream && !activeStreamSupportsMicrophone)
            {
                return new ControllerMicrophoneUiState(
                    ControllerMicrophoneUiStatus.OutputStarting,
                    canEnable: false,
                    Tr.S("UI.MicViiperStarting_31f7", "The VIIPER microphone interface is starting. This control will become available automatically."));
            }

            return new ControllerMicrophoneUiState(
                ControllerMicrophoneUiStatus.Ready, canEnable: true,
                string.Empty);
        }

        internal bool IsMappingControlAvailable(DS4Controls control,
            bool isDualSenseEdge)
        {
            if (IsSwitch2SourceControl(control))
            {
                // Offline profiles retain the complete mapping surface. Live
                // runtimes expose only controls that their exact physical
                // model/side can produce; this never filters virtual targets.
                return IsSwitch2SourceControlAvailable(control);
            }

            if (DeviceType == null)
            {
                return true;
            }

            if (IsDualShock4)
            {
                return control != DS4Controls.Mute &&
                    control != DS4Controls.Capture &&
                    control != DS4Controls.SideL &&
                    control != DS4Controls.SideR &&
                    control != DS4Controls.FnL &&
                    control != DS4Controls.FnR &&
                    control != DS4Controls.BLP &&
                    control != DS4Controls.BRP;
            }

            if (IsDualSense)
            {
                if (control == DS4Controls.Capture ||
                    control == DS4Controls.SideL ||
                    control == DS4Controls.SideR)
                {
                    return false;
                }

                if (!isDualSenseEdge &&
                    (control == DS4Controls.FnL ||
                        control == DS4Controls.FnR ||
                        control == DS4Controls.BLP ||
                        control == DS4Controls.BRP))
                {
                    return false;
                }
            }

            return true;
        }

        internal bool IsControllerMapListOnlyControl(DS4Controls control,
            bool isDualSenseEdge)
        {
            if (IsSwitch2SourceControl(control))
            {
                // The current Nintendo artwork has no accurate C/rail target.
                return IsMappingControlAvailable(control, isDualSenseEdge);
            }

            if (!IsDualSense || !isDualSenseEdge)
            {
                return false;
            }

            // The current controller artwork is the standard DualSense front
            // view. Edge-only controls remain fully remappable from the list,
            // but must not claim inaccurate hit targets on that diagram.
            return control == DS4Controls.FnL ||
                control == DS4Controls.FnR ||
                control == DS4Controls.BLP ||
                control == DS4Controls.BRP;
        }

        private static bool IsSwitch2SourceControl(DS4Controls control) =>
            control >= DS4Controls.Switch2C &&
            control <= DS4Controls.Switch2JoyConRightSR;

        private bool IsSwitch2SourceControlAvailable(DS4Controls control)
        {
            if (DeviceType == null)
            {
                return true;
            }

            return control switch
            {
                DS4Controls.Switch2C => DeviceType is
                    InputDeviceType.Switch2Pro or
                    InputDeviceType.Switch2JoyConRight or
                    InputDeviceType.Switch2JoyConJoined,
                DS4Controls.Switch2JoyConLeftPaddle1 or
                DS4Controls.Switch2JoyConLeftPaddle2 or
                DS4Controls.Switch2JoyConLeftSL or
                DS4Controls.Switch2JoyConLeftSR or
                DS4Controls.Switch2JoyConLeftIrSensor => DeviceType is
                    InputDeviceType.Switch2JoyConLeft or
                    InputDeviceType.Switch2JoyConJoined,
                DS4Controls.Switch2JoyConRightPaddle1 or
                DS4Controls.Switch2JoyConRightPaddle2 or
                DS4Controls.Switch2JoyConRightSL or
                DS4Controls.Switch2JoyConRightSR or
                DS4Controls.Switch2JoyConRightIrSensor => DeviceType is
                    InputDeviceType.Switch2JoyConRight or
                    InputDeviceType.Switch2JoyConJoined,
                _ => false,
            };
        }

        internal static ControllerUiCapabilities ForDevice(DS4Device device)
        {
            if (device == null)
            {
                return For(null);
            }

            int? vendorId = device.HidDevice?.Attributes?.VendorId;
            int? productId = device.HidDevice?.Attributes?.ProductId;
            return For(device.DeviceType, device.ConnectionType, vendorId,
                productId, physicalIdentityKnown: true);
        }

        internal static ControllerUiCapabilities For(InputDeviceType? deviceType)
        {
            return For(deviceType, null, null, null,
                physicalIdentityKnown: false);
        }

        internal static ControllerUiCapabilities For(InputDeviceType? deviceType,
            ConnectionType? connectionType, int? vendorId, int? productId)
        {
            return For(deviceType, connectionType, vendorId, productId,
                physicalIdentityKnown: true);
        }

        private static ControllerUiCapabilities For(InputDeviceType? deviceType,
            ConnectionType? connectionType, int? vendorId, int? productId,
            bool physicalIdentityKnown)
        {
            ControllerUiCapabilities capabilities = deviceType switch
            {
                InputDeviceType.DS4 => new ControllerUiCapabilities(
                    deviceType,
                    "DualShock 4",
                    "DualShock 4 Controller.png",
                    isPlayStationController: true,
                    showControllerAudioSettings: true,
                    showDualSenseHardwareControls: false,
                    feedbackLabel: Tr.S("UI.RumbleStrength_0e7d", "Rumble strength"),
                    audioHeader: Tr.S("UI.Ds4Audio_13bc", "DualShock 4 audio"),
                    audioDescription:
                        Tr.S("UI.Ds4AudioDesc_8611", "Bluetooth speaker output and headset-mic input through the controller's 3.5 mm jack."),
                    microphoneToggleLabel: Tr.S("UI.EnableHeadsetMic_ec8b", "Enable headset microphone input"),
                    microphoneDescription:
                        Tr.S("UI.Ds4MicDesc_7d94", "DualShock 4 microphone input comes from a headset connected to the controller's 3.5 mm jack.")),
                InputDeviceType.DualSense => new ControllerUiCapabilities(
                    deviceType,
                    productId == 0x0DF2 ? "DualSense Edge" : "DualSense",
                    productId == 0x0DF2
                        ? "DualSense Edge Controller.png"
                        : "DualSense Controller.png",
                    isPlayStationController: true,
                    showControllerAudioSettings: true,
                    showDualSenseHardwareControls: true,
                    feedbackLabel: Tr.S("UI.HapticStrength_bed9", "Haptic feedback strength"),
                    audioHeader: Tr.S("UI.DualSenseAudio_3479", "DualSense audio"),
                    audioDescription:
                        Tr.S("UI.DualSenseAudioDesc_9d14", "Speaker and microphone routing for the selected physical DualSense."),
                    microphoneToggleLabel: Tr.S("UI.EnableControllerMic_79ca", "Enable controller microphone input"),
                    microphoneDescription:
                        Tr.S("UI.DualSenseMicDesc_16d6", "Uses the DualSense built-in microphone or a headset connected to the controller.")),
                InputDeviceType.SwitchPro => new ControllerUiCapabilities(
                    deviceType,
                    productId == 0x2069 ? "Switch 2 Pro" : "Switch Pro",
                    "Switch 2 Pro Controller.png",
                    isPlayStationController: false,
                    showControllerAudioSettings: false,
                    showDualSenseHardwareControls: false,
                    feedbackLabel: Tr.S("UI.RumbleStrength_0e7d", "Rumble strength"),
                    audioHeader: Tr.S("UI.ControllerAudio_1358", "Controller audio"),
                    audioDescription: Tr.S("UI.AudioNotAvailable_928f", "Controller audio is not available on this device."),
                    microphoneToggleLabel: Tr.S("UI.EnableControllerMic_79ca", "Enable controller microphone input"),
                    microphoneDescription: Tr.S("UI.MicNotAvailable_bbb2", "Controller microphone input is not available on this device.")),
                InputDeviceType.Switch2Pro or
                InputDeviceType.Switch2JoyConLeft or
                InputDeviceType.Switch2JoyConRight or
                InputDeviceType.Switch2JoyConJoined =>
                    new ControllerUiCapabilities(
                        deviceType,
                        deviceType == InputDeviceType.Switch2Pro ?
                            "Switch 2 Pro" :
                        deviceType == InputDeviceType.Switch2JoyConLeft ?
                            "Joy-Con 2 (L)" :
                        deviceType == InputDeviceType.Switch2JoyConRight ?
                            "Joy-Con 2 (R)" : "Joy-Con 2 (Joined)",
                        "Switch 2 Pro Controller.png",
                        isPlayStationController: false,
                        showControllerAudioSettings: false,
                        showDualSenseHardwareControls: false,
                        feedbackLabel: "HD rumble strength",
                        audioHeader: Tr.S("UI.ControllerAudio_1358", "Controller audio"),
                        audioDescription:
                            Tr.S("UI.AudioNotAvailable_928f", "Controller audio is not available on this device."),
                        microphoneToggleLabel:
                            Tr.S("UI.EnableControllerMic_79ca", "Enable controller microphone input"),
                        microphoneDescription:
                            Tr.S("UI.MicNotAvailable_bbb2", "Controller microphone input is not available on this device.")),
                InputDeviceType.JoyConL or
                InputDeviceType.JoyConR or
                InputDeviceType.JoyConGrip => new ControllerUiCapabilities(
                    deviceType,
                    deviceType == InputDeviceType.JoyConL ? "Joy-Con (L)" :
                        deviceType == InputDeviceType.JoyConR ? "Joy-Con (R)" :
                        "Joy-Con Grip",
                    "Switch 2 Pro Controller.png",
                    isPlayStationController: false,
                    showControllerAudioSettings: false,
                    showDualSenseHardwareControls: false,
                    feedbackLabel: Tr.S("UI.RumbleStrength_0e7d", "Rumble strength"),
                    audioHeader: Tr.S("UI.ControllerAudio_1358", "Controller audio"),
                    audioDescription: Tr.S("UI.AudioNotAvailable_928f", "Controller audio is not available on this device."),
                    microphoneToggleLabel: Tr.S("UI.EnableControllerMic_79ca", "Enable controller microphone input"),
                    microphoneDescription: Tr.S("UI.MicNotAvailable_bbb2", "Controller microphone input is not available on this device.")),
                InputDeviceType.DS3 => new ControllerUiCapabilities(
                    deviceType,
                    "DualShock 3",
                    "DualShock 4 Controller.png",
                    isPlayStationController: true,
                    showControllerAudioSettings: false,
                    showDualSenseHardwareControls: false,
                    feedbackLabel: Tr.S("UI.RumbleStrength_0e7d", "Rumble strength"),
                    audioHeader: Tr.S("UI.ControllerAudio_1358", "Controller audio"),
                    audioDescription: Tr.S("UI.AudioNotOnDs3_62db", "Controller audio is not available on DualShock 3."),
                    microphoneToggleLabel: Tr.S("UI.EnableControllerMic_79ca", "Enable controller microphone input"),
                    microphoneDescription: Tr.S("UI.MicNotOnDs3_78a2", "Controller microphone input is not available on DualShock 3.")),
                null => new ControllerUiCapabilities(
                    null,
                    "Generic profile",
                    null,
                    isPlayStationController: false,
                    showControllerAudioSettings: true,
                    showDualSenseHardwareControls: true,
                    feedbackLabel: Tr.S("UI.FeedbackStrength_5388", "Feedback strength"),
                    audioHeader: Tr.S("UI.PsControllerAudio_b04a", "PlayStation controller audio"),
                    audioDescription:
                        Tr.S("UI.PsAudioGenericDesc_fe71", "Speaker and microphone settings for compatible PlayStation controllers."),
                    microphoneToggleLabel: Tr.S("UI.EnableControllerMic_79ca", "Enable controller microphone input"),
                    microphoneDescription:
                        Tr.S("UI.PsMicGenericDesc_f850", "These settings become active when the profile is used with a compatible PlayStation controller.")),
                _ => new ControllerUiCapabilities(
                    deviceType,
                    "Controller",
                    null,
                    isPlayStationController: false,
                    showControllerAudioSettings: false,
                    showDualSenseHardwareControls: false,
                    feedbackLabel: Tr.S("UI.RumbleStrength_0e7d", "Rumble strength"),
                    audioHeader: Tr.S("UI.PsControllerAudio_b04a", "PlayStation controller audio"),
                    audioDescription:
                        Tr.S("UI.SelectPsForAudio_0885", "Select a compatible PlayStation controller to use controller audio."),
                    microphoneToggleLabel: Tr.S("UI.EnableControllerMic_79ca", "Enable controller microphone input"),
                    microphoneDescription:
                        Tr.S("UI.PsAudioAvailable_b082", "Controller audio is available on compatible PlayStation controllers.")),
            };

            capabilities.ConnectionType = connectionType;
            capabilities.VendorId = vendorId;
            capabilities.ProductId = productId;
            capabilities.PhysicalIdentityKnown = physicalIdentityKnown;
            return capabilities;
        }

    }
}
