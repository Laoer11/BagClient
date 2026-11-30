using System;
using FengNiao.Data;
using UnityEngine;
using UnityEngine.UI;

namespace FengNiao.View
{
    /// <summary>
    /// 背包单格：绑定一件装备、显示图标和选中框。子控件按名字查找。
    /// </summary>
    public class EquipmentSlotItem : MonoBehaviour
    {
        private Image _bgEmpty;   // 格子底
        private Image _icon;      // 装备图标
        private Image _selected;  // 选中框
        private Button _button;

        // 当前绑定的装备，null 表示空格子
        public EquipmentData Data { get; private set; }

        public event Action<EquipmentData> Clicked;

        private void Awake()
        {
            _bgEmpty = FindChildImage("BgEmpty");
            _icon = FindChildImage("Icon");
            _selected = FindChildImage("Selected");
            _button = GetComponent<Button>();
            if (_button == null)
            {
                Debug.LogError($"[EquipmentSlotItem] {name} 上没有 Button 组件。");
                return;
            }
            _button.onClick.AddListener(HandleClicked);
        }

        // 传 null 表示空格子
        public void Bind(EquipmentData data)
        {
            Data = data;
            Sprite icon = data == null ? null : data.Icon;
            _icon.sprite = icon;
            _icon.enabled = icon != null;
        }

        public void SetSelected(bool selected)
        {
            _selected.enabled = selected;
        }

        private void HandleClicked()
        {
            if (Data == null) return;
            Clicked?.Invoke(Data);
        }

        private Image FindChildImage(string childName)
        {
            Transform child = transform.Find(childName);
            if (child == null)
            {
                Debug.LogError($"[EquipmentSlotItem] {name} 缺少子物体 {childName}。");
                return null;
            }
            return child.GetComponent<Image>();
        }
    }
}
