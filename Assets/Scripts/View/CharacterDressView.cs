using FengNiao.Data;
using FengNiao.Model;
using UnityEngine;
using UnityEngine.UI;

namespace FengNiao.View
{
    /// <summary>
    /// 角色视图：7 个固定层按 Model 当前穿戴显示 Sprite，由 DressController 驱动刷新。
    /// </summary>
    public class CharacterDressView : MonoBehaviour
    {
        private Image _coatBack;    // 外套后摆（wai_02）
        private Image _pants;       // 下装
        private Image _inner;       // 内衬
        private Image _shoesFront;  // 靴子主体（xie_01）
        private Image _shoesBack;   // 靴筒上沿（xie_02）
        private Image _coatFront;   // 外套主体（wai_01）
        private Image _head;        // 头饰

        private PlayerEquipModel _model;

        private void Awake()
        {
            _coatBack = FindLayer("Layer_CoatBack");
            _pants = FindLayer("Layer_Pants");
            _inner = FindLayer("Layer_Inner");
            _shoesFront = FindLayer("Layer_ShoesFront");
            _shoesBack = FindLayer("Layer_ShoesBack");
            _coatFront = FindLayer("Layer_CoatFront");
            _head = FindLayer("Layer_Head");
        }

        public void Initialize(PlayerEquipModel model)
        {
            _model = model;
        }

        public void RefreshEquip(EquipmentType type)
        {
            EquipmentData equipment = _model.GetEquipped(type);
            switch (type)
            {
                case EquipmentType.Head:
                    SetSlots(equipment, _head);
                    break;
                case EquipmentType.Inner:
                    SetSlots(equipment, _inner);
                    break;
                case EquipmentType.Pants:
                    SetSlots(equipment, _pants);
                    break;
                case EquipmentType.Coat:
                    SetSlots(equipment, _coatBack, _coatFront);
                    break;
                case EquipmentType.Shoes:
                    // 鞋子两层的顺序和 Layers 下标相反，所以单独指定
                    ApplySprite(_shoesFront, GetLayer(equipment, 0));
                    ApplySprite(_shoesBack, GetLayer(equipment, 1));
                    break;
            }
        }

        public void RefreshAll()
        {
            RefreshEquip(EquipmentType.Head);
            RefreshEquip(EquipmentType.Inner);
            RefreshEquip(EquipmentType.Coat);
            RefreshEquip(EquipmentType.Pants);
            RefreshEquip(EquipmentType.Shoes);
        }

        // 把装备的 Layers 依次写入槽位，多余的槽位清空并隐藏
        private void SetSlots(EquipmentData equipment, params Image[] slots)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                ApplySprite(slots[i], GetLayer(equipment, i));
            }
        }

        private static Sprite GetLayer(EquipmentData equipment, int index)
        {
            if (equipment == null || equipment.Layers == null || index >= equipment.Layers.Length)
            {
                return null;
            }
            return equipment.Layers[index];
        }

        private static void ApplySprite(Image slot, Sprite sprite)
        {
            if (slot.sprite == sprite)
            {
                return;
            }
            slot.sprite = sprite;
            slot.enabled = sprite != null;
        }

        private Image FindLayer(string layerName)
        {
            Transform child = transform.Find(layerName);
            if (child == null)
            {
                Debug.LogError($"[CharacterDressView] {name} 缺少子物体 {layerName}。");
                return null;
            }
            return child.GetComponent<Image>();
        }
    }
}
