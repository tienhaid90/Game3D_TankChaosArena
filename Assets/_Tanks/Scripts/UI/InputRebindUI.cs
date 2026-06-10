using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tanks.Complete
{
    public class InputRebindUI : MonoBehaviour
    {
        [Header("Input Actions")]
        public InputActionAsset inputActions;

        // P1 UI
        [Header("P1 Text")]
        public TextMeshProUGUI p1ForwardText;
        public TextMeshProUGUI p1BackwardText;
        public TextMeshProUGUI p1LeftText;
        public TextMeshProUGUI p1RightText;
        public TextMeshProUGUI p1FireText;

        // P2 UI
        [Header("P2 Text")]
        public TextMeshProUGUI p2ForwardText;
        public TextMeshProUGUI p2BackwardText;
        public TextMeshProUGUI p2LeftText;
        public TextMeshProUGUI p2RightText;
        public TextMeshProUGUI p2FireText;

        private InputAction verticalAction;
        private InputAction horizontalAction;
        private InputAction fireAction;

        private void Start()
        {
            verticalAction = inputActions.FindAction("Vertical");
            horizontalAction = inputActions.FindAction("Horizontal");
            fireAction = inputActions.FindAction("Fire");

            LoadBindings();

            UpdateUI();
        }

        // P1 REBIND
        public void RebindP1Forward()
        {
            StartRebind(verticalAction, 2);
        }

        public void RebindP1Backward()
        {
            StartRebind(verticalAction, 1);
        }

        public void RebindP1Left()
        {
            StartRebind(horizontalAction, 1);
        }

        public void RebindP1Right()
        {
            StartRebind(horizontalAction, 2);
        }

        public void RebindP1Fire()
        {
            StartRebind(fireAction, 0);
        }

        // P2 REBIND
        public void RebindP2Forward()
        {
            StartRebind(verticalAction, 5);
        }

        public void RebindP2Backward()
        {
            StartRebind(verticalAction, 4);
        }

        public void RebindP2Left()
        {
            StartRebind(horizontalAction, 4);
        }

        public void RebindP2Right()
        {
            StartRebind(horizontalAction, 5);
        }

        public void RebindP2Fire()
        {
            StartRebind(fireAction, 1);
        }

        // CORE REBIND
        private void StartRebind(
            InputAction action,
            int bindingIndex)
        {
            action.Disable();

            action.PerformInteractiveRebinding(bindingIndex)
                .WithControlsExcluding("Mouse")
                .OnComplete(operation =>
                {
                    action.Enable();

                    operation.Dispose();

                    SaveBindings();

                    UpdateUI();
                })
                .Start();
        }

        // UPDATE UI
        private void UpdateUI()
        {
            // P1
            p1ForwardText.text =
                GetBindingName(verticalAction, 2);

            p1BackwardText.text =
                GetBindingName(verticalAction, 1);

            p1LeftText.text =
                GetBindingName(horizontalAction, 1);

            p1RightText.text =
                GetBindingName(horizontalAction, 2);

            p1FireText.text =
                GetBindingName(fireAction, 0);

            // P2
            p2ForwardText.text =
                GetBindingName(verticalAction, 5);

            p2BackwardText.text =
                GetBindingName(verticalAction, 4);

            p2LeftText.text =
                GetBindingName(horizontalAction, 4);

            p2RightText.text =
                GetBindingName(horizontalAction, 5);

            p2FireText.text =
                GetBindingName(fireAction, 1);
        }

        // GET BINDING NAME
        private string GetBindingName(
            InputAction action,
            int bindingIndex)
        {
            return InputControlPath.ToHumanReadableString(
                action.bindings[bindingIndex].effectivePath,
                InputControlPath.HumanReadableStringOptions.OmitDevice
            );
        }

        // SAVE
        private void SaveBindings()
        {
            string rebinds =
                inputActions.SaveBindingOverridesAsJson();

            PlayerPrefs.SetString(
                "ControlBindings",
                rebinds);

            PlayerPrefs.Save();

            TankInputUser[] tanks =
                FindObjectsByType<TankInputUser>(
                    FindObjectsSortMode.None);

            foreach (var tank in tanks)
            {
                tank.ReloadBindings();
            }
        }

        // LOAD
        private void LoadBindings()
        {
            if (PlayerPrefs.HasKey("ControlBindings"))
            {
                string rebinds =
                    PlayerPrefs.GetString("ControlBindings");

                inputActions.LoadBindingOverridesFromJson(
                    rebinds);
            }
        }

        // RESET
        // RESET P1
        public void ResetP1Bindings()
        {
            // Vertical
            verticalAction.RemoveBindingOverride(1);
            verticalAction.RemoveBindingOverride(2);

            // Horizontal
            horizontalAction.RemoveBindingOverride(1);
            horizontalAction.RemoveBindingOverride(2);

            // Fire
            fireAction.RemoveBindingOverride(0);

            SaveBindings();

            UpdateUI();
        }

        // RESET P2
        public void ResetP2Bindings()
        {
            // Vertical
            verticalAction.RemoveBindingOverride(4);
            verticalAction.RemoveBindingOverride(5);

            // Horizontal
            horizontalAction.RemoveBindingOverride(4);
            horizontalAction.RemoveBindingOverride(5);

            // Fire
            fireAction.RemoveBindingOverride(1);

            SaveBindings();

            UpdateUI();
        }
    }
}
