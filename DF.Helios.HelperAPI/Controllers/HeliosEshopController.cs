using Microsoft.AspNetCore.Mvc;
using DF.Helios.HelperAPI.DTO;
using Microsoft.Extensions.Options;
using DF.Helios.HelperAPI.Helios.DTO;
using DF.Helios.HelperAPI.BL;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Threading.Tasks;
using DF.Helios.Integration.Services;
using DF.Helios.Integration.Settings;
using DF.Helios.Integration.BL;
using DF.Helios.Integration.Helios.DTO;

namespace DF.Helios.HelperAPI.Controllers
{
    /// <summary>
    /// Controller for handling customer-related operations in Helios.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class HeliosEshopController : ControllerBase
    {
        private readonly ILogger<HeliosEshopController> _logger;
        private readonly HeliosRestApiClientService _heliosService;
        private readonly HeliosApiSettings _settings;

        public HeliosEshopController(
                ILogger<HeliosEshopController> logger,
                HeliosRestApiClientService heliosService,
                IOptions<HeliosApiSettings> settings)
        {
            _logger = logger;
            _heliosService = heliosService;
            _settings = settings.Value;
        }

        /// <summary>
        /// Echoes back the input string provided by the client.
        /// </summary>
        /// <param name="input">The string to be echoed back.</param>
        /// <returns>The same string that was provided as input.</returns>
        [HttpGet("echo")]
        [ProducesResponseType(typeof(string), 200)]
        public IActionResult Echo([FromQuery] string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return BadRequest("Input cannot be null or empty.");
            }

            return Ok(new { echoedValue = input });
        }

        /// <summary>
        /// Test endpoint to list-out all files in invoices shared directory
        /// </summary>
        /// <returns>list of filenames in dir</returns>
        [HttpGet("list-dir")]
        [ProducesResponseType(typeof(List<string>), 200)]
        public IActionResult ListTransferDirectory()
        {
            return Ok(Directory.GetFiles(this._settings.FileBaseUnc).Select(q => Path.GetFileName(q)).ToList());
        }

        /// <summary>
        /// Test endpoint to list-out all files in NP shared directory
        /// </summary>
        /// <returns>list of filenames in dir</returns>
        [HttpGet("list-np-dir")]
        [ProducesResponseType(typeof(List<string>), 200)]
        public IActionResult ListNPTransferDirectory()
        {
            return Ok(Directory.GetFiles(this._settings.FileBaseNPUnc).Select(q => Path.GetFileName(q)).ToList());
        }

        /// <summary>
        /// Delete file from invoices shared directory
        /// </summary>
        /// <param name="fileName">filename to delete</param>
        /// <returns>list of filenames in dir</returns>
        [HttpDelete("delete-file")]
        [ProducesResponseType(200)]
        public IActionResult DeleteFileByName([FromBody] string fileName)
        {
            return this.DeleteFile(Path.Combine(this._settings.FileBaseUnc, fileName));
        }

        /// <summary>
        /// Delete file from NP directory
        /// </summary>
        /// <param name="fileName">filename to delete</param>
        /// <returns>list of filenames in dir</returns>
        [HttpDelete("delete-np-file")]
        [ProducesResponseType(200)]
        public IActionResult DeleteNPFileByName([FromBody] string fileName)
        {
            return this.DeleteFile(Path.Combine(this._settings.FileBaseNPUnc, fileName));
        }

        /// <summary>
        /// Get file by name
        /// </summary>
        /// <param name="filename">filename to get</param>
        /// <returns>binary file data</returns>
        [HttpGet("file/{filename}")]
        [ProducesResponseType(typeof(byte[]), 200)]
        [ProducesResponseType(404)]
        public IActionResult GetFile([FromRoute] string filename)
        {
            return this.GetFileRaw(Path.Combine(this._settings.FileBaseUnc, filename));
        }

        /// <summary>
        /// Get NP file by name
        /// </summary>
        /// <param name="filename">filename to get</param>
        /// <returns>binary file data</returns>
        [HttpGet("npfile/{filename}")]
        [ProducesResponseType(typeof(byte[]), 200)]
        [ProducesResponseType(404)]
        public IActionResult GetNPFile([FromRoute] string filename)
        {
            return this.GetFileRaw(Path.Combine(this._settings.FileBaseNPUnc, filename));
        }



        /// <summary>
        /// Create customer (organization with contact or self-contatct org for non business users) in helios
        /// </summary>
        /// <param name="payload">DTO object with customer data</param>
        /// <response code="200">converting customer (organization) data</response>
        /// <response code="500">If there was an error converting customer</response>
        [HttpPatch("convert-customer")]
        [ProducesResponseType(typeof(UpdateCustomerDto), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> ConvertCustomer2NewEshop([FromBody] CustomerConvertReq payload)
        {
            try
            {
                this._logger.LogInformation($"Payload:Request:convert-customer:{System.Text.Json.JsonSerializer.Serialize(payload, new JsonSerializerOptions() { WriteIndented = false })}");
                return Ok(await this.ChangeCustomer4NewEshop(payload));
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error creating customer");
                return StatusCode(500, $"An error occurred while creating customer\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Create customer (organization with contact or self-contatct org for non business users) in helios
        /// </summary>
        /// <param name="newCustomer">DTO object with customer data</param>
        /// <response code="200">new customer info</response>
        /// <response code="500">If there was an error creating customer</response>
        [HttpPost("customer")]
        [ProducesResponseType(typeof(NewCustomerData), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> CreateCustomer([FromBody] NewCustomerDto newCustomer)
        {
            try
            {
                this._logger.LogInformation($"Payload:Request:CreateCustomer:{System.Text.Json.JsonSerializer.Serialize(newCustomer, new JsonSerializerOptions() { WriteIndented = false })}");

                var id = await this.CreateContact(newCustomer, true, true, null);

                return Ok(id);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error creating customer");
                return StatusCode(500, $"An error occurred while creating customer\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Update customer data in helios
        /// </summary>
        /// <param name="editCustomer">DTO object with customer data</param>
        /// <response code="200">true if update was successful</response>
        /// <response code="500">If there was an error updating customer data</response>
        [HttpPut("customer")]
        [ProducesResponseType(typeof(bool), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> UpdateCustomer([FromBody] UpdateCustomerDto editCustomer)
        {
            try
            {
                this._logger.LogInformation($"Payload:Request:UpdateCustomer:{System.Text.Json.JsonSerializer.Serialize(editCustomer, new JsonSerializerOptions() { WriteIndented = false })}");

                await this.UpdateContact(editCustomer);

                return Ok(true);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error updating customer");
                return StatusCode(500, $"An error occurred while updating customer\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Create order in helios and do next steps with it
        /// </summary>
        /// <param name="newOrder">DTO object with order data</param>
        /// <response code="200">new order id</response>
        /// <response code="500">If there was an error placing order</response>
        [HttpPost("order")]
        [ProducesResponseType(typeof(int), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> PlaceOrder([FromBody] NewOrderDto newOrder)
        {
            try
            {
                this._logger.LogInformation($"Payload:Request:PlaceOrder:{System.Text.Json.JsonSerializer.Serialize(newOrder, new JsonSerializerOptions() { WriteIndented = false })}");

                if (newOrder.CustomerId == null && newOrder.SimplifiedCustomerData == null)
                {
                    return StatusCode(400, $"Both CustomerId neighter SimplifiedCustomerData cannot be null, please provide at least one property");
                }

                //if no customer reference create one
                if (newOrder.SimplifiedCustomerData != null)
                {
                    int deliveryCustomerId = await this.CreateContact(new NewCustomerDto()
                    {
                        BillingAddress = newOrder.ShippingAddress,
                        IsFirm = !string.IsNullOrWhiteSpace(newOrder.SimplifiedCustomerData.FirmName),
                        FirmName = newOrder.SimplifiedCustomerData.FirmName,
                        LastName = newOrder.SimplifiedCustomerData.LastName,
                        FirstName = newOrder.SimplifiedCustomerData.FirstName,
                        DIC = newOrder.SimplifiedCustomerData.DIC,
                        IC = newOrder.SimplifiedCustomerData.IC,
                        Phone = newOrder.SimplifiedCustomerData.Phone,
                        Email = newOrder.SimplifiedCustomerData.Email,
                    }, newOrder.CustomerId == null, true, newOrder.CustomerId);

                    if (newOrder.CustomerId == null) { newOrder.CustomerId = deliveryCustomerId; }
                    newOrder.DeliveryPlaceOrgId = deliveryCustomerId;
                }
                else
                {
                    newOrder.DeliveryPlaceOrgId = newOrder.CustomerId!.Value;
                }

                //todo set contact person


                // precompose line items
                List<Dictionary<string, object>> heliosPayloadOrderLines = [];
                foreach (var orderItem in newOrder.Items)
                {
                    heliosPayloadOrderLines.Add(orderItem.GetHeliosMappedProperties());

                    // add store releated product id
                    var rawdata = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabStavSkladu>>($"api/v1/browses/data/{this._settings.DbName}/965?center={newOrder.Accountant}&select=TabStavSkladu.ID&filter=TabStavSkladu.IDKmenZbozi={orderItem.ProductId}");
                    heliosPayloadOrderLines.Last().Add("TabPohybyZbozi.IDZboSklad", rawdata.Rows.First().Row.ID);
                }

                var request = new
                {
                    row = newOrder.GetHeliosMappedProperties(),
                    rowDetails = new { items = new { count = heliosPayloadOrderLines.Count, rows = heliosPayloadOrderLines.Select(q => new { row = q }) } }
                };

                var resp = await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/25", request);

                this._logger.LogInformation($"helios response - new order id {resp.Id}");

                return Ok(resp.Id);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (HttpRequestException hex)
            {
                this._logger.LogError(hex, $"Error placing order - {hex.HttpRequestError}");
                return StatusCode(400, $"An error occurred while placing the order\n\n{hex.ToString()}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error placing order");
                return StatusCode(500, $"An error occurred while placing the order\n\n{ex.ToString()}");
            }
        }

        // [HttpGet("orders/statuses")]
        // public IActionResult GetOrdersStatuses()
        // {
        //     try
        //     {
        //         return Ok();
        //     }
        //     catch (Exception ex)
        //     {
        //         this._logger.LogError(ex, "Error retrieving order status");
        //         return StatusCode(500, "An error occurred while retrieving the order status.");
        //     }
        // }

        /// <summary>
        /// Get all customers changed in last x days
        /// </summary>
        /// <param name="daysCount">number of days when last change was made</param>
        /// <response code="200">customer id, price level and discount amount</response>
        /// <response code="500">If there was an error aquiring data</response>

        [HttpGet("customer/changes/{daysCount}")]
        [ProducesResponseType(typeof(List<UserChangeDto>), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> GetCustomerChanges([FromRoute] int daysCount)
        {
            try
            {
                var rawdata = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<UserChange>>($"api/v1/browses/data/{this._settings.DbName}/1?select=TabCisOrg.CenovaUroven,TabCisOrg.IDSOZsleva,TabCisOrg.FormaUhrady,TabCisOrg.CisloOrg,TabCisOrg._NPZakazka,TabCisOrg._SouhrnF,TabCisOrg._NP&filter=TabCisOrg._WEB=1 and TabCisOrg.DatZmeny>={DateTime.Now.AddDays(-1 * daysCount):yyyy-MM-dd}");

                return Ok(rawdata.Rows.Select(q => new UserChangeDto()
                {
                    ID = q.Row.OrgId ?? -1,
                    PriceLevel = q.Row.PriceLevel,
                    DiscountId = q.Row.Discount,
                    DefaultPayment = q.Row.DefaultPayment,
                    NPMode = q.Row.NPMode,
                    NPSummaryFlag = q.Row.NPSummaryFlag,
                    NPOrder = q.Row.NPOrder
                }));
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error retrieving data");
                return StatusCode(500, $"Error retrieving data\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Gets stock levels for all products across selected warehouses.
        /// </summary>
        /// <remarks>
        /// Returns a list of products with their stock levels in each warehouse.
        /// </remarks>
        /// <response code="200">Returns the list of stock levels</response>
        /// <response code="500">If there was an error retrieving stock levels</response>

        [HttpGet("stocks")]
        [ProducesResponseType(typeof(List<StockLevelDto>), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> GetStockLevels()
        {
            try
            {
                var data = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabKmenZboziDto>>($"api/v1/browses/data/{this._settings.DbName}/2?select=TabKmenZbozi._ADR,TabKmenZbozi._StavSkladuDispoVydejSKL1,TabKmenZbozi._StavSkladuDispoVydejSKL2,TabKmenZbozi._StavSkladuDispoVydejSKL3&filter=TabKmenZbozi._WebovyPriznak IN (1,2,3,7,8,9)");
                List<StockLevelDto2> result = [];
                foreach (var rawproduct in data.Rows)
                {
                    result.Add(new StockLevelDto2()
                    {
                        ProductId = rawproduct.Row.ID,
                        _StavSkladuDispoVydejSKL1 = rawproduct.Row._StavSkladuDispoVydejSKL1,
                        _StavSkladuDispoVydejSKL2 = rawproduct.Row._StavSkladuDispoVydejSKL2,
                        _StavSkladuDispoVydejSKL3 = rawproduct.Row._StavSkladuDispoVydejSKL3
                    });
                }
                /*var rawdata = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabStavSkladu>>($"api/v1/browses/data/{this._settings.DbName}/67?select=TabStavSkladu.IDKmenZbozi,TabStavSkladu.IDSklad,TabStavSkladu.Mnozstvi&filter=TabStavSkladu.IDSklad IN (100,200,300)");

                List<StockLevelDto> result = new List<StockLevelDto>();
                foreach (var productData in rawdata.Rows.GroupBy(q => q.Row.ProductId))
                {
                    result.Add(new StockLevelDto()
                    {
                        ProductId = productData.Key,
                        StockLevels = string.Join(";", productData.Select(q => $"{q.Row.WarehouseId}:{q.Row.Amount}"))
                    });
                }
                */
                return Ok(result);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error retrieving stock levels");
                return StatusCode(500, $"An error occurred while retrieving stock levels\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Gets order states
        /// </summary>
        /// <remarks>
        /// Returns a list of order states.
        /// </remarks>
        /// <response code="200">Returns the list of order states.</response>
        /// <response code="500">If there was an error retrieving order states</response>

        [HttpGet("orders")]
        [ProducesResponseType(typeof(List<OrderStatus>), 200)]
        [ProducesResponseType(typeof(string), 500)]

        public async Task<IActionResult> GetOrderStates()
        {
            try
            {
                //0=Nezahájeno\r6=Realizováno\r5=K expedici\r7=K řešení/částečně k expedici\r2=Částečně kryto\r8=Částečně kryto/k expedici\r4=Plně kryto\r1=Bez krytí\r3=K řešení/částečně realizováno
                var orderStates = new Dictionary<int, string>
                {
                    { 0, "Nezahájeno" },
                    { 6, "Realizováno" },
                    { 5, "K expedici" },
                    { 7, "K řešení/částečně k expedici" },
                    { 2, "Částečně kryto" },
                    { 8, "Částečně kryto/k expedici" },
                    { 4, "Plně kryto" },
                    { 1, "Bez krytí" },
                    { 3, "K řešení/částečně realizováno" }
                };

                var resp = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabDosleObjH02>>($"api/v1/browses/data/{this._settings.DbName}/959?select=TabDosleObjH02.ExterniCislo,TabDosleObjH02.StavKryti");

                return Ok(resp.Rows.Select(q => new OrderStatus() { EshopOrderId = q.Row.EshopOrderId, OrderID = q.Row.OrderID, OrderStatusCode = orderStates[q.Row.OrderStatusCode] }));
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error retrieving order states");
                return StatusCode(500, $"An error occurred while retrieving order states\n\n{ex.ToString()}");
            }
        }




        /// <summary>
        /// Get all order statuses - requested orders are identified by its eshop number
        /// </summary>
        /// <param name="eshopOrdersIds">list of order ids to get their status</param>
        /// <param name="costCenter">cost center to use in document queries</param>
        /// <returns>Dictionary of eshop id:status</returns>
        /// <response code="200">Returns Dictionary of eshop id:status</response>
        /// <response code="500">If there was an error retrieving order states</response>
        [HttpPost("request-order-states/{costCenter?}")]
        [ProducesResponseType(typeof(Dictionary<string, string>), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> RequestOrderStates([FromBody] List<string> eshopOrdersIds, [FromRoute] string? costCenter = "100")
        {
            try
            {
                Dictionary<string, string> result = new Dictionary<string, string>();
                if (eshopOrdersIds == null || eshopOrdersIds.Count == 0)
                {
                    return Ok(result);
                }

                result = (await this.GenerateOrderStatuses(eshopOrdersIds, costCenter)).ToDictionary(k => k.OrderEshopId, v => v.Status);

                return Ok(result);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error retrieving order states");
                return StatusCode(500, $"An error occurred while retrieving order states\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Get all order statuses - requested orders are identified by its eshop number
        /// </summary>
        /// <param name="eshopOrdersIds">list of order ids to get their status</param>
        /// <param name="costCenter">cost center to use in document queries</param>
        /// <returns>Dictionary of eshop id:status</returns>
        /// <response code="200">Returns Dictionary of eshop id:status</response>
        /// <response code="500">If there was an error retrieving order states</response>
        [HttpPost("request-order-states2/{costCenter?}")]
        [ProducesResponseType(typeof(Dictionary<string, OrderInfo>), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> RequestOrderStatesWithExpDate([FromBody] List<string> eshopOrdersIds, [FromRoute] string? costCenter = "100")
        {
            try
            {
                Dictionary<string, OrderInfo> result = new Dictionary<string, OrderInfo>();
                if (eshopOrdersIds == null || eshopOrdersIds.Count == 0)
                {
                    return Ok(result);
                }

                result = (await this.GenerateOrderStatuses(eshopOrdersIds, costCenter)).ToDictionary(k => k.OrderEshopId, v => v);

                return Ok(result);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error retrieving order states (request-order-states2)");
                return StatusCode(500, $"An error occurred while retrieving order states (request-order-states2)\n\n{ex.ToString()}");
            }
        }

        private async Task<List<OrderInfo>> GenerateOrderStatuses(List<string> eshopOrdersIds, string costCenter)
        {
            List<OrderInfo> result = new List<OrderInfo>();

            //get period info
            var periods = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabObdobi>>($"api/v1/browses/data/{this._settings.DbName}/72?filter=TabObdobi.DatumUzaverky is null");
            this._logger.LogInformation($"Obdobi [{periods.Count}]: {string.Join(",", periods.Rows.Select(q => q.Row.ID))}");

            List<TabDokladyZbozi> eps = new List<TabDokladyZbozi>();
            List<TabDokladyZbozi> expeditions = new List<TabDokladyZbozi>();
            List<TabDokladyZbozi> invoices = new List<TabDokladyZbozi>();

            foreach (int periodId in periods.Rows.Select(q => q.Row.ID))
            {
                //get all eps in period
                var resp = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabDokladyZbozi>>($"api/v1/browses/data/{this._settings.DbName}/25?center={costCenter}&period={periodId}&select=TabDokladyZbozi.TerminDodavkyVydej,TabDokladyZbozi.NavaznaObjednavka,TabDokladyZbozi.PopisDodavky&filter=TabDokladyZbozi.NavaznaObjednavka in ({string.Join(",", eshopOrdersIds.Select(q => $"'{q}'"))})");
                eps.AddRange(resp.Rows.Select(q => q.Row));

                //get all expeditions documents
                var expedictionsDocs = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabDokladyZbozi>>($"api/v1/browses/data/{this._settings.DbName}/18?center={costCenter}&period={periodId}&select=TabDokladyZbozi.TerminDodavkyVydej,TabDokladyZbozi.NavaznaObjednavka,TabDokladyZbozi.PopisDodavky&filter=TabDokladyZbozi.NavaznaObjednavka in ({string.Join(",", eshopOrdersIds.Select(q => $"'{q}'"))})");
                expeditions.AddRange(expedictionsDocs.Rows.Select(q => q.Row));

                //now get all invoices in period
                var relatedInvoices = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabDokladyZbozi>>($"api/v1/browses/data/{this._settings.DbName}/29?period={periodId}&select=TabDokladyZbozi.NavaznaObjednavka&filter=TabDokladyZbozi.NavaznaObjednavka in ({string.Join(",", eshopOrdersIds.Select(q => $"'{q}'"))})");
                invoices.AddRange(relatedInvoices.Rows.Select(q => q.Row));

            }
            foreach (var orderNumber in eshopOrdersIds)
            {
                if (invoices.Any(q => q.EshopOrderId == orderNumber))
                {
                    var exp = eps.FirstOrDefault(q => q.EshopOrderId == orderNumber);
                    DateTime? ed = null;
                    if (exp != null)
                    {
                        if (!string.IsNullOrWhiteSpace(exp.DeliveryDateRaw))
                        {
                            var dto = DateTimeOffset.Parse(exp.DeliveryDateRaw);
                            ed = dto.LocalDateTime.Date;
                        }
                    }
                    result.Add(new OrderInfo() { OrderEshopId = orderNumber, Status = "Vyřízená", ExpeditionDate = ed });
                }
                else
                {
                    var ep = eps.FirstOrDefault(q => q.EshopOrderId == orderNumber);
                    var expdoc = expeditions.FirstOrDefault(q => q.EshopOrderId == orderNumber);
                    //this._logger.LogInformation($"expdoc:{System.Text.Json.JsonSerializer.Serialize(expdoc)}");
                    if (ep == null)
                    {
                        result.Add(new OrderInfo() { OrderEshopId = orderNumber, Status = "ONF", ExpeditionDate = null });
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(ep.Description))
                        {
                            result.Add(new OrderInfo() { OrderEshopId = orderNumber, Status = "Storno", ExpeditionDate = null });
                        }
                        else if (expdoc != null && !string.IsNullOrWhiteSpace(expdoc.DeliveryDateRaw))
                        {
                            //EP a máme datum dodávky-> Expedováno pokud je datum shodný a větší, bude expedování pokud datum -1                            
                            var dto = DateTimeOffset.Parse(expdoc.DeliveryDateRaw);
                            if (dto.LocalDateTime.Date <= DateTime.Now.Date)
                            {
                                result.Add(new OrderInfo() { OrderEshopId = orderNumber, Status = "Expedováno", ExpeditionDate = dto.LocalDateTime.Date });

                            }
                            else if (dto.LocalDateTime.Date == DateTime.Now.Date.AddDays(1))
                            {
                                result.Add(new OrderInfo() { OrderEshopId = orderNumber, Status = "Bude Expedováno", ExpeditionDate = dto.LocalDateTime.Date });
                            }
                            else
                            {
                                result.Add(new OrderInfo() { OrderEshopId = orderNumber, Status = "Připraveno k expedici", ExpeditionDate = dto.LocalDateTime.Date });
                            }
                        }
                        else
                        {
                            result.Add(new OrderInfo() { OrderEshopId = orderNumber, Status = "Vyřizuje se", ExpeditionDate = null });
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Do order storno on helios side
        /// </summary>
        /// <param name="payload">dto with request data - eshop order id and paid flag</param>
        /// <returns>http 200 when operation succeed, http 500 otherwise</returns>
        [HttpPut("order-storno")]
        [ProducesResponseType(200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> StornoOrder([FromBody] StornoRequest payload)
        {
            try
            {
                if (payload == null) { return StatusCode(400, "Payload not provided"); }
                if (string.IsNullOrWhiteSpace(payload.EshopID)) { return StatusCode(400, "EshopID is mandatory attribute"); }
                try
                {
                    return StatusCode(500, $"Order storno for {payload.EshopID} failed - not implemented yet");
                    //return Ok();
                }
                catch (Exception ex)
                {
                    this._logger.LogError(ex, $"Order storno for {payload.EshopID} failed - {ex.Message}");
                    return StatusCode(500, $"Order storno for {payload.EshopID} failed - {ex.Message}");
                }
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error setting order storno state");
                return StatusCode(500, $"An error occurred while setting order storno state\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Get category tree
        /// </summary>
        /// <remarks>
        /// Returns a list categories and sub categories
        /// </remarks>
        /// <response code="200">Returns the list of categories and sub categories</response>
        /// <response code="500">If there was an error retrieving categories and sub categories</response>

        [HttpGet("categories")]
        [ProducesResponseType(typeof(List<Category>), 200)]
        [ProducesResponseType(typeof(string), 500)]

        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var rawdata = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabSortiment>>($"api/v1/browses/data/{this._settings.DbName}/776?select=TabSortiment.IDNadrazene,TabSortiment.K1,TabSortiment.K2,TabSortiment.K3,TabSortiment.K4,TabSortiment.K5,TabSortiment.Nazev&filter=TabSortiment.Nazev NOT LIKE 'X %'");

                List<Category> result = [];
                foreach (var toplevel in rawdata.Rows.Where(q => q.Row.ParentId == null))
                {
                    Category parent = new Category()
                    {
                        Depth = toplevel.Row.ToDepth(),
                        ID = toplevel.Row.ID,
                        K1 = toplevel.Row.K1,
                        K2 = toplevel.Row.K2,
                        K3 = toplevel.Row.K3,
                        K4 = toplevel.Row.K4,
                        K5 = toplevel.Row.K5,
                        Name = toplevel.Row.Name,
                        Subcategories = []
                    };

                    parent.Subcategories = this.GetDirectChilderns(toplevel.Row.ID, ref rawdata);

                    result.Add(parent);
                }

                return Ok(result);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error retrieving categories");
                return StatusCode(500, $"An error occurred while retrieving categories\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Tree traversal to create category tree
        /// </summary>
        /// <param name="myId">my id - parent for childern</param>
        /// <param name="rawData">category collection</param>
        /// <returns>all child categories and its childerns</returns>
        private List<Category> GetDirectChilderns(int myId, ref HeliosListResponseDto<TabSortiment> rawData)
        {
            List<Category> result = [];
            foreach (var toplevel in rawData.Rows.Where(q => q.Row.ParentId == myId))
            {
                Category parent = new Category()
                {
                    Depth = toplevel.Row.ToDepth(),
                    ID = toplevel.Row.ID,
                    K1 = toplevel.Row.K1,
                    K2 = toplevel.Row.K2,
                    K3 = toplevel.Row.K3,
                    K4 = toplevel.Row.K4,
                    K5 = toplevel.Row.K5,
                    Name = toplevel.Row.Name,
                    ParentCategoryID = myId,
                    Subcategories = []
                };

                parent.Subcategories = this.GetDirectChilderns(toplevel.Row.ID, ref rawData);

                result.Add(parent);
            }
            return result;
        }

        /// <summary>
        /// Gets whole sale catalog - all products to offer on eshop
        /// </summary>
        /// <remarks>
        /// Returns a list of products with all metadata and related info like prices, related products and so...
        /// </remarks>
        /// <response code="200">Returns the list of products to offer to customer</response>
        /// <response code="500">If there was an error retrieving products</response>

        [HttpGet("products")]
        [ProducesResponseType(typeof(List<EshopProduct>), 200)]
        [ProducesResponseType(typeof(string), 500)]
        public async Task<IActionResult> GetCatalog()
        {
            try
            {
                //first create very basic list of products and convert it into our dto
                //var data = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabKmenZboziDto>>($"api/v1/browses/data/{this._settings.DbName}/2?select=TabKmenZbozi.SkupZbo,TabKmenZbozi._GaranceCeny, TabKmenZbozi.RegCis, TabKmenZbozi.Nazev1, TabKmenZbozi.SKP, TabKmenZbozi.Poznamka, TabKmenZbozi.MJEvidence, TabKmenZbozi.SazbaDPHAktVystup, TabKmenZbozi.Hmotnost, TabKmenZbozi.Objem, TabKmenZbozi.Vyska, TabKmenZbozi.Sirka, TabKmenZbozi.Hloubka, TabKmenZbozi.DatZmeny, TabKmenZbozi.IdSortiment, TabKmenZbozi.Vyrobce, TabKmenZbozi._WebovyPriznak, TabKmenZbozi.Minimum_Odberatel, TabKmenZbozi.Minimum_Baleni_Dodavatel, TabKmenZbozi._VOCBasic, TabKmenZbozi._VOCBronze, TabKmenZbozi._VOCGold, TabKmenZbozi._VOCSilver, TabKmenZbozi._Priorita, TabKmenZbozi._CeskyVyrobek, TabKmenZbozi._Eco, TabKmenZbozi._Novinka,TabKmenZbozi._Doporucujeme, TabKmenZbozi._Vyprodej, TabKmenZbozi._ExckluzivneUNas, TabKmenZbozi._PouzeNaICO, TabKmenZbozi._GHS01, TabKmenZbozi._GHS02, TabKmenZbozi._GHS03, TabKmenZbozi._GHS04, TabKmenZbozi._GHS05, TabKmenZbozi._GHS06, TabKmenZbozi._GHS07, TabKmenZbozi._GHS08, TabKmenZbozi._GHS09, TabKmenZbozi._Doprava, TabKmenZbozi._Znacka, TabKmenZbozi.PocetBaleniVeVrstve, TabKmenZbozi._ProdejPoBalenich, TabKmenZbozi._SkladoveDostupnosti,TabKmenZbozi._ADR,TabKmenZbozi._TermSlevaSilver,TabKmenZbozi._TermSlevaGold,TabKmenZbozi._TermSlevaBronze,TabKmenZbozi._TermSlevaBasic,TabKmenZbozi._MOC&filter=TabKmenZbozi._WebovyPriznak IN (1,2,3,7,8,9)");
                var data = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabKmenZboziDto>>($"api/v1/browses/data/{this._settings.DbName}/2?select={typeof(TabKmenZboziDto).ToSelectParamsFromJsonPropertyName()}&filter=TabKmenZbozi._WebovyPriznak IN (1,2,3,7,8,9)");
                var result = data.Rows.Select(q => q.Row.ToEshopProduct()).ToList();

                // prices
                // first get price levels
                try
                {
                    var priceLevels = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabCisNC>>($"api/v1/browses/data/{this._settings.DbName}/51?select=TabCisNC.Nazev,TabCisNC.CenovaUroven");
                    var heliosPrices = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabNC>>($"api/v1/browses/data/{this._settings.DbName}/50?select=TabNC.CenovaUroven,TabNC.IDKmenZbozi,TabNC.CenaKC,TabNC.BezDPH");

                    //temporary discounts
                    List<TemporaryPricesDto> tempDiscounts = new List<TemporaryPricesDto>();
                    var temporaryDiscountsDefinitions = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabTerminSlevy>>($"api/v1/browses/data/{this._settings.DbName}/610?select=TabTerminSlevy.UpravaCeny&filter=TabTerminSlevy.PlatnaCena=1");
                    if (temporaryDiscountsDefinitions != null && temporaryDiscountsDefinitions.Count > 0)
                    {
                        var temporaryDiscountsAssingments = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabNCTermin>>($"api/v1/browses/data/{this._settings.DbName}/hvw_TabNCTermin?select=hvw_TabNCTermin.IDNC,hvw_TabNCTermin.IDTS&filter=hvw_TabNCTermin.IDTS IN ({string.Join(",", temporaryDiscountsDefinitions.Rows.Select(q => q.Row.ID))})");
                        if (temporaryDiscountsAssingments.Rows != null && temporaryDiscountsAssingments.Rows.Count > 0)
                        {
                            foreach (var assignment in temporaryDiscountsAssingments.Rows)
                            {
                                var discountValue = temporaryDiscountsDefinitions.Rows.FirstOrDefault(q => q.Row.ID == assignment.Row.DiscountDefinitionId);
                                if (discountValue != null)
                                {
                                    tempDiscounts.Add(new TemporaryPricesDto()
                                    {
                                        Discount = discountValue.Row.DiscountPercent,
                                        PriceLevelId = assignment.Row.PriceLevelId
                                    });
                                }
                            }
                        }
                    }

                    // another discounts
                    var anotherDiscounts = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabSOZNaSlevy>>($"api/v1/browses/data/{this._settings.DbName}/768?select={typeof(TabSOZNaSlevy).ToSelectParamsFromJsonPropertyName()}");

                    HeliosListResponseDto<TabSozNa> discounts;
                    //discounts
                    try
                    {
                        discounts = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabSozNa>>($"api/v1/browses/data/{this._settings.DbName}/46?select=TabSozNa.CenovaUroven,TabSozNa.IDKmenZbo,TabSozNa.IDSoz");

                        foreach (var discount in discounts.Rows)
                        {
                            var parent = result.FirstOrDefault(q => q.ID == discount.Row.IDKmenZbo);
                            if (parent != null)
                            {
                                decimal? discountAmount = null;
                                var relatedAnotherDiscount = anotherDiscounts.Rows.FirstOrDefault(q => q.Row.IDParent == discount.Row.ID);
                                if (relatedAnotherDiscount != null)
                                {
                                    discountAmount = relatedAnotherDiscount.Row.DiscountValue;
                                }
                                if (!(discount.Row.CenovaUroven == null && discountAmount == null))
                                {
                                    parent.Discounts.Add(new ProductDiscount()
                                    {
                                        DiscountId = discount.Row.IDSoz,
                                        PriceLevelId = discount.Row.CenovaUroven,
                                        DiscountAmount = discountAmount
                                    });
                                }
                            }
                        }
                    }
                    catch (HeliosAuthException) { throw; }
                    catch (Exception ex)
                    {
                        this._logger.LogError(ex, "Product discounts composition failed");
                        throw new Exception("Product discounts composition failed", ex);
                    }



                    foreach (var productPrices in heliosPrices.Rows.GroupBy(q => q.Row.ProductBaseId))
                    {
                        var parent = result.FirstOrDefault(q => q.ID == productPrices.Key);
                        if (parent != null)
                        {
                            // we have reference to product of interest - other can be ignored
                            List<PriceDto> prices = [];
                            foreach (var singlePrice in productPrices)
                            {
                                prices.Add(new PriceDto()
                                {
                                    ID = priceLevels.Rows.First(q => q.Row.PriceLevelID == singlePrice.Row.PriceLevelId).Row.ID,
                                    PriceCZK = singlePrice.Row.PriceCZK,
                                    PriceWithoutVAT = singlePrice.Row.VatInfo,
                                    PriceLevelID = singlePrice.Row.PriceLevelId,
                                    PriceLevelName = priceLevels.Rows.First(q => q.Row.PriceLevelID == singlePrice.Row.PriceLevelId).Row.PriceLevelName,
                                    TemporaryPrices = tempDiscounts.Where(q => q.PriceLevelId == singlePrice.Row.ID).ToList()
                                });
                            }
                            parent.Prices = prices;

                        }
                    }
                }
                catch (HeliosAuthException) { throw; }
                catch (Exception ex)
                {
                    this._logger.LogError(ex, "Product prices composition failed");
                    throw new Exception("Product prices composition failed", ex);
                }


                //add parameters
                // first get param dictionary
                var paramDictionaryRaw = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<HVW_ANStParametryKmenovKarty>>($"api/v1/browses/data/{this._settings.DbName}/hvw_ANStParametryKmenovKarty?select=hvw_ANStParametryKmenovKarty.Parametr");
                Dictionary<int, string> parametersCatalog = paramDictionaryRaw.Rows.ToDictionary(k => k.Row.ID, v => v.Row.Parametr ?? "");

                // now get all params
                var allParametersRelations = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<HVW_ANStPrirazeniParametruKmenovychK>>($"api/v1/browses/data/{this._settings.DbName}/hvw_ANStPrirazeniParametruKmenovychK?select=hvw_ANStPrirazeniParametruKmenovychK.IDKmenZbozi,hvw_ANStPrirazeniParametruKmenovychK.IDParametr,hvw_ANStPrirazeniParametruKmenovychK.Cislo,hvw_ANStPrirazeniParametruKmenovychK.Text,hvw_ANStPrirazeniParametruKmenovychK.MJ,hvw_ANStPrirazeniParametruKmenovychK.AnoNe");

                //alternative by param
                Dictionary<int, List<ParameterReferences_hvw_ANStVarianty>> parameterVariants = [];
                try
                {
                    var variantsHeliosList = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<ParameterReferences_hvw_ANStVarianty>>($"api/v1/browses/data/{this._settings.DbName}/hvw_ANStVarianty?select=hvw_ANStVarianty.vyssi,hvw_ANStVarianty.nizsi,hvw_ANStVarianty.IDParametr");
                    parameterVariants = variantsHeliosList.Rows.GroupBy(q => q.Row.ParameterId).ToDictionary(k => k.Key ?? -1, v => v.Select(q => q.Row).ToList());
                }
                catch (HeliosAuthException) { throw; }
                catch (Exception ex)
                {
                    this._logger.LogError(ex, "Product variants by param get failed");
                    throw new Exception("Product variants by param get failed", ex);
                }

                // asociate values to parent product
                foreach (var productParameters in allParametersRelations.Rows.GroupBy(q => q.Row.ProductId))
                {
                    var parent = result.FirstOrDefault(q => q.ID == productParameters.Key);
                    if (parent != null)
                    {
                        // we have reference to product of interest - other can be ignored
                        List<Parameter> parameters = [];
                        foreach (var singleParam in productParameters)
                        {
                            var variants = parameterVariants.ContainsKey(singleParam.Row.ParametrId) ?
                                                parameterVariants[singleParam.Row.ParametrId]
                                                    .Where(q => q.HigherProductId == parent.ID)
                                                    .Select(q => new ProductRelation() { HigherVariant = q.HigherProductId, LowerVariant = q.LowerProductId })
                                            : [];
                            parameters.Add(new Parameter()
                            {
                                AnoNe = singleParam.Row.AnoNe,
                                Cislo = singleParam.Row.Cislo,
                                MJ = singleParam.Row.MJ,
                                Name = parametersCatalog[singleParam.Row.ParametrId],
                                ParametrId = singleParam.Row.ParametrId,
                                ProductId = productParameters.Key,
                                Text = singleParam.Row.Text,
                                Variants = variants.ToList()
                            });
                        }
                        parent.Parameters = parameters;
                    }
                }

                //now add alternatives - download all and reference by id in all used products
                try
                {
                    var alternativesHeliosList = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<ProductReferencesHigherLower_hvw_ANStPribuzneProdukty>>($"api/v1/browses/data/{this._settings.DbName}/hvw_ANStPribuzneProdukty?select=hvw_ANStPribuzneProdukty.vyssi,hvw_ANStPribuzneProdukty.nizsi");
                    foreach (var alternativeItem in alternativesHeliosList.Rows)
                    {
                        var parent = result.FirstOrDefault(q => q.ID == alternativeItem.Row.HigherProductId);
                        if (parent != null)
                        {
                            parent.Alternatives.Add(new ProductRelation()
                            {
                                HigherVariant = alternativeItem.Row.HigherProductId,
                                LowerVariant = alternativeItem.Row.LowerProductId
                            });
                        }

                        parent = result.FirstOrDefault(q => q.ID == alternativeItem.Row.LowerProductId);
                        if (parent != null)
                        {
                            parent.Alternatives.Add(new ProductRelation()
                            {
                                HigherVariant = alternativeItem.Row.HigherProductId,
                                LowerVariant = alternativeItem.Row.LowerProductId
                            });
                        }
                    }
                }
                catch (HeliosAuthException) { throw; }
                catch (Exception ex)
                {
                    this._logger.LogError(ex, "Alternative product composition failed");
                    throw new Exception("Alternative product composition failed", ex);
                }

                //now add related - download all and reference by id in all used products
                try
                {
                    var relatedHeliosList = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<ProductReferencesHigherLower_hvw_ANStSouvisejiciProdukty>>($"api/v1/browses/data/{this._settings.DbName}/hvw_ANStSouvisejiciProdukty?select=hvw_ANStSouvisejiciProdukty.vyssi,hvw_ANStSouvisejiciProdukty.nizsi");
                    foreach (var relativeItem in relatedHeliosList.Rows)
                    {
                        var parent = result.FirstOrDefault(q => q.ID == relativeItem.Row.HigherProductId);
                        if (parent != null)
                        {
                            // we have reference to product of interest - other can be ignored
                            parent.RelatedProducts.Add(new ProductRelation()
                            {
                                HigherVariant = relativeItem.Row.HigherProductId,
                                LowerVariant = relativeItem.Row.LowerProductId
                            });
                        }

                        parent = result.FirstOrDefault(q => q.ID == relativeItem.Row.LowerProductId);
                        if (parent != null)
                        {
                            // we have reference to product of interest - other can be ignored
                            parent.RelatedProducts.Add(new ProductRelation()
                            {
                                HigherVariant = relativeItem.Row.HigherProductId,
                                LowerVariant = relativeItem.Row.LowerProductId
                            });
                        }
                    }
                }
                catch (HeliosAuthException) { throw; }
                catch (Exception ex)
                {
                    this._logger.LogError(ex, "Relative product composition failed");
                    throw new Exception("Relative product composition failed", ex);
                }




                return Ok(result);
            }
            catch (HeliosAuthException hex)
            {
                this._logger.LogError(hex, hex.Message);
                return StatusCode(502, $"Auth error with helios API - {hex.Message}");
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error retrieving catalog");
                return StatusCode(500, $"An error occurred while retrieving the catalog\n\n{ex.ToString()}");
            }
        }

        /// <summary>
        /// Method for updating contact
        /// </summary>
        /// <param name="editedCustomerData">DTO object with customer data</param>
        /// <returns>id of master organization unit</returns>
        private async Task UpdateContact(UpdateCustomerDto editedCustomerData)
        {
            Dictionary<string, object> newOrgPayload = new Dictionary<string, object>
                {
                    { "TabCisOrg.ICO", editedCustomerData.IC??"" },
                    { "TabCisOrg.DIC", editedCustomerData.DIC??"" },
                    { "TabCisOrg.Nazev", editedCustomerData.IsFirm? editedCustomerData.FirmName??"" : string.Join(" ",new string[]{editedCustomerData.TitleBefore??"",editedCustomerData.FirstName??"",editedCustomerData.LastName??"",editedCustomerData.TitleAfter??""}) },
                    { "TabCisOrg.Misto", editedCustomerData.BillingAddress.City },
                    { "TabCisOrg.Ulice", editedCustomerData.BillingAddress.Street},
                    { "TabCisOrg.PopCislo", editedCustomerData.BillingAddress.BuildingNumber },
                    { "TabCisOrg.OrCislo", editedCustomerData.BillingAddress.OrientationNumber },
                    { "TabCisOrg.PSC", editedCustomerData.BillingAddress.ZIP },
                    { "TabCisOrg.Poznamka", editedCustomerData.Note },
                    { "TabCisOrg._NP", editedCustomerData.NPMode },
                    { "TabCisOrg._NPZakazka", editedCustomerData.NPOrder },
                    { "TabCisOrg._SouhrnF", editedCustomerData.NPSummaryFlag }
                };

            //first get sysid by ordid
            var results = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabCisOrg>>($"api/v1/browses/data/{this._settings.DbName}/1?filter=TabCisOrg.CisloOrg={editedCustomerData.OrganizationId}");
            this._logger.LogInformation($"UpdateContact:rows for orgid: {results.Count}");

            var request = new
            {
                row = newOrgPayload
            };
            await this._heliosService.PutToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/1/{results.Rows.First().Row.ID}", request);

            //get all 116 recs
            var resultFrom116 = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<TabKontakty>>($"api/v1/browses/data/{this._settings.DbName}/116?select=TabKontakty.Druh&filter=TabKontakty.IDOrg={results.Rows.First().Row.ID}");
            this._logger.LogInformation($"UpdateContact:rows for contacts 116: {resultFrom116.Count}");

            //forst email - test if we already have or create new
            if (resultFrom116.Rows.Any(q => q.Row.ContactType == 6))
            {
                Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.Spojeni",editedCustomerData.Email??""},
                    };
                request = new
                {
                    row = newDeliveryOrgPayload
                };
                await this._heliosService.PutToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116/{resultFrom116.Rows.First(q => q.Row.ContactType == 6).Row.ID}", request);
            }
            else
            {
                // setup phone and mail, login
                if (!string.IsNullOrWhiteSpace(editedCustomerData.Email))
                {
                    Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",results.Rows.First().Row.ID},
                        {"TabKontakty.Spojeni",editedCustomerData.Email},
                        {"TabKontakty.Druh",6}
                    };
                    request = new
                    {
                        row = newDeliveryOrgPayload
                    };
                    await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);
                }
            }

            if (resultFrom116.Rows.Any(q => q.Row.ContactType == 2))
            {
                Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.Spojeni",editedCustomerData.Phone??""},
                    };
                request = new
                {
                    row = newDeliveryOrgPayload
                };
                await this._heliosService.PutToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116/{resultFrom116.Rows.First(q => q.Row.ContactType == 2).Row.ID}", request);
            }
            else
            {

                if (!string.IsNullOrWhiteSpace(editedCustomerData.Phone))
                {
                    Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",results.Rows.First().Row.ID},
                        {"TabKontakty.Spojeni",editedCustomerData.Phone},
                        {"TabKontakty.Druh",2}
                    };
                    request = new
                    {
                        row = newDeliveryOrgPayload
                    };
                    await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);

                }
            }
            /*
            //get cislo
            var data = await this._heliosService.CallProtectedApiAsync<HeliosListRowResponseDto<TabCisOrg>>($"api/v1/browses/data/{this._settings.DbName}/1/{newMasterOrg.Id}?select=TabCisOrg.CisloOrg");

            //create contact person
            if (!string.IsNullOrWhiteSpace(editedCustomerData.FirstName) && !string.IsNullOrWhiteSpace(editedCustomerData.LastName))
            {
                Dictionary<string, object> newContact = new Dictionary<string, object>()
                    {
                        {"TabCisKOs.Jmeno",editedCustomerData.FirstName},
                        {"TabCisKOs.Prijmeni",editedCustomerData.LastName},
                        {"TabCisKOs.TitulPred",editedCustomerData.TitleBefore??""},
                        {"TabCisKOs.TitulZa",editedCustomerData.TitleAfter??""}

                    };
                request = new
                {
                    row = newContact
                };
                var contactId = await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/115", request);

                Dictionary<string, object> contactRealation = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",data.Row.ID},
                        {"TabKontakty.IDCisKOs",contactId.Id}
                    };
                request = new
                {
                    row = contactRealation
                };
                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);
            }
            else
            {
                this._logger.LogWarning($"Cannot create contact for {newMasterOrg.Id}[{data.Row.OrgId}] - missing first or last name");
            }
            */
        }

        /// <summary>
        /// Method updates organisation - sets _WEB and login
        /// </summary>
        /// <param name="convertReq">new login and org id</param>
        /// <returns>id of master organization unit</returns>
        private async Task<UpdateCustomerDto> ChangeCustomer4NewEshop(CustomerConvertReq convertReq)
        {
            Dictionary<string, object> newOrgPayload = new Dictionary<string, object>
                {
                    { "TabCisOrg._WEB", true }
                };

            //first get sysid by ordid
            var results = await this._heliosService.CallProtectedApiAsync<HeliosListResponseDto<UserChange>>($"api/v1/browses/data/{this._settings.DbName}/1?select={typeof(UserChange).ToSelectParamsFromJsonPropertyName()}&filter=TabCisOrg.CisloOrg={convertReq.OrganizationId}");
            this._logger.LogInformation($"ChangeCustomer4NewEshop:rows for orgid: {results.Count}");

            var request = new
            {
                row = newOrgPayload
            };
            await this._heliosService.PutToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/1/{results.Rows.First().Row.ID}", request);

            if (!string.IsNullOrWhiteSpace(convertReq.LoginName))
            {
                Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",results.Rows.First().Row.ID},
                        {"TabKontakty.Spojeni",convertReq.LoginName},
                        {"TabKontakty.Druh",5},
                        {"TabKontakty.Popis","eshop login"}

                    };
                request = new
                {
                    row = newDeliveryOrgPayload
                };
                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);
            }
            UpdateCustomerDto response = new UpdateCustomerDto()
            {
                OrganizationId = results.Rows.First().Row.ID,
                BillingAddress = new Address()
                {
                    BuildingNumber = results.Rows.First().Row.HouseNr,
                    OrientationNumber = results.Rows.First().Row.HouseOrNr,
                    City = results.Rows.First().Row.City,
                    Street = results.Rows.First().Row.Street,
                    ZIP = results.Rows.First().Row.ZIP
                },
                DIC = results.Rows.First().Row.DIC,
                IC = results.Rows.First().Row.IC,
                IsFirm = results.Rows.First().Row.LegalForm == 0,
                Note = results.Rows.First().Row.Note,
                NPMode = results.Rows.First().Row.NPMode,
                NPOrder = results.Rows.First().Row.NPOrder,
                NPSummaryFlag = results.Rows.First().Row.NPSummaryFlag,

            };
            if (results.Rows.First().Row.LegalForm == 0)
            {
                response.FirmName = results.Rows.First().Row.Name.Trim();
            }
            else
            {
                response.FirstName = results.Rows.First().Row.Name.Trim().Split(' ')[0];
                response.LastName = results.Rows.First().Row.Name.Trim().Split(' ')[1];
            }

            return response;
        }


        /// <summary>
        /// Method for creating contact - it us utilised by create order and create customer
        /// </summary>
        /// <param name="newCustomer">DTO object with customer data</param>
        /// <returns>id of master organization unit</returns>
        private async Task<int> CreateContact(NewCustomerDto newCustomer, bool isInvoicing, bool isDelivery, int? parentOrgId = null)
        {
            Dictionary<string, object> newOrgPayload = new Dictionary<string, object>
                {
                    { "TabCisOrg.PravniForma", newCustomer.IsFirm?0:1 },
                    { "TabCisOrg._WEB", true },
                    { "TabCisOrg.Fakturacni", isInvoicing },
                    { "TabCisOrg.Prijemce", isDelivery },
                    {"TabCisOrg.MU",isDelivery},
                    { "TabCisOrg.CenovaUroven", 103 },
                    { "TabCisOrg.ICO", newCustomer.IC??"" },
                    { "TabCisOrg.DIC", newCustomer.DIC??"" },
                    { "TabCisOrg.Nazev", newCustomer.IsFirm? newCustomer.FirmName??"" : string.Join(" ",new string[]{newCustomer.TitleBefore??"",newCustomer.FirstName??"",newCustomer.LastName??"",newCustomer.TitleAfter??""}) },
                    { "TabCisOrg.Misto", newCustomer.BillingAddress.City },
                    { "TabCisOrg.Ulice", newCustomer.BillingAddress.Street},
                    { "TabCisOrg.PopCislo", newCustomer.BillingAddress.BuildingNumber },
                    { "TabCisOrg.OrCislo", newCustomer.BillingAddress.OrientationNumber },
                    { "TabCisOrg.PSC", newCustomer.BillingAddress.ZIP },
                    { "TabCisOrg.JeOdberatel", true },
                    { "TabCisOrg.Poznamka", newCustomer.Note },
                    { "TabCisOrg._NP", newCustomer.NPMode },
                    { "TabCisOrg._NPZakazka", newCustomer.NPOrder },
                    { "TabCisOrg._SouhrnF", newCustomer.NPSummaryFlag }
                };

            if (parentOrgId != null)
            {
                newOrgPayload.Add("TabCisOrg.NadrizenaOrg", parentOrgId);
            }
            else if (newCustomer.ParentOrganization != null)
            {
                newOrgPayload.Add("TabCisOrg.NadrizenaOrg", newCustomer.ParentOrganization);
            }

            var request = new
            {
                row = newOrgPayload
            };
            var newMasterOrg = await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/1", request);

            // setup phone and mail, login
            if (!string.IsNullOrWhiteSpace(newCustomer.Email))
            {
                Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",newMasterOrg.Id},
                        {"TabKontakty.Spojeni",newCustomer.Email},
                        {"TabKontakty.Druh",6}
                    };
                request = new
                {
                    row = newDeliveryOrgPayload
                };
                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);

            }

            if (!string.IsNullOrWhiteSpace(newCustomer.Phone))
            {
                Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",newMasterOrg.Id},
                        {"TabKontakty.Spojeni",newCustomer.Phone},
                        {"TabKontakty.Druh",2}
                    };
                request = new
                {
                    row = newDeliveryOrgPayload
                };
                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);

            }

            if (!string.IsNullOrWhiteSpace(newCustomer.LoginEmail))
            {
                Dictionary<string, object> newDeliveryOrgPayload = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",newMasterOrg.Id},
                        {"TabKontakty.Spojeni",newCustomer.LoginEmail},
                        {"TabKontakty.Druh",5},
                        {"TabKontakty.Popis","eshop login"}

                    };
                request = new
                {
                    row = newDeliveryOrgPayload
                };
                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);

            }

            //get cislo
            var data = await this._heliosService.CallProtectedApiAsync<HeliosListRowResponseDto<TabCisOrg>>($"api/v1/browses/data/{this._settings.DbName}/1/{newMasterOrg.Id}?select=TabCisOrg.CisloOrg");

            //create contact person
            if (!string.IsNullOrWhiteSpace(newCustomer.FirstName) && !string.IsNullOrWhiteSpace(newCustomer.LastName))
            {
                Dictionary<string, object> newContact = new Dictionary<string, object>()
                    {
                        {"TabCisKOs.Jmeno",newCustomer.FirstName},
                        {"TabCisKOs.Prijmeni",newCustomer.LastName},
                        {"TabCisKOs.TitulPred",newCustomer.TitleBefore??""},
                        {"TabCisKOs.TitulZa",newCustomer.TitleAfter??""}

                    };
                request = new
                {
                    row = newContact
                };
                var contactId = await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/115", request);

                Dictionary<string, object> contactRealation = new Dictionary<string, object>()
                    {
                        {"TabKontakty.IDOrg",data.Row.ID},
                        {"TabKontakty.IDCisKOs",contactId.Id}
                    };
                request = new
                {
                    row = contactRealation
                };
                await this._heliosService.PostToProtectedApiAsync<dynamic, HeliosNewObjectIdDto>($"api/v1/browses/data/{this._settings.DbName}/116", request);
            }
            else
            {
                this._logger.LogWarning($"Cannot create contact for {newMasterOrg.Id}[{data.Row.OrgId}] - missing first or last name");
            }

            return data.Row.OrgId!.Value;
        }

        private IActionResult DeleteFile(string realPath)
        {
            if (System.IO.File.Exists(realPath))
            {
                try
                {
                    System.IO.File.Delete(realPath);
                    return Ok();
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Failed to delete file {Path.GetFileName(realPath)} - {ex.Message}\n\n{ex}");
                }
            }
            else
            {
                return StatusCode(404, $"File {Path.GetFileName(realPath)} not found");
            }
        }

        private IActionResult GetFileRaw(string file2get)
        {
            if (System.IO.File.Exists(file2get))
            {
                return File(System.IO.File.ReadAllBytes(file2get), "application/pdf");
            }
            else
            {
                return NotFound(Path.GetFileName(file2get));
            }
        }
    }

}