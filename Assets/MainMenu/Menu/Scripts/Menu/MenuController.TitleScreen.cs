using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MenuKit
{
    // Transitions between the title screen and the main menu lists.
    public partial class MenuController
    {
        // ------------------------------------------------------------------ title ↔ main
        IEnumerator EnterMain()
        {
            state = State.Busy;
            titleScreen.Hide();
            yield return Tween.Wait(0.35f);
            menuStrip.Show();
            Show(titleBlock, 0.25f);
            hintBarPanel.ShowDelayed(0.4f);
            hintBar.SetPrompts(HintBar.PromptSet.Navigate);
            SetCaption(null);
            mainList.Intro(0.35f);
            yield return Tween.Wait(0.5f);
            mainList.Activate(0);
            hintBar.SetDescription(mainList.Current != null ? mainList.Current.description : null, true);
            state = State.Main;
        }

        IEnumerator BackToTitle()
        {
            state = State.Busy;
            MenuAudio.Play(Sfx.Back);
            mainList.Deactivate();
            yield return mainList.PlayOutro(0.3f);
            menuStrip.Hide();
            Hide(titleBlock);
            hintBarPanel.Hide();
            yield return Tween.Wait(0.3f);
            titleScreen.Show();
            yield return Tween.Wait(0.4f);
            state = State.Title;
        }

        IEnumerator SwapLists(MenuList from, MenuList to, State next, string caption)
        {
            state = State.Busy;
            from.Deactivate();
            MenuAudio.Play(Sfx.PageTurn, 0.6f);
            yield return from.PlayOutro(0.28f);
            from.ClearSelection();
            SetCaption(caption);
            to.Intro(0f);
            yield return Tween.Wait(0.18f);
            to.Activate(0);
            hintBar.SetDescription(to.Current != null ? to.Current.description : null);
            state = next;
        }

        string captionKey;

        void SetCaption(string caption)
        {
            captionKey = caption;
            if (listCaption == null) return;
            listCaption.text = caption == null ? string.Empty : Loc.T(caption);
        }
    }
}
