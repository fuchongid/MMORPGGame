using System;
using UnityEngine;

public class TestMMOMemory : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //int a = 10;
        //byte[] arr = BitConverter.GetBytes(a);

        //for(int i = 0; i < arr.Length; i++)
        //{
        //    Debug.Log(arr[i]);
        //}

        //byte[] arr = new byte[4];
        //arr[0] = 86;
        //arr[1] = 60;
        //arr[2] = 30;
        //arr[3] = 100;
        //int a = BitConverter.ToInt32(arr, 0);
        //Debug.Log("value = " + a);

        //测试数据转换
        Item item = new Item() { Id = 1, Name = "测试" };

        byte[] arr = null;
        //使用using自动释放
        using (MMOMemoryStream ms = new MMOMemoryStream())
        {
            ms.WriteInt(item.Id);
            ms.WriteUTF8String(item.Name);
            //将值转换成byte数组
            arr = ms.ToArray();
        }

        if (arr != null)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Debug.Log(string.Format("{0} = {1}", i, arr[i]));
            }
        }

        Item item2 = new Item();
        using (MMOMemoryStream ms = new MMOMemoryStream(arr))
        {
            item2.Id = ms.ReadInt();
            item2.Name = ms.ReadUTF8String();
        }

        Debug.Log(string.Format("id = {0}  name = {1}", item2.Id, item2.Name));

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

public class Item
{
    public int Id;
    public string Name;
}
