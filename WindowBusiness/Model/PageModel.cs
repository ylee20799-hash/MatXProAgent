namespace WindowBusiness.Model
{
    /*****************************************************************************
    ///类名称:    PageModel
    ///功能描述:  分页模型类，用于管理分页相关的信息
    ///创建作者:  许飞龙
    ///创建时间:  2026-10-14
    ///修改描述:  补充代码注释
    ///修改作者:  许飞龙
    ///修改日期:  2026-10-14
    ///版权所有(c):四川高熵科技有限公司
    *****************************************************************************/
    /// <summary>
    /// 分页模型类，用于管理分页相关的信息
    /// </summary>
    public class PageModel : BindableBase
    {

        /// <summary>
        /// 初始化 PageModel 实例
        /// </summary>
        public PageModel()
        {
            pageIndex = 1;
            pageSize = 15;
            pageCount = 0;
            total = 0;
        }

        /// <summary>
        /// 初始化 PageModel 实例
        /// </summary>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页显示的记录数</param>
        /// <param name="total">总记录数</param>
        public PageModel(int pageIndex, int pageSize, int total)
        {
            this.pageIndex = pageIndex;
            this.pageSize = pageSize;
            this.total = total;
            this.pageCount = (int)Math.Ceiling((double)total / pageSize);
        }

        #region 属性

        /// <summary>
        /// 保存页面索引
        /// </summary>
        private int pageIndex;
        /// <summary>
        /// 保存页面大小
        /// </summary>
        private int pageSize;
        /// <summary>
        /// 保存页面数量
        /// </summary>
        private int pageCount;
        /// <summary>
        /// 保存总计
        /// </summary>
        private int total;

        /// <summary>
        /// 获取或设置当前页码
        /// </summary>
        public int PageIndex
        {
            get => pageIndex;
            set => SetProperty(ref pageIndex, value);
        }

        /// <summary>
        /// 获取或设置每页显示的记录数
        /// </summary>
        public int PageSize
        {
            get => pageSize;
            set => SetProperty(ref pageSize, value);
        }

        /// <summary>
        /// 获取或设置总页数
        /// </summary>
        public int PageCount
        {
            get => pageCount;
            set => SetProperty(ref pageCount, value);
        }

        /// <summary>
        /// 获取或设置总记录数
        /// </summary>
        public int Total
        {
            get => total;
            set => SetProperty(ref total, value);
        }

        #endregion

        #region 主要函数

        /// <summary>
        /// 计算并更新总页数
        /// </summary>
        public void CalculatePageCount()
        {
            PageCount = (int)Math.Ceiling((double)Total / PageSize);
        }

        /// <summary>
        /// 检查是否为第一页
        /// </summary>
        public bool IsFirstPage => PageIndex <= 1;

        /// <summary>
        /// 检查是否为最后一页
        /// </summary>
        public bool IsLastPage => PageIndex >= PageCount;

        /// <summary>
        /// 获取跳过记录数，用于数据库分页查询
        /// </summary>
        public int Skip => (PageIndex - 1) * PageSize;

        /// <summary>
        /// 获取当前页的起始记录索引（从1开始）
        /// </summary>
        public int StartIndex => Total > 0 ? Skip + 1 : 0;

        /// <summary>
        /// 获取当前页的结束记录索引
        /// </summary>
        public int EndIndex => Math.Min(Skip + PageSize, Total);

        #endregion

    }
}
