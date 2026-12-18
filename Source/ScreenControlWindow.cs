using System;
using System.Collections.Generic;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;

namespace ScreenControl
{
    public class ScreenControlWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3359;
        private const int RevertSeconds = 15;

        [SkinControl(3)] protected GUIListControl modeList = null;
        [SkinControl(4)] protected GUILabelControl headerLabel = null;
        [SkinControl(5)] protected GUILabelControl statusLabel = null;

        private List<DisplayMode> modes;
        private DisplayMode previousMode;
        private DateTime revertAt;
        private System.Windows.Forms.Timer revertTimer;

        public ScreenControlWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\ScreenControl.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            modes = DisplayModes.Enumerate();
            FillList();
            DisplayMode current = DisplayModes.Current();
            Log.Info("ScreenControl: loaded {0} display mode(s), current {1}", modes.Count,
                current == null ? "unknown" : current.Label);
            headerLabel.Label = "Screen Control";
            GUIPropertyManager.SetProperty("#ScreenControl.Current", current == null ? string.Empty : current.Label);
            statusLabel.Label = current == null
                ? "Current mode unknown"
                : "Current: " + current.Label + "   |   OK: apply   REC: reset   BACK: exit";
            revertTimer = new System.Windows.Forms.Timer();
            revertTimer.Interval = 1000;
            revertTimer.Tick += delegate { OnRevertTick(); };
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (revertTimer != null)
            {
                revertTimer.Stop();
                revertTimer.Dispose();
                revertTimer = null;
            }
            if (previousMode != null)
            {
                DisplayModes.Apply(previousMode);
                previousMode = null;
            }
            base.OnPageDestroy(newWindowId);
        }

        private void FillList()
        {
            modeList.Clear();
            DisplayMode current = DisplayModes.Current();
            for (int i = 0; i < modes.Count; i++)
            {
                DisplayMode mode = modes[i];
                GUIListItem item = new GUIListItem(mode.Label);
                item.ItemId = i;
                if (current != null && mode.Key == current.Key)
                {
                    item.Label2 = "current";
                }
                modeList.Add(item);
            }
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU)
            {
                if (previousMode != null)
                {
                    Revert();
                }
                else
                {
                    GUIWindowManager.ShowPreviousWindow();
                }
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SELECT_ITEM)
            {
                ApplySelected();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD)
            {
                if (DisplayModes.RestoreDefault())
                {
                    previousMode = null;
                    statusLabel.Label = "Display mode reset to the Windows default.";
                    Log.Info("ScreenControl: reset to Windows default (result=True)");
                }
                else
                {
                    statusLabel.Label = "Could not reset the display mode.";
                    Log.Info("ScreenControl: reset to Windows default (result=False)");
                }
            }
        }

        private void ApplySelected()
        {
            GUIListItem item = modeList.SelectedListItem;
            if (item == null || item.ItemId < 0 || item.ItemId >= modes.Count)
            {
                return;
            }

            DisplayMode target = modes[item.ItemId];
            DisplayMode current = DisplayModes.Current();
            if (!DisplayModes.Apply(target))
            {
                statusLabel.Label = "The display mode could not be applied.";
                return;
            }

            previousMode = current;
            revertAt = DateTime.UtcNow.AddSeconds(RevertSeconds);
            revertTimer.Start();
            statusLabel.Label = "Applied: " + target.Label +
                                "   |   OK: keep   BACK: revert   (" + RevertSeconds + "s)";
        }

        private void OnRevertTick()
        {
            if (previousMode == null)
            {
                revertTimer.Stop();
                return;
            }

            int remaining = (int)Math.Ceiling((revertAt - DateTime.UtcNow).TotalSeconds);
            if (remaining <= 0)
            {
                Revert();
                statusLabel.Label = "No confirmation - previous display mode restored.";
                ShowMessage("Screen Control", "The display mode was not confirmed and has been reverted.");
                return;
            }
            statusLabel.Label = "Applied. OK: keep   BACK: revert   (" + remaining + "s)";
        }

        private void Revert()
        {
            if (previousMode == null)
            {
                return;
            }
            DisplayModes.Apply(previousMode);
            previousMode = null;
            revertTimer.Stop();
            statusLabel.Label = "Previous display mode restored.";
        }

        private void ShowMessage(string heading, string line)
        {
            GUIDialogOK dialog = (GUIDialogOK)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_OK);
            if (dialog == null)
            {
                return;
            }
            dialog.SetHeading(heading);
            dialog.SetLine(1, line);
            dialog.DoModal(GetID);
        }

        #region ISetupForm

        public string PluginName()
        {
            return "Screen Control";
        }

        public string Description()
        {
            return "Change the display resolution and refresh rate.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            ShowMessage("Screen Control", "Use the plugin window to select a display mode.");
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return false;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }
}
