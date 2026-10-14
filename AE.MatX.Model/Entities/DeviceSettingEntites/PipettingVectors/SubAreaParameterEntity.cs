using SqlSugar;

namespace AE.MatX.Model.Entities.DeviceSettingEntites.PipettingVectors
{
    /*****************************************************************************
    ///类名称:    SubAreaParameterEntity
    ///功能描述:  子区域参数表
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 子区域参数表
    /// </summary>
    [SugarTable("SubAreaParameter")]
    public class SubAreaParameterEntity : ICloneable
    {
        /// <summary>
        /// 保存或提供标识
        /// </summary>
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int Id { get; set; }
        /// <summary>
        /// 区域id
        /// </summary>
        [SugarColumn(ColumnDescription = "区域id")]
        public int SubAreaId { get; set; }
        /// <summary>
        /// 总行数
        /// </summary>
        [SugarColumn(ColumnDescription = "总行数")]
        public int RowsCount { get; set; }
        /// <summary>
        /// 总列数
        /// </summary>
        [SugarColumn(ColumnDescription = "总列数")]
        public int ColumnCount { get; set; }
        /// <summary>
        /// 层间距
        /// </summary>
        [SugarColumn(ColumnDescription = "层间距")]
        public float LayerSpacing { get; set; }
        /// <summary>
        /// 总层数
        /// </summary>
        [SugarColumn(ColumnDescription = "总层数")]
        public int LayersCount { get; set; }
        /// <summary>
        /// 行间距
        /// </summary>
        [SugarColumn(ColumnDescription = "行间距")]
        public float RowsSpacing { get; set; }
        /// <summary>
        /// 列间距
        /// </summary>
        [SugarColumn(ColumnDescription = "列间距")]
        public float ColumnSpacing { get; set; }

        /// <summary>
        /// 保存或提供备注
        /// </summary>
        [SugarColumn(ColumnDescription = "备注", IsNullable = true)]
        public string? Remark { get; set; }

        /// <summary>
        /// 根据一个整数点值计算其在网格中的x和y轴偏移量
        /// </summary>
        /// <param name="point">表示点位置的整数</param>
        /// <param name="xOffset">输出参数，表示x轴的偏移量</param>
        /// <param name="yOffset">输出参数，表示y轴的偏移量</param>
        public void GetXYFromPoint(int point, out float xOffset, out float yOffset, bool isVertical = true)
        {
            if (isVertical)
            {
                point = (point - 1) % RowsCount * ColumnCount + (point - 1) / RowsCount + 1;
            }
            // 计算点相对于列的余数，用于确定点在网格中的列位置
            var margin = point % ColumnCount;
            // 初始化列和行的位置值
            int columnPoint = margin;
            int rowPoint = point / ColumnCount;
            // 如果余数为0，说明点正好位于列的末尾，列位置设为列数
            if (margin == 0)
            {
                columnPoint = ColumnCount;
            }
            else
            {
                // 否则，行位置加1
                rowPoint += 1;
            }
            // 计算x轴偏移量
            xOffset = (columnPoint - 1) * ColumnSpacing;
            // 计算y轴偏移量
            yOffset = (rowPoint - 1) * RowsSpacing;
        }
        /// <summary>
        /// 获取垂直方向来源点
        /// </summary>
        /// <param name="layer">层</param>
        /// <param name="zOffset">垂直方向偏移量</param>
        public void GetZFromPoint(int layer, out float zOffset)
        {
            zOffset = (layer - 1) * LayerSpacing;
        }
        /// <summary>
        /// 创建当前对象的浅表副本
        /// </summary>
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
