using System.Collections;
using Microsoft.AspNetCore.WebUtilities;

namespace Vives.AspNetCore.Extensions
{
	public static class QueryStringExtensions
	{
		public static string AddQueryString(this string queryString, object? queryObject)
		{
			if (queryObject == null)
			{
				return queryString;
			}
			var parameters = queryObject.ToTupleEnumerable();

			foreach (var parameter in parameters)
			{
				queryString = QueryHelpers.AddQueryString(queryString, parameter.Item1, parameter.Item2);
			}

			return queryString;
		}

		public static string AddDictionaryQueryString(this string queryString, IDictionary? queryObject, string propertyName)
		{
			if (queryObject == null)
			{
				return queryString;
			}
			var parameters = queryObject.ToTupleEnumerable(propertyName);

			foreach (var parameter in parameters)
			{
				queryString = QueryHelpers.AddQueryString(queryString, parameter.Item1, parameter.Item2);
			}

			return queryString;
		}

		//private static Dictionary<string, string> GetParameters(this object dictionary)
		//{
		//    var parametersList = dictionary.ToTupleEnumerable();

		//    return parametersList.ToDictionary(pi => pi.Item1, pi => pi.Item2);
		//}

		/// <summary>
		/// Converts an object into a list of Key/Value pairs where the properties are mapped with dot notation.
		/// Example: Outputs ["BetweenDate.From", "2020-01-01 12:30"] when the object has a Between property which has a From DateTime property
		/// Used to build REST API QueryStrings
		/// </summary>
		/// <param name="queryObject"></param>
		/// <param name="propertyName"></param>
		/// <returns></returns>
		public static IEnumerable<Tuple<string, string>> ToTupleEnumerable(this object queryObject, string? propertyName = null)
		{
			var objectType = queryObject.GetType();
			var properties = objectType
				.GetProperties()
				.Where(p => p.GetValue(queryObject, null) != null).ToList();

			foreach (var property in properties)
			{
				var newPropertyName = string.IsNullOrWhiteSpace(propertyName) ? property.Name : $"{propertyName}.{property.Name}";
				var newPropertyValue = property.GetValue(queryObject);

				if (newPropertyValue == null)
				{
					continue;
				}

				var newPropertyValueType = newPropertyValue.GetType();
				//If it is a normal property, use the value as text
				if (newPropertyValueType.IsCustomValueType())
				{
					yield return new Tuple<string, string>(newPropertyName, newPropertyValue.ToFormattedString());
				}
				//If it is a list, make a Tuple for each value to generate "&ids=1&ids=2&ids=3&..."
				else if (newPropertyValueType.IsList())
				{
					var list = (IEnumerable)newPropertyValue;
					foreach (var item in list)
					{
						yield return new Tuple<string, string>(newPropertyName, item.ToFormattedString());
					}
				}
				else if (newPropertyValueType.IsDictionary())
				{
					var dictionary = (IDictionary)newPropertyValue;
					var tupleEnumerable = dictionary.ToTupleEnumerable(newPropertyName);
					foreach (var tuple in tupleEnumerable)
					{
						yield return tuple;
					}
				}
				//If it is something else, traverse all its properties
				else
				{
					var newPropertyTuples = newPropertyValue.ToTupleEnumerable(newPropertyName);
					foreach (var newPropertyTuple in newPropertyTuples)
					{
						yield return newPropertyTuple;
					}
				}
			}
		}

		/// <summary>
		/// Make a Tuple for each value to generate "&amp;name[key1]=1&amp;name[key2]=2&amp;name[key3]=3&amp;..."
		/// </summary>
		/// <param name="dictionary"></param>
		/// <param name="propertyName"></param>
		/// <returns></returns>
		public static IEnumerable<Tuple<string, string>> ToTupleEnumerable(this IDictionary dictionary,
			string propertyName)
		{
			foreach (var key in dictionary.Keys)
			{
				var dictionaryPropertyName = $"{propertyName}[{key}]";
                if (!dictionary.Contains(key))
                {
					continue;
                }
				var dictionaryValue = dictionary[key];
                if (dictionaryValue is null)
                {
					continue;
                }
				yield return new Tuple<string, string>(dictionaryPropertyName, dictionaryValue.ToFormattedString());
			}
		}

		public static bool IsCustomValueType(this Type type)
		{
			return type.IsPrimitive || type.IsValueType || (type == typeof(string));
		}

		public static bool IsList(this Type type)
		{
			return type.IsGenericType &&
				   type.GetGenericTypeDefinition() == typeof(List<>);
		}

		public static bool IsDictionary(this Type type)
		{
			return type.IsGenericType &&
				   type.GetGenericTypeDefinition() == typeof(Dictionary<,>);
		}

		public static string ToFormattedString(this object objectToFormat)
		{
			if (objectToFormat is DateTime dateTimeObject)
			{
				return dateTimeObject.ToString("yyyy-MM-dd HH:mm:ss");
			}

			var formattedString = objectToFormat.ToString();
            if (formattedString is null)
            {
                return string.Empty;
            }

			return formattedString;
        }
	}
}
