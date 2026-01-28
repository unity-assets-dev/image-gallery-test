using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

public static class CommonExtensions
{
    /// <summary>
    ///     Cached collection [through for..each] iterations
    /// </summary>
    /// <param name="source">IEnumerable source</param>
    /// <param name="onSelect">Each an element of the source collection</param>
    /// <typeparam name="T">the collection type</typeparam>
    public static void Each<T>(this IEnumerable<T> source, Action<T> onSelect)
    {
        foreach (T item in source.ToArray())
            onSelect?.Invoke(item);
    }
    
    public static void EachNonAlloc<T>(this IEnumerable<T> source, Action<T> onSelect)
    {
        foreach (T item in source)
            onSelect?.Invoke(item);
    }

    /// <summary>
    ///     Cached collection [through for] iterations
    /// </summary>
    /// <param name="source">IEnumerable source</param>
    /// <param name="onSelect">Each an element of the source collection</param>
    /// <typeparam name="T">the collection type</typeparam>
    public static void For<T>(this IEnumerable<T> source, Action<int, T> onSelect)
    {
        var array = source.ToArray();

        for (int index = 0; index < array.Length; index++)
        {
            onSelect?.Invoke(index, array[index]);
        }
    }

    public static bool TryGetAttribute<TAttribute>(this Type type, out TAttribute attribute)
        where TAttribute : Attribute
    {
        attribute = type.GetCustomAttributes(false).OfType<TAttribute>().FirstOrDefault();

        return attribute != null;
    }

    public static T[] JoinWith<T>(this T source, params T[] args)
    {
        List<T> list = new List<T> { source };
        list.AddRange(args);
        return list.ToArray();
    }

    public static bool Intersects(this RectTransform r1, RectTransform r2)
    {
        var corners1 = new Vector3[4];
        var corners2 = new Vector3[4];

        r1.GetWorldCorners(corners1);
        r2.GetWorldCorners(corners2);

        // Создаем Bounds для обоих прямоугольников
        var bounds1 = new Bounds(corners1[0], Vector3.zero);
        var bounds2 = new Bounds(corners2[0], Vector3.zero);

        for (var i = 1; i < 4; i++) {
            bounds1.Encapsulate(corners1[i]);
            bounds2.Encapsulate(corners2[i]);
        }

        return bounds1.Intersects(bounds2);
    }

    
    public static Sprite ToSprite(this Texture2D texture) {
        return Sprite.Create(
            texture,                                    
            new Rect(0.0f, 0.0f, texture.width, texture.height), 
            new Vector2(0.5f, 0.5f),                        
            100.0f                                          
        );
    }
    
    public static string ToCamelCase(this string source) => source.Substring(0, 1).ToLower() + source.Substring(1);
    public static string GetTypeToCall(this object source) => source.GetType().ToString().ToCamelCase();
    
    public static bool IsNullOrEmpty(this string source) => string.IsNullOrEmpty(source);
    
    public static string Serialize(this object source) => source != null? JsonConvert.SerializeObject(source) : "{}";
    public static T Deserialize<T>(this string source) => JsonConvert.DeserializeObject<T>(source);
    public static T Deserialize<T>(this object source) => source.ToString().Deserialize<T>();
}