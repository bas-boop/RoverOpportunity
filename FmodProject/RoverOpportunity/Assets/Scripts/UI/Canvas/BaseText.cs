using TMPro;
using UnityEngine;

namespace UI.Canvas
{
    [RequireComponent(typeof(TMP_Text))]
    public abstract class BaseText : MonoBehaviour
    {
        [SerializeField] protected TMP_Text p_text;
        [SerializeField] protected string p_prefix;
        [SerializeField] protected string p_infix;
        [SerializeField] protected string p_subfix;
        
        private void Awake()
        {
            if (!p_text)
                p_text = GetComponent<TMP_Text>();
        }
    }
}