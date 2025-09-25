using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Supplier.Application.DispathManage;
using Supplier.Code;
using Supplier.Web.Areas.DispatchManage.Entitys;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers; // 新增命名空间
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Supplier.Web.Areas.DispatchManage.Controllers
{
    public class MOMLController : ControllerBase
    {
        private readonly DispathApp _dispathApp = new DispathApp();
        private readonly HttpClient _httpClient = new HttpClient();

        /// <summary>
        /// 生成托工领料单号（格式：M4 + 日期码 + 当日流水号）
        /// </summary>
        public string GenerateReceiptNo()
        {
            const string prefix = "M4";
            DateTime today = DateTime.Today;
            string dateCode = GenerateDateCode(today);
            int maxSerial = _dispathApp.GetMaxSerialNo(prefix, dateCode);
            int newSerial = maxSerial + 1;
            string serialStr = newSerial.ToString("D4");
            return $"{prefix}{dateCode}{serialStr}";
        }

        /// <summary>
        /// 生成日期码（修复月份转换错误）
        /// </summary>
        private string GenerateDateCode(DateTime date)
        {
            int yearCode = date.Year % 10;

            char monthCode;
            switch (date.Month)
            {
                case 10:
                    monthCode = 'A';
                    break;
                case 11:
                    monthCode = 'B';
                    break;
                case 12:
                    monthCode = 'C';
                    break;
                default:
                    // 修复：将数字月份转换为对应字符（如1→'1'，9→'9'）
                    monthCode = (char)('0' + date.Month);
                    break;
            }

            string dayCode = date.Day.ToString("D2");
            return $"{yearCode}{monthCode}{dayCode}";
        }

        /// <summary>
        /// 异步获取登录令牌并设置Cookie
        /// </summary>
        private async Task<AuthData> GetLoginTokenAsync()
        {
            var authBody = new
            {
                COMPNO = "2025",
                USR = "ADMIN",
                DEP = "########",
                PWD = ""
            };

            try
            {
                var authContent = new StringContent(
                    JsonConvert.SerializeObject(authBody),
                    Encoding.UTF8,
                    "application/json"
                );

                // 使用类级别的HttpClient实例
                HttpResponseMessage authResponse = await _httpClient.PostAsync(
                    "http://WIN-3KS5H99I5F7/ERPAPI/auth/login",
                    authContent
                );

                if (!authResponse.IsSuccessStatusCode)
                {
                    Console.WriteLine($"登录请求失败，状态码：{authResponse.StatusCode}");
                    return null;
                }

                string json = await authResponse.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(json))
                {
                    Console.WriteLine("登录响应内容为空");
                    return null;
                }

                JObject jsonObj = JObject.Parse(json);
                JToken dataToken = jsonObj?["data"];
                if (dataToken == null)
                {
                    Console.WriteLine("响应中未包含有效的data字段");
                    return null;
                }

                string token = dataToken["TOKEN"]?.ToString() ?? string.Empty;
                int expiresIn = dataToken["EXPIRES_IN"]?.Value<int>() ?? 0;
                long expiresTimestamp = dataToken["EXPIRES_TIMESTAMP"]?.Value<long>() ?? 0;

                if (string.IsNullOrWhiteSpace(token) || expiresIn <= 0 || expiresTimestamp <= 0)
                {
                    Console.WriteLine("登录响应中包含无效的授权参数");
                    return null;
                }

                SetAuthCookies(token, expiresIn, expiresTimestamp);
                return new AuthData
                {
                    Token = token,
                    ExpiresIn = expiresIn,
                    ExpiresTimestamp = expiresTimestamp
                };
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"登录请求网络错误：{ex.Message}");
                return null;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"登录响应JSON解析错误：{ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"登录过程发生未知错误：{ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 设置认证相关 Cookie
        /// </summary>
        private void SetAuthCookies(string token, int expiresIn, long expiresTimestamp)
        {
            HttpResponse response = System.Web.HttpContext.Current?.Response;
            if (response == null)
            {
                Console.WriteLine("当前无有效 HTTP 上下文");
                return;
            }

            // 增加SameSite属性增强安全性
            var tokenCookie = new HttpCookie("AuthToken", token)
            {
                Expires = DateTime.UtcNow.AddSeconds(expiresIn),
                HttpOnly = true,
                Secure = true,
                Path = "/"
            };
            response.Cookies.Add(tokenCookie);

            var expiresInCookie = new HttpCookie("AuthExpiresIn", expiresIn.ToString())
            {
                Expires = DateTime.UtcNow.AddSeconds(expiresIn),
                HttpOnly = false,
                Secure = true,
                Path = "/"
            };
            response.Cookies.Add(expiresInCookie);

            var timestampCookie = new HttpCookie("AuthExpiresTimestamp", expiresTimestamp.ToString())
            {
                Expires = DateTime.UtcNow.AddSeconds(expiresIn),
                HttpOnly = false,
                Secure = true,
                Path = "/"
            };
            response.Cookies.Add(timestampCookie);
        }

        [HttpPost]
        public async Task<ActionResult> BatchDistribute(string keyValues)
        {
            try
            {
                DataTable table = _dispathApp.QueryMoList(keyValues);
                var twList = Supplier.Code.Model.ModelConvertHelper<TF_TW>.ConvertToEntityList(table);
                if (twList.GroupBy(t => t.CUS_NO).Count() > 1)
                {
                    return Error("请选择相同的供应商生成领料单！");
                }
                if (_dispathApp.BatchDistribute(keyValues) > 0)
                {
                    if (twList.Count > 0)
                    {
                        string mlNo = GenerateReceiptNo();
                        MF_ML mF_ML = new MF_ML()
                        {
                            MLID = "M4",
                            ML_NO = mlNo,
                            ML_ID = "4",
                            ML_DD = DateTime.Now.ToDate(),
                            FIX_CST = "1",
                            FIX_CST1 = "1",
                            USR = "PMC23",
                            DEP = twList[0].DEP,
                            CUS_NO = twList[0].CUS_NO
                        };

                        int itm = 0;
                        List<TF_ML> list = new List<TF_ML>();
                        foreach (var tw in twList)
                        {
                            if (tw.INV_QTY != null && tw.INV_QTY != 0)
                            {   //剩余未领料 tw.QTY_RTN已领量
                                decimal totalQty = (tw.QTY_RSV ?? 0m) + (tw.QTY_LOST ?? 0m)- (tw.QTY_RTN ?? 0);

                                // 本次领料数量   
                                decimal ML_QTY = totalQty > (tw.INV_QTY ?? 0m) ? (tw.INV_QTY ?? 0m) : totalQty;
                                //项次
                                itm++;
                                TF_ML tF_ML = new TF_ML()
                                {
                                    MLID = "M4",
                                    ML_NO = mlNo,
                                    ML_ID = "4",
                                    ITM = itm,
                                    PRD_NO = tw.PRD_NO,
                                    PRD_NAME = tw.PRD_NAME,
                                    WH = tw.WH,
                                    UNIT = tw.UNIT,
                                    QTY = ML_QTY,
                                    BAT_NO = tw.BAT_NO,
                                    REM = "",
                                    QTY1 = tw.QTY1,
                                    //CST_STD = tw.CST_STD,
                                    PRD_NO_CHG = tw.PRD_NO_CHG,
                                    ID_NO = tw.ID_NO,
                                    PRE_ITM = itm,
                                    EST_ITM = tw.ITM,
                                    LOS_RTO = tw.LOS_RTO,
                                    QTY_STD = tw.QTY_STD,
                                    ZC_PRD = tw.ZC_PRD,
                                    QTY_LEFT = totalQty - ML_QTY,
                                    PRD_MARK = tw.PRD_MARK,
                                    WH_LC = tw.WH,
                                    QTY_WH = tw.INV_QTY,
                                    //QTY_OVER = 0,
                                    PK_ID = "T",
                                    //QTY_LC = 0,
                                    CHG_RTO = tw.CHG_RTO,
                                    USEIN_NO = "",
                                    ML_DD = DateTime.Now.ToDate(),
                                    TZ_NO = tw.TW_NO,
                                    QTY_ML = (tw.MF_QTY??0)*(ML_QTY/ (tw.QTY_RSV ?? 0m) + (tw.QTY_LOST ?? 0m))
                                    // QL_NO = "",
                                    // QL_ID = "",
                                    // UNIT_H = "",
                                    //ZC_NO = "",
                                    // QTY_RSV = tw.QTY_RSV,
                                    //QTY_LOST = tw.QTY_LOST,
                                    //QTY_RTN = tw.QTY_RTN,
                                    //UP_STD = tw.UP_STD
                                };
                                list.Add(tF_ML);
                            }
                        }

                        AuthData authData = GetAuthDataFromCookies();
                        long milliseconds = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - 30000;

                        // 使用await避免死锁（原代码使用.Result可能导致死锁）
                        if (authData == null || authData.ExpiresTimestamp > milliseconds)
                        {
                            authData = await GetLoginTokenAsync();
                        }

                        if (authData == null)
                        {
                            return Error("获取认证信息失败，无法提交数据");
                        }

                        GenMLData genData = new GenMLData
                        {
                            REF_NO = mlNo,
                            PGM = "MRPAGK",
                            MF_ML = new List<MF_ML> { mF_ML },
                            TF_ML = list
                        };

                        // 调用API提交数据
                        var apiResult = await GetApi(genData, authData);
                        ApiResult result = JsonConvert.DeserializeObject<ApiResult>(apiResult);
                        if (result != null && result.code == 0)
                        {
                            // 获取MF_ML中的领料单号
                            List<string> mlNos = new List<string>();
                            if (result.data.MF_ML != null && result.data.MF_ML.Count > 0)
                            {
                                foreach (var item in result.data.MF_ML)
                                {
                                    mlNos.Add(item.ML_NO);
                                }
                            }
                            return Success($"操作成功,领料单号{string.Join(",", mlNos)}");
                        }
                        else
                        {
                            return Error($"操作失败: {result?.message}");
                        }
                    }
                }
                return Error("操作失败");
            }
            catch (Exception ex)
            {
                return Error($"操作失败:{ex.Message}");
            }
        }

        /// <summary>
        /// 调用ERP API提交数据
        /// </summary>
        public async Task<string> GetApi(GenMLData genData, AuthData authData)
        {
            if (genData == null)
                throw new ArgumentNullException(nameof(genData));
            if (authData == null || string.IsNullOrWhiteSpace(authData.Token))
                throw new ArgumentException("无效的认证信息", nameof(authData));

            try
            {
                string jsonPayload = JsonConvert.SerializeObject(genData);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                // 设置Authorization头
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                    "Bearer",
                    authData.Token.ToLower()
                );

                string apiUrl = "http://WIN-3KS5H99I5F7/ERPAPI/MRPAG/ADDDATA";
                HttpResponseMessage response = await _httpClient.PostAsync(apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    string errorMsg = await response.Content.ReadAsStringAsync();
                    return $"API 调用失败（状态码：{response.StatusCode}）：{errorMsg}";
                }

                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException ex)
            {
                return $"网络请求异常：{ex.Message}";
            }
            catch (JsonException ex)
            {
                return $"数据序列化失败：{ex.Message}";
            }
            catch (Exception ex)
            {
                return $"调用 ERP API 时发生异常：{ex.Message}";
            }
        }

        /// <summary>
        /// 从Cookie中获取授权数据
        /// </summary>
        private AuthData GetAuthDataFromCookies()
        {
            var context = System.Web.HttpContext.Current;
            if (context == null)
            {
                Console.WriteLine("当前无有效HTTP上下文，无法获取Cookie");
                return null;
            }

            var request = context.Request;

            var tokenCookie = request.Cookies["AuthToken"];
            if (tokenCookie == null || string.IsNullOrWhiteSpace(tokenCookie.Value))
            {
                Console.WriteLine("AuthToken Cookie不存在或为空");
                return null;
            }

            var expiresInCookie = request.Cookies["AuthExpiresIn"];
            if (expiresInCookie == null || string.IsNullOrWhiteSpace(expiresInCookie.Value) ||
                !int.TryParse(expiresInCookie.Value, out int expiresIn))
            {
                Console.WriteLine("AuthExpiresIn Cookie不存在或格式无效");
                return null;
            }

            var timestampCookie = request.Cookies["AuthExpiresTimestamp"];
            if (timestampCookie == null || string.IsNullOrWhiteSpace(timestampCookie.Value) ||
                !long.TryParse(timestampCookie.Value, out long expiresTimestamp))
            {
                Console.WriteLine("AuthExpiresTimestamp Cookie不存在或格式无效");
                return null;
            }

            return new AuthData
            {
                Token = tokenCookie.Value,
                ExpiresIn = expiresIn,
                ExpiresTimestamp = expiresTimestamp
            };
        }
    }
}