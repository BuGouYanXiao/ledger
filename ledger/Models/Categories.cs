using System.Collections.Generic;
using System.Windows.Controls;

namespace ledger.Models;

public static class Categories
{
    public static readonly List<string> CostCategories = new()
    {
        "生活用品","野菜","肉","外食","家賃","健康保険料","ガソリン","交通代",
        "電気代","水道料","衣服","靴","ガス","医療","授業料","税金","他"
    };

    public static readonly List<string> IncomeCategories = new()
    {
        "給与","ボーナス","メルカリ", "株利益","ビットコイン","他","還元","給付金","宝くじ"
    };
}
