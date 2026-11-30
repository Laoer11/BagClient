using System;
using UnityEngine;

namespace FengNiao.Data
{
    /// <summary>
    /// 单件装备的配置数据，在 EquipmentDatabase 资产里录入。
    /// </summary>
    [Serializable]
    public class EquipmentData
    {
        [Tooltip("标识")]
        public string Id;

        [Tooltip("显示名")]
        public string Name;

        [Tooltip("所属套装")]
        public SuitType Suit;

        [Tooltip("装备部位")]
        public EquipmentType Type;

        [Tooltip("图标")]
        public Sprite Icon;

        [Tooltip("该部位的贴图层，按从后到前排列")]
        public Sprite[] Layers;
    }
}
