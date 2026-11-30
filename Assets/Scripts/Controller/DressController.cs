using System;
using FengNiao.Data;
using FengNiao.Model;
using FengNiao.View;
using UnityEngine;

namespace FengNiao.Controller
{
    /// <summary>
    /// 换装控制器：把穿戴操作交给 Model，Model 变化后刷新角色视图。
    /// </summary>
    public class DressController : MonoBehaviour
    {
        [Header("依赖")]
        [SerializeField] private PlayerEquipModel _model;
        [SerializeField] private CharacterDressView _view;

        private void Awake()
        {
            _view.Initialize(_model);
            _model.EquipChanged += OnEquipChanged;
        }

        private void Start()
        {
            _view.RefreshAll();
        }

        /// <summary>
        /// 穿戴一件装备。点的如果是已经穿在身上的装备，Model 里直接 return，不会触发刷新。
        /// </summary>
        public void Equip(EquipmentData equipment)
        {
            _model.Equip(equipment);
        }

        private void OnEquipChanged(EquipmentType type)
        {
            _view.RefreshEquip(type);
        }
    }
}
