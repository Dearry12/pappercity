using UnityEngine;

namespace PaperCityPanic.Game
{
    // Sits above the pages of the scrapbook and the bar. While a dialog is open or a page turns, nothing below it can be tapped.
    public sealed class PageGate : MonoBehaviour
    {
        public bool IsTurning { get; set; }

        // Dialogs are laid next to this object, so with a dialog there is more than one child.
        public bool IsClosed => IsTurning || transform.parent.childCount > 1;
    }
}
