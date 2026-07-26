using DF.Helios.Integration.BL;
using DF.Helios.Integration.Helios.DTO;
using DF.Helios.Integration.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Graph.DeviceManagement.Reports.GetHistoricalReport;

namespace DF.Helios.JHZ.Automaton
{
    public class TestingWorker : BackgroundService
    {
        private readonly ILogger<TestingWorker> _logger;
        private readonly HeliosRestApiClientService _heliosService;

        public TestingWorker(ILogger<TestingWorker> logger, HeliosRestApiClientService heliosService)
        {
            this._logger = logger;
            this._heliosService = heliosService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            bool wasProcessed = false;
            while (!stoppingToken.IsCancellationRequested)
            {
                if (!wasProcessed)
                {
                    try
                    {
                        string dbName = "Helios002";
                        TabCisZam newEmployee = new TabCisZam();
                        // Personal identity
                        newEmployee.Prijmeni = "Tester";
                        newEmployee.Jmeno = "Karl";
                        newEmployee.DatumNarozeni = new DateTime(1983, 9, 15);
                        newEmployee.MistoNarozeni = "Trutnov";
                        newEmployee.RodneCislo = "830915/3578";
                        newEmployee.Pohlavi = 0;

                        // get all employee numbers and find first free
                        this._logger.LogDebug($"calling http get");
                        var existingEmployes = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabCisZam>>($"api/v1/browses/data/{dbName}/86?select=TabCisZam.Cislo");
                        int counter = 1001;
                        while (existingEmployes.Rows.Select(q => q.Row.PersonalNumber).OrderBy(q => q).Contains(counter))
                        {
                            counter++;
                        }

                        newEmployee.PersonalNumber = counter;
                        this._logger.LogInformation($"Assigned id {counter}");


                        var payload = newEmployee.GetHeliosMappedProperties();
                        var request = new { row = payload };
                        this._logger.LogDebug($"calling http post");
                        await _heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>(
                                $"api/v1/browses/data/{dbName}/86", request);

                        this._logger.LogInformation($"test record created");

                    }
                    catch (Exception ex)
                    {
                        this._logger.LogError(ex, "Failed to create test record");
                    }
                }
                wasProcessed = true;
                await Task.Delay(1000);
            }
        }
    }
}