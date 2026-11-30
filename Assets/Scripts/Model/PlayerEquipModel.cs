using System;
using System.Collections.Generic;
using FengNiao.Data;
using UnityEngine;

namespace FengNiao.Model
{
    /// <summary>
    /// 玩家当前穿戴状态：部位 → 装备。启动时默认穿全套法师。
    /// </summary>
    public class PlayerEquipModel : MonoBehaviour
    {
        [SerializeField] private EquipmentDatabase _database;

        private readonly Dictionary<EquipmentType, EquipmentData> _equipped = new Dictionary<EquipmentType, EquipmentData>();

        // 参数为变更的部位
        public event Action<EquipmentType> EquipChanged;

        private void Awake()
        {
            InitializeDefault();
        }

        private void InitializeDefault()
        {
            if (_database == null)
            {
                Debug.LogError("[PlayerEquipModel] 未在 Inspector 赋值 EquipmentDatabase。");
                return;
            }

            _equipped.Clear();
            foreach (var equipment in _database.GetBySuit(SuitType.Mage))
            {
                _equipped[equipment.Type] = equipment;
            }
        }

        public EquipmentData GetEquipped(EquipmentType type)
        {
            return _equipped.TryGetValue(type, out var data) ? data : null;
        }

        public bool IsEquipped(EquipmentData equipment)
        {
            if (equipment == null) return false;
            return _equipped.TryGetValue(equipment.Type, out var current) && current == equipment;
        }

        // 已经穿在身上的装备不做处理
        public void Equip(EquipmentData equipment)
        {
            if (equipment == null) return;
            if (IsEquipped(equipment)) return;

            _equipped[equipment.Type] = equipment;
            EquipChanged?.Invoke(equipment.Type);
        }
    }
}
