using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.Helper
{
    public static class RazorViewRenderer
    {
        /// <summary>
        /// Renders a partial view to a string asynchronously for use outside of the MVC rendering pipeline.
        /// </summary>
        public static async Task<string> RenderPartialViewToStringAsync(Controller controller, string viewPath, object model)
        {
            if (controller == null)
                throw new ArgumentNullException(nameof(controller));

            if (string.IsNullOrEmpty(viewPath))
                throw new ArgumentNullException(nameof(viewPath));

            // Resolve Razor view engine and temp data provider from DI
            var serviceProvider = controller.HttpContext.RequestServices;
            var razorViewEngine = serviceProvider.GetRequiredService<IRazorViewEngine>();
            var tempDataProvider = serviceProvider.GetRequiredService<ITempDataProvider>();

            controller.ViewData.Model = model;

            await using var writer = new StringWriter();

            var viewResult = razorViewEngine.GetView(executingFilePath: null, viewPath: viewPath, isMainPage: false);

            if (!viewResult.Success)
                throw new FileNotFoundException($"View '{viewPath}' not found. Ensure the path is correct and includes extension if needed.");

            var viewContext = new ViewContext(
                controller.ControllerContext,
                viewResult.View,
                controller.ViewData,
                new TempDataDictionary(controller.HttpContext, tempDataProvider),
                writer,
                new HtmlHelperOptions()
            );

            await viewResult.View.RenderAsync(viewContext);
            return writer.ToString();
        }
    }

}

