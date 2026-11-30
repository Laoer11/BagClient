using System;
using FengNiao.Data;
using UnityEngine;
using UnityEngine.UI;

namespace FengNiao.View
{
    /// <summary>
    /// 背包分类 Tab：点击时把过滤维度回调给上层，由 Controller 决定过滤和选中态。
    /// </summary>
    public class TabButton : MonoBehaviour
    {
        [Tooltip("这个 Tab 对应的过滤维度")]
        [SerializeField] private BackpackFilter _filter;

        public BackpackFilter Filter => _filter;

        public event Action<BackpackFilter> Clicked;

        private Image _bg;       // 普通态底图
        private Image _selected; // 选中态底图
        private Button _button;

        private void Awake()
        {
            _bg = FindChildImage("Bg");
            _selected = FindChildImage("Selected");
            _button = GetComponent<Button>();
            if (_button == null)
            {
                Debug.LogError($"[TabButton] {name} 上没有 Button 组件。");
                return;
            }
            _button.onClick.AddListener(HandleClicked);
        }

        // Bg 和 Selected 只显示其中一个
        public void SetSelected(bool selected)
        {
            _bg.enabled = !selected;
            _selected.enabled = selected;
        }

        private void HandleClicked()
        {
            Clicked?.Invoke(_filter);
        }

        private Image FindChildImage(string childName)
        {
            Transform child = transform.Find(childName);
            if (child == null)
            {
                Debug.LogError($"[TabButton] {name} 缺少子物体 {childName}。");
                return null;
            }
            return child.GetComponent<Image>();
        }
    }
}
