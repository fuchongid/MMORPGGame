/// <summary>
/// 协议接口
/// 因为struct不能继承另外的struct，所以只能用接口，不能用类继承
/// 接口不能包含字段，只能使用属性
/// </summary>
/// 

public interface IProto
{
    /// <summary>
    /// 协议ID
    /// </summary>
    ushort ProtoCode { get; }
}
