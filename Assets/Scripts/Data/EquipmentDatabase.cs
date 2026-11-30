using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FengNiao.Data
{
    /// <summary>
    /// 装备数据库：存放所有装备的配置数据。
    /// </summary>
    [CreateAssetMenu(fileName = "EquipmentDatabase", menuName = "蜂鸟Demo/Equipment Database")]
    public class EquipmentDatabase : ScriptableObject
    {
        public List<EquipmentData> Equipments = new List<EquipmentData>();

        public IEnumerable<EquipmentData> GetBySuit(SuitType suit)
        {
            return Equipments.Where(e => e != null && e.Suit == suit);
        }

        public IEnumerable<EquipmentData> GetByType(EquipmentType type)
        {
            return Equipments.Where(e => e != null && e.Type == type);
        }

        public EquipmentData GetById(string id)
        {
            return Equipments.FirstOrDefault(e => e != null && e.Id == id);
        }
    }
}
