using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kouvee_Pet_Shop.contracts;
using Kouvee_Pet_Shop.models;
using Kouvee_Pet_Shop.api;
using Kouvee_Pet_Shop.views;

namespace Kouvee_Pet_Shop.presenters
{
    public class ReportPresenter
    {

        private ReportService ReportService = new ReportService();
        private ReportFormWindow reportFormWindow;
        private MasterReportUS masterReportUS;

        public ReportPresenter(ReportFormWindow reportFormWindow)
        {
            this.reportFormWindow = reportFormWindow;
        }

        public ReportPresenter(MasterReportUS masterReportUS)
        {
            this.masterReportUS = masterReportUS;
        }

        public async Task<String> GetReportMonthlyIncome(DateTime? date)
        {
            return await ReportService.MonthlyIncome(date);
            
        }

        public async Task<String> GetReportYearIncome(DateTime? date)
        {
            return await ReportService.YearIncome(date);

        }

        public async Task<String> GetReportPopularService(DateTime? date)
        {
            return await ReportService.PopularService(date);

        }

        public async Task<String> GetReportPopularProduct(DateTime? date)
        {
            return await ReportService.PopularProduct(date);

        }

        public async Task<String> GetReportProcurementYearIncome(DateTime? date)
        {
            return await ReportService.ProcurementYearIncome(date);

        }

        public async Task<String> GetReportProcurementMonthIncome(DateTime? date)
        {
            return await ReportService.ProcurementMonthIncome(date);

        }



        public void Start()
        {

        }

    }
}
