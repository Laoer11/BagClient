using System;
using System.Collections.Generic;
using System.Linq;
using FengNiao.Data;
using FengNiao.Model;
using FengNiao.View;
using UnityEngine;
using UnityEngine.UI;

namespace FengNiao.Controller
{
    /// <summary>
    /// 背包控制器：按 Tab 过滤、分页，驱动 BackpackPanel 显示，并维护 Tab / 箭头 / 页码。
    /// 格子点击只转交给 DressController，自己不写穿戴状态。
    /// </summary>
    public class BackpackController : MonoBehaviour
    {
        private const int FILTER_COUNT = 8;

        // 都从 BackpackPanel 往下按路径找
        private const string TAB_BAR_PATH = "TabBar";
        private const string PREV_BUTTON_PATH = "PageBar/BtnPrev";
        private const string NEXT_BUTTON_PATH = "PageBar/BtnNext";
        private const string PAGE_LABEL_PATH = "PageBar/PageText/Label";

        [Header("数据与面板")]
        [SerializeField] private EquipmentDatabase _database;
        [SerializeField] private BackpackPanel _panel;

        [Header("换装")]
        [SerializeField] private PlayerEquipModel _model;
        [SerializeField] private DressController _dress;

        private TabButton[] _tabs;
        private Button _prevButton;
        private Button _nextButton;
        private Text _pageLabel;

        private BackpackFilter _filter = BackpackFilter.All;
        private int _pageIndex;

        private void Awake()
        {
            if (!BindViews())
            {
                enabled = false;
                return;
            }

            foreach (TabButton tab in _tabs)
            {
                tab.Clicked += OnTabClicked;
            }
            _prevButton.onClick.AddListener(OnPrevClicked);
            _nextButton.onClick.AddListener(OnNextClicked);
            _panel.SlotClicked += HandleSlotClicked;
            _model.EquipChanged += OnEquipChanged;
        }

        private void Start()
        {
            RefreshTabs();
            RefreshPage();
        }

        private bool BindViews()
        {
            Transform tabBar = _panel.transform.Find(TAB_BAR_PATH);
            _tabs = tabBar != null
                ? tabBar.GetComponentsInChildren<TabButton>(true)
                : new TabButton[0];
            _prevButton = FindComponent<Button>(PREV_BUTTON_PATH);
            _nextButton = FindComponent<Button>(NEXT_BUTTON_PATH);
            _pageLabel = FindComponent<Text>(PAGE_LABEL_PATH);

            if (_tabs.Length != FILTER_COUNT)
            {
                Debug.LogError($"[BackpackController] TabBar 下应有 {FILTER_COUNT} 个 Tab，当前 = {_tabs.Length}。");
            }
            return _tabs.Length == FILTER_COUNT
                   && _prevButton != null && _nextButton != null && _pageLabel != null;
        }

        private T FindComponent<T>(string path) where T : Component
        {
            Transform target = _panel.transform.Find(path);
            if (target == null)
            {
                Debug.LogError($"[BackpackController] BackpackPanel 下缺少 {path}。");
                return null;
            }
            return target.GetComponent<T>();
        }

        private void HandleSlotClicked(EquipmentData equipment)
        {
            _dress.Equip(equipment);
        }

        private void OnEquipChanged(EquipmentType type)
        {
            _panel.RefreshSelection();
        }

        private void OnTabClicked(BackpackFilter filter)
        {
            _filter = filter;
            _pageIndex = 0; // 切 Tab 回到第 1 页
            RefreshTabs();
            RefreshPage();
        }

        private void OnPrevClicked()
        {
            _pageIndex--;
            RefreshPage();
        }

        private void OnNextClicked()
        {
            _pageIndex++;
            RefreshPage();
        }

        private void RefreshTabs()
        {
            foreach (TabButton tab in _tabs)
            {
                tab.SetSelected(tab.Filter == _filter);
            }
        }

        private void RefreshPage()
        {
            List<EquipmentData> list = GetFilteredList();

            // 没有装备时也按 1 页算，避免页码显示 0/0
            int pageCount = Mathf.Max(1, Mathf.CeilToInt(list.Count / (float)BackpackPanel.PAGE_SIZE));
            _pageIndex = Mathf.Clamp(_pageIndex, 0, pageCount - 1);

            int start = _pageIndex * BackpackPanel.PAGE_SIZE;
            int count = Mathf.Min(BackpackPanel.PAGE_SIZE, list.Count - start);
            _panel.ShowPage(list.GetRange(start, count));

            _pageLabel.text = $"{_pageIndex + 1}/{pageCount}";
            _prevButton.interactable = _pageIndex > 0;
            _nextButton.interactable = _pageIndex < pageCount - 1;
        }

        private List<EquipmentData> GetFilteredList()
        {
            IEnumerable<EquipmentData> result = _database.Equipments.Where(e => e != null);
            switch (_filter)
            {
                case BackpackFilter.All:
                    break;
                case BackpackFilter.Suit:
                    // 没有整套装的图标，所以按套装排序后还是展示全部部件
                    result = result.OrderBy(e => e.Suit);
                    break;
                case BackpackFilter.Item:
                    result = Enumerable.Empty<EquipmentData>(); // 暂无道具资源
                    break;
                default:
                    result = result.Where(e => e.Type == ToEquipmentType(_filter));
                    break;
            }
            return result.ToList();
        }

        private static EquipmentType ToEquipmentType(BackpackFilter filter) => filter switch
        {
            BackpackFilter.Head => EquipmentType.Head,
            BackpackFilter.Inner => EquipmentType.Inner,
            BackpackFilter.Coat => EquipmentType.Coat,
            BackpackFilter.Pants => EquipmentType.Pants,
            BackpackFilter.Shoes => EquipmentType.Shoes,
            _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, null),
        };
    }
}
