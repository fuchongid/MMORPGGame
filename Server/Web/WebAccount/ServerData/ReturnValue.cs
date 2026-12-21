public class ReturnValue<T>
{
    /// <summary>
    /// 错误代码
    /// </summary>
    public bool HasError { get; set; }
    /// <summary>
    /// 错误提示
    /// </summary>
    public string? ErrorMsg { get; set; }
    /// <summary>
    /// 返回的数据
    /// </summary>
    public T? RetData { get; set; }

}
