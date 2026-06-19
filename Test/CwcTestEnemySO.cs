using UnityEngine;

namespace CwcSOManager.Test
{
    /// <summary>
    /// 用于测试 CwcSOManager 功能的临时怪物数据配置类。
    /// </summary>
    [CwcSOManageable("测试/怪物/精英怪")]
    public class CwcTestEnemySO : ScriptableObject
    {
        #region 序列化属性与字段

        [CwcSOColumn("怪物等级", 80f)]
        public int level = 1;

        [CwcSOColumn("基础生命", 80f)]
        public float maxHp = 100f;

        [CwcSOColumn("攻击力", 80f)]
        public float attack = 10f;

        [CwcSOPreview(40f)]
        public Texture2D enemyIcon;

        #endregion
    }
}
