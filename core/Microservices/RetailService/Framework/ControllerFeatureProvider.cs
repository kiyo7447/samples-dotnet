using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Reflection;

namespace RetailService
{
	/// <summary>
	/// 設定のEnabledControllerに書いたコントローラーだけを有効にする。
	/// 設定がないときは、すべてのコントローラーを有効にする。
	/// </summary>
	public class ControllerFeatureProvider : Microsoft.AspNetCore.Mvc.Controllers.ControllerFeatureProvider
	{
		private readonly string[] _enabledControllers;

		public ControllerFeatureProvider(IConfiguration configuration)
		{
			// GetValue<string[]>は配列を読めないため、GetSection().Get<string[]>()を使う。
			_enabledControllers = configuration.GetSection("EnabledController").Get<string[]>();
		}

		protected override bool IsController(TypeInfo typeInfo) =>
			base.IsController(typeInfo)
			&& (_enabledControllers is null
				|| _enabledControllers.Contains(typeInfo.Name, StringComparer.OrdinalIgnoreCase));
	}
}
