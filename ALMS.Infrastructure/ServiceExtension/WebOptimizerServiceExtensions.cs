using Microsoft.Extensions.DependencyInjection;
using WebOptimizer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ALMS.Infrastructure.ServiceExtension
{
    public static class WebOptimizerServiceExtensions
    {

        /// <summary>
        /// Registers WebOptimizer bundles for JS and CSS files.
        /// </summary>
        public static IServiceCollection AddWebOptimizerBundles(this IServiceCollection services)
        {
            services.AddWebOptimizer(pipeline =>
            {
                // ✅ JavaScript Bundles
                pipeline.AddJavaScriptBundle("/js/vendor.js",
                    "~/assets/plugins/respond/respond.min.js",
                     "~/assets/plugins/jquery-ui/jquery-ui-1.10.2.custom.min.js",
                     "~/assets/bootstrap/js/bootstrap.min.js",
                     "~/assets/assets/js/libs/lodash.compat.min.js",
                     "~/assets/html5shiv.js",
                     "~/assets/plugins/touchpunch/jquery.ui.touch-punch.min.js",
                     "~/assets/plugins/event.swipe/jquery.event.move.js",
                     "~/assets/js/libs/breakpoints.js",
                     "~/assets/plugins/respond/respond.min.js",
                     "~/assets/plugins/cookie/jquery.cookie.min.js",
                     "~/assets/plugins/slimscroll/jquery.slimscroll.min.js",
                     "~/assets/plugins/slimscroll/jquery.slimscroll.horizontal.min.js",
                     "~/assets/plugins/flot/excanvas.min.js",
                     "~/assets/plugins/sparkline/jquery.sparkline.min.js",
                     "~/assets/plugins/flot/jquery.flot.min.js",
                     "~/assets/plugins/flot/jquery.flot.tooltip.min.js",
                     "~/assets/plugins/flot/jquery.flot.resize.min.js",
                     "~/assets/plugins/flot/jquery.flot.time.min.js",
                     "~/assets/plugins/flot/jquery.flot.growraf.min.js",
                     "~/assets/plugins/daterangepicker/moment.min.js",
                     "~/assets/plugins/daterangepicker/daterangepicker.js",
                     "~/assets/plugins/fullcalendar/fullcalendar.min.js",
                     "~/assets/plugins/bootstrap-inputmask/jquery.inputmask.min.js",
                    "~/assets/plugins/bootstrap-wysihtml5/wysihtml5.min.js",
                    "~/assets/plugins/bootstrap-wysihtml5/bootstrap-wysihtml5.min.js",
                    "~/assets/plugins/bootstrap-multiselect/bootstrap-multiselect.min.js",
                    "wwwroot/js/jquery.js",
                    "wwwroot/js/bootstrap.js");

                pipeline.AddJavaScriptBundle("/js/app.js",
                    "wwwroot/js/form-handler.js",
                    "~/assets/assets/js/app.js",
                     "~/assets/assets/js/PageCustom.js",
                     "~/assets/assets/js/plugins.js",
                     "~/assets/assets/js/plugins.form-components.js",
                     "~/assets/assets/js/jquery.form.js",
                    "wwwroot/js/site.js");

                // ✅ CSS Bundles
                pipeline.AddCssBundle("/css/styles.css",
                    "wwwroot/css/bootstrap.css",
                    "wwwroot/css/site.css");

                // ✅ Optional: Minify CSS & JS (recommended for production)
                pipeline.MinifyCssFiles();
                pipeline.MinifyJsFiles();
            });

            return services;
        }/// <summary>
         /// Registers WebOptimizer bundles for JS and CSS files.
         /// </summary>
    
    }
}
