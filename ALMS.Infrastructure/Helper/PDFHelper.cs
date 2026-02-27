using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ALMS.Infrastructure.Helper
{


    public static class PDFHelper
    {
        private static  IRazorViewEngine _viewEngine;
        private static  ITempDataProvider _tempDataProvider;
        private static IServiceProvider _serviceProvider;


        public static void Configure(IRazorViewEngine viewEngine, ITempDataProvider tempDataProvider, IServiceProvider serviceProvider)
        {
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            _serviceProvider = serviceProvider;
        }

        // Render a partial view to HTML string
        public static async Task<string> RenderViewToStringAsync(Controller controller, string viewPath, object model)
        {
            controller.ViewData.Model = model;

            using var writer = new StringWriter();
            var viewResult = _viewEngine.GetView(null, viewPath, false);

            if (!viewResult.Success)
                throw new FileNotFoundException($"View '{viewPath}' not found.");

            var viewContext = new ViewContext(
                controller.ControllerContext,
                viewResult.View,
                controller.ViewData,
                new TempDataDictionary(controller.HttpContext, _tempDataProvider),
                writer,
                new HtmlHelperOptions()
            );

            await viewResult.View.RenderAsync(viewContext);
            return writer.GetStringBuilder().ToString();
        }

        


    }
}
