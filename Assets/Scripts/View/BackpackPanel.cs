using System;
using System.Collections.Generic;
using FengNiao.Data;
using FengNiao.Model;
using UnityEngine;

namespace FengNiao.View
{
    /// <summary>
    /// 背包面板：持有固定 27 个格子，把给定的一页数据显示出来。
    /// </summary>
    public class BackpackPanel : MonoBehaviour
    {
        // 每页 9 列 × 3 行
        public const int PAGE_SIZE = 27;

        [SerializeField] private PlayerEquipModel _model;

        public event Action<EquipmentData> SlotClicked;

        private EquipmentSlotItem[] _slots;

        private void Awake()
        {
            // 收集顺序 = 层级顺序 = 显示顺序
            _slots = GetComponentsInChildren<EquipmentSlotItem>(true);
            if (_slots.Length != PAGE_SIZE)
            {
                Debug.LogError($"[BackpackPanel] 格子数量应为 {PAGE_SIZE}，当前 = {_slots.Length}。");
                return;
            }
            foreach (EquipmentSlotItem slot in _slots)
            {
                slot.Clicked += OnSlotClicked;
            }
        }

        // 不足一页时，多余的格子清空
        public void ShowPage(IList<EquipmentData> pageItems)
        {
            for (int i = 0; i < _slots.Length; i++)
            {
                EquipmentData data = (pageItems != null && i < pageItems.Count)
                    ? pageItems[i]
                    : null;
                _slots[i].Bind(data);
            }
            RefreshSelection();
        }

        public void RefreshSelection()
        {
            foreach (EquipmentSlotItem slot in _slots)
            {
                slot.SetSelected(slot.Data != null && _model.IsEquipped(slot.Data));
            }
        }

        private void OnSlotClicked(EquipmentData data)
        {
            SlotClicked?.Invoke(data);
        }
    }
}
