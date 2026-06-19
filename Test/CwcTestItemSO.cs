using UnityEngine;

namespace CwcSOManager.Test
{
    /// <summary>
    /// 用于测试 CwcSOManager 功能的临时物品数据配置类。
    /// </summary>
    [CwcSOManageable("测试/物品/消耗品", "Assets/Data/Test/Items")]
    public class CwcTestItemSO : ScriptableObject
    {
        #region 序列化属性与字段

        [CwcSOColumn("物品ID", 60f)]
        public int itemId;

        [CwcSOColumn("物品描述", 150f)]
        public string description;

        [CwcSOColumn("售价", 60f)]
        public float price;

        [CwcSOColumn("堆叠上限", 60f)]
        public int maxStack = 99;

        [CwcSOPreview(40f)]
        public Sprite icon;

        #endregion
    }
}
