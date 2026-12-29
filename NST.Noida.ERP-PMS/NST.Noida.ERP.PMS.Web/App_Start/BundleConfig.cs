using System.Web;
using System.Web.Optimization;

namespace NST.Noida.ERP.PMS.Web
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap5").Include(
                        "~/Scripts/bootstrap.bundle.min.js",
                        "~/Scripts/respond.js"
                        ));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.min.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new ScriptBundle("~/bundles/KnockOut").Include(
                      "~/Scripts/knockout-3.5.1.js",
                      "~/Scripts/moment.js",
                      "~/Scripts/knockout.mapping-latest.js"
                     ));

            // only for Kendo - knockout
            bundles.Add(new ScriptBundle("~/bundles/Kendo-Knockout").Include(
                     "~/Scripts/kendo-knockout.js"
                   ));

            // The Kendo js bundle
            bundles.Add(new ScriptBundle("~/bundles/KendoJS").Include(
                    "~/Scripts/KendoJS/2016.2/kendo.web.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.all.min.js",
                    "~/Scripts/KendoJS/2016.2/jszip.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.excel.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.pdf.min.js",
                    "~/Scripts/KendoJS/2016.2/kendo.aspnetmvc.min.js"
                    ));

            // side Scripts
            bundles.Add(new ScriptBundle("~/bundles/Kendo-Grid").Include(
                     "~/Scripts/kendo-grid.js"
                   ));

            // only for validation
            bundles.Add(new ScriptBundle("~/bundles/validation").Include(
                     "~/Scripts/jquery.validationEngine.js",
                     "~/Scripts/languages/jquery.validationEngine-en.js"
                   ));

            // Alertifyjs
            bundles.Add(new ScriptBundle("~/bundles/alertifyjs").Include(
                   "~/Scripts/alertify/alertify.js"
                   ));            

            // only for Project Area
            bundles.Add(new ScriptBundle("~/bundles/Project").Include(
                     "~/Areas/Project/Content/Script/ProjectKOVM.js"
                    ));

            // only for Payment Area
            bundles.Add(new ScriptBundle("~/bundles/ProjectPayment").Include(
                     "~/Areas/Payment/Content/Script/ProjectPaymentKOVM.js"
                    ));

            // only for Project View
            bundles.Add(new ScriptBundle("~/bundles/ProjectView").Include(
                     "~/Areas/Project/Content/Script/ProjectKOVMView.js"
                   ));

            //only for Partial View
            bundles.Add(new ScriptBundle("~/bundles/PartialPMS").Include(
                   "~/Areas/General/Content/ProjectPMSPartialKOVM.js"
                  ));

            //only for Task Partial View
            bundles.Add(new ScriptBundle("~/bundles/TaskPartial").Include(
                   "~/Areas/General/Content/TaskPartialViewKOVM.js"
                  ));

            //only for Payment Partial View
            bundles.Add(new ScriptBundle("~/bundles/PaymentDetailsPartial").Include(
                   "~/Areas/General/Content/PaymentDetailsPartialViewKOVM.js"
                  ));

            //only for Project Closure Partial View
            bundles.Add(new ScriptBundle("~/bundles/ProjectClosurePartial").Include(
                   "~/Areas/General/Content/ProjectClosurePartialViewKOVM.js"
                  ));

            // only for Work Circle
            bundles.Add(new ScriptBundle("~/bundles/WorkCircle").Include(
                     "~/Areas/WorkCircle/Content/Script/WorkCircleKOVM.js"
                    ));
            // only For Home page's Project List dropdownlist
            bundles.Add(new ScriptBundle("~/bundles/Projectlistdropdown").Include(
                   "~/Scripts/ProjectListDropDown.js"
                  ));

            //only Project Overview Page
            bundles.Add(new ScriptBundle("~/bundles/ProjectOverviewPage").Include(
                   "~/Areas/Project/Content/Script/ProjectOverViewKOVM.js"
                  ));

            // only for Project Task
            bundles.Add(new ScriptBundle("~/bundles/ProjectTask").Include(
                     "~/Areas/ProjectTask/Content/Script/ProjectTaskKOVM.js",
                     "~/Areas/ProjectTask/Content/Script/ProjectTaskKOVM_Add.js"
                    ));

            // only for Project Risk
            bundles.Add(new ScriptBundle("~/bundles/ProjectRisk").Include(
                    "~/Areas/ProjectRisk/Content/Script/ProjectRiskKOVM.js"
                   ));

            // only for  Project Closure
            bundles.Add(new ScriptBundle("~/bundles/ProjectClosure").Include(
                   "~/Areas/ProjectClosure/Content/Script/ProjectClosureKOVM.js"
                   ));

            // only for project Milestone
            bundles.Add(new ScriptBundle("~/bundles/PMilestone").Include(
                   "~/Areas/ProjectMilestone/Content/Script/ProjectMilestoneKOVM.js",
                   "~/Areas/ProjectMilestone/Content/Script/ProjectMilestoneTasksKOVM.js"
                   ));

            // only for Project Status
            bundles.Add(new ScriptBundle("~/bundles/ProjectStatus").Include(
                     "~/Areas/ProjectStatus/Content/Script/ProjectStatusKOVM.js"
                    ));

            // only for Project Tentative Variaton
            bundles.Add(new ScriptBundle("~/bundles/TentativeVariation").Include(
                     "~/Areas/Project/Content/Script/TentativeVariationKOVM.js"
                    ));
            // only for Project NegotiationRate
            bundles.Add(new ScriptBundle("~/bundles/NegotiationRate").Include(
                     "~/Areas/Project/Content/Script/NegotiationRateKOVM.js"
                    ));
            

            // only for common
            bundles.Add(new ScriptBundle("~/bundles/commonjs").Include(
                     "~//Scripts/common/common.js"
                    ));

            // only for google chart
            bundles.Add(new ScriptBundle("~/bundles/multiseriesChart").Include(
                     "~//Scripts/common/googleChart.js"
                    ));

            // only for dashboard chart
            bundles.Add(new ScriptBundle("~/bundles/dashboardChart").Include(
                     "~//Scripts/dashboard/dashboard.js"
                    ));
            
            // only for Project Team
            bundles.Add(new ScriptBundle("~/bundles/ProjectTeam").Include(
                    "~/Areas/Project/Content/Script/ProjectTeamKOVM.js"
                ));

            // only for NITRates
            bundles.Add(new ScriptBundle("~/bundles/NITRates").Include(
                    "~/Areas/Project/Content/Script/NITRatesKOVM.js"
                ));

            // only for WorkCodeDetailsKOVM
            bundles.Add(new ScriptBundle("~/bundles/WorkCodeDetails").Include(
                    "~/Areas/Project/Content/Script/WorkCodeDetailsKOVM.js"
                ));

            // only for ContractorDetailsKOVM
            bundles.Add(new ScriptBundle("~/bundles/ContractorDetails").Include(
                    "~/Areas/Project/Content/Script/ContractorDetailsKOVM.js"
                ));

            // only for All Project Remarks
            bundles.Add(new ScriptBundle("~/bundles/AllProjectRemarks").Include(
                    "~/Areas/Project/Content/Script/AllProjectRemarkKOVM.js"
                ));

            bundles.Add(new StyleBundle("~/bundles/viewCSS").Include(
                     "~/Areas/Project/Content/Style/ViewStyle.css"
                    ));

            

            // STYLE BUNDLES//---STARTS -----------------------------------------------------------------------------//STYLES//

            bundles.Add(new StyleBundle("~/Content/stylecss").Include(
                      //  "~/Content/site.css",                    
                      "~/Content/erp.pms.site.css"
                   ));

            bundles.Add(new StyleBundle("~/Content/validation").Include(
                   "~/Content/validationEngine.jquery.css"
                   ));

            bundles.Add(new StyleBundle("~/Content/bootstrapcss").Include(
                  "~/Content/bootstrap.min.css",
                  "~/Content/bootstrap-reboot.min.css"
                 ));

            // STYLE BUNDLES---STARTS

            bundles.Add(new StyleBundle("~/Content/css").Include(
                   //"~/Content/site.css",
                   "~/Content/bootstrap.css",
                   "~/Content/bootstrap-reboot.min.css"
                   
                   ));

            bundles.Add(new StyleBundle("~/Content/Kendostyle").Include(
                   "~/Content/kendo.custom.css",
                   "~/Content/KendoCSS/2016.2/kendo.default.min.css",
                   "~/Content/KendoCSS/2016.2/kendo.common.min.css"
                   //"~/Content/KendoCSS/2016.2/kendo.common-material.min.css",
                   //"~/Content/KendoCSS/2016.2/kendo.material.min.css",
                   // "~/Content/KendoCSS/2016.2/kendo.default.mobile.min.css"

                   ));


            //Alertify Style
            bundles.Add(new StyleBundle("~/Content/alertifyCss").Include(
                   "~/Content/alertify/alertify.css",
                   "~/Content/alertify/default.css",
                   "~/Content/alertify/semantic.css"
                   ));


            bundles.Add(new StyleBundle("~/Content/paymentReportCSS").Include(
                    "~/Areas/Payment/Content/Style/PaymentReport.css"
                 ));
            // only for Report
            bundles.Add(new ScriptBundle("~/bundles/PaymentReport").Include(
                     "~/Areas/Payment/Content/Script/PaymentReport.js"
                    ));

            // Clear all items from the default ignore list to allow minified CSS and JavaScript files to be included in debug mode
            bundles.IgnoreList.Clear();
            // Add back the default ignore list rules sans the ones which affect minified files and debug mode
            bundles.IgnoreList.Ignore("*.intellisense.js");
            bundles.IgnoreList.Ignore("*-vsdoc.js");
            bundles.IgnoreList.Ignore("*.debug.js", OptimizationMode.WhenEnabled);

            bundles.IgnoreList.Clear();
        }
    }
}
