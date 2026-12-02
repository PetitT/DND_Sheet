using System.Collections;
using System.IO;
using DnD.Core;
using UnityEngine;

namespace DnD.App
{
    /// <summary>
    /// Automated visual check. Only runs when the app is started with "-dndTour &lt;folder&gt;":
    /// uses a throwaway data folder, visits every screen, saves a screenshot of each into the folder, then quits.
    /// </summary>
    public class ScreenshotTour : MonoBehaviour
    {
        public static string OutputFolder;

        public static bool TryReadArgs()
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] != "-dndTour") continue;
                OutputFolder = Path.GetFullPath(args[i + 1]);
                Directory.CreateDirectory(OutputFolder);
                AppController.DataRootOverride = Path.Combine(OutputFolder, "data");
                return true;
            }
            return false;
        }

        IEnumerator Start()
        {
            var app = GetComponent<AppController>();
            yield return Frames(15);
            yield return Shot("00-empty-list");

            foreach (var c in SampleCharacters.Create()) app.AddCharacter(c);
            app.ShowList();
            yield return Shot("01-list");

            app.OpenCharacter(app.Characters.Find(c => c.name == "Valeros"));
            var sheet = (SheetScreen)app.Current;
            foreach (var tab in new[] { SheetScreen.Tab.Stats, SheetScreen.Tab.Skills, SheetScreen.Tab.Feats, SheetScreen.Tab.Gear, SheetScreen.Tab.Bio })
            {
                sheet.SelectTab(tab, true);
                yield return Shot($"02-fighter-{tab.ToString().ToLowerInvariant()}");
            }
            sheet.SelectTab(SheetScreen.Tab.Stats, true);
            yield return Frames(3);
            sheet.ScrollToBottom();
            yield return Shot("03-fighter-stats-bottom");

            sheet.C.abilityTemp[(int)Ability.Str] = 4;
            sheet.SelectTab(SheetScreen.Tab.Stats, true);
            sheet.Changed();
            yield return Shot("03b-stats-with-temp-str");
            StatsTab.EditAbility(sheet, Ability.Str);
            yield return Shot("03c-edit-ability");
            Dialogs.CloseAll();
            StatsTab.EditHitPoints(sheet);
            yield return Shot("03d-edit-hp");
            Dialogs.CloseAll();

            sheet.SelectTab(SheetScreen.Tab.Stats, true);
            Dialogs.Explain("AC", sheet.S.ac.Total.ToString(), sheet.S.ac);
            yield return Shot("04-explain-ac");
            Dialogs.CloseAll();

            sheet.SelectTab(SheetScreen.Tab.Gear, true);
            ItemEditor.Show(sheet, sheet.C.inventory.Find(i => i.kind == ItemKind.Weapon));
            yield return Shot("04b-item-editor");
            Dialogs.CloseAll();

            sheet.SelectTab(SheetScreen.Tab.Feats, true);
            FeatsTab.ShowAddFeat(sheet);
            yield return Shot("04c-feat-picker");
            Dialogs.CloseAll();

            app.OpenCharacter(app.Characters.Find(c => c.name == "Mialee"));
            sheet = (SheetScreen)app.Current;
            sheet.SelectTab(SheetScreen.Tab.Spells, true);
            yield return Shot("05-wizard-spells");
            sheet.SelectTab(SheetScreen.Tab.Stats, true);
            yield return Shot("06-wizard-stats");

            app.OpenCharacter(app.Characters.Find(c => c.name == "Lidda"));
            sheet = (SheetScreen)app.Current;
            sheet.SelectTab(SheetScreen.Tab.Skills, true);
            yield return Shot("07-rogue-skills");

            app.ShowList();
            app.ShowCreateDialog();
            yield return Shot("08-new-character");

            app.FlushSaves();
            Debug.Log($"[ScreenshotTour] done: {OutputFolder}");
            Application.Quit();
        }

        static IEnumerator Frames(int n)
        {
            for (int i = 0; i < n; i++) yield return null;
        }

        static IEnumerator Shot(string name)
        {
            yield return Frames(6);
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(OutputFolder, name + ".png"));
            yield return Frames(2);
        }
    }
}
