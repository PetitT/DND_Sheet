using System;
using System.Collections.Generic;
using DnD.Core;
using UnityEngine.UIElements;

namespace DnD.App
{
    /// <summary>Dialog to create or edit a bonus/penalty (used by effects, magic items and custom feats).</summary>
    public static class ModifierEditor
    {
        static List<string> targetIds;
        static List<string> targetNames;
        static List<string> typeNames;

        static void EnsureLists()
        {
            if (targetIds != null) return;
            targetIds = new List<string>(Targets.Common);
            targetNames = new List<string>();
            foreach (var t in Targets.Common) targetNames.Add(Cap(Targets.DisplayName(t)));
            foreach (var skill in Srd.Skills)
            {
                targetIds.Add(Targets.Skill(skill.id));
                targetNames.Add("Skill: " + skill.name);
            }
            typeNames = new List<string>();
            foreach (BonusType t in Enum.GetValues(typeof(BonusType))) typeNames.Add(Cap(ModifierPool.TypeName(t)));
        }

        static string Cap(string s) => string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);

        /// <param name="onSave">Called after the modifier was updated in place.</param>
        /// <param name="onDelete">Null hides the delete button.</param>
        public static void Show(Modifier m, bool isNew, Action onSave, Action onDelete)
        {
            EnsureLists();
            var types = (BonusType[])Enum.GetValues(typeof(BonusType));
            string source = m.source;
            int target = Math.Max(0, targetIds.IndexOf(m.target));
            int type = Math.Max(0, Array.IndexOf(types, m.type));
            int value = m.value;

            var buttons = new List<Dialogs.DialogButton>();
            if (onDelete != null) buttons.Add(new Dialogs.DialogButton("Delete", onDelete, "btn-danger-flat"));
            buttons.Add(new Dialogs.DialogButton("Cancel"));
            buttons.Add(new Dialogs.DialogButton(isNew ? "Add" : "Save", () =>
            {
                m.source = source?.Trim() ?? "";
                m.target = targetIds[target];
                m.type = types[type];
                m.value = value;
                onSave?.Invoke();
            }, "btn-primary"));

            Dialogs.Show(isNew ? "New effect" : "Edit effect", (body, _) =>
            {
                var name = new TextField("Name") { value = source }.Cls("field").Into(body);
                name.textEdition.placeholder = "e.g. Bless, Ring of protection";
                name.RegisterValueChangedCallback(e => source = e.newValue);
                Ui.Dropdown("Applies to", targetNames, target, i => target = i).Into(body);
                Ui.Dropdown("Bonus type", typeNames, type, i => type = i).Into(body);
                var v = Ui.IntField("Value", value, x => value = x).Into(body);
                v.isDelayed = false;
                Ui.Text("Use a negative value for penalties. Bonuses of the same type don't stack, except dodge, circumstance and untyped.", "hint").Into(body);
            }, buttons.ToArray());
        }
    }
}
