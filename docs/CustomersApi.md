# AddressProofs.Api.CustomersApi

All URIs are relative to *https://addressproofs.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CloseCustomer**](CustomersApi.md#closecustomer) | **POST** /customers/close | Record that a customer relationship ended |
| [**EraseCustomer**](CustomersApi.md#erasecustomer) | **POST** /customers/erase | Erase a customer&#39;s records |
| [**ReopenCustomer**](CustomersApi.md#reopencustomer) | **POST** /customers/reopen | Undo a customer closure |
| [**RestoreCustomer**](CustomersApi.md#restorecustomer) | **POST** /customers/restore | Restore an erased customer&#39;s records |

<a id="closecustomer"></a>
# **CloseCustomer**
> CustomerClosure CloseCustomer (CloseCustomerRequest closeCustomerRequest)

Record that a customer relationship ended

Starts the retention period for organizations whose rule counts from the end of the relationship.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using AddressProofs.Api;
using AddressProofs.Client;
using AddressProofs.Model;

namespace Example
{
    public class CloseCustomerExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://addressproofs.com/api/v1";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new CustomersApi(httpClient, config, httpClientHandler);
            var closeCustomerRequest = new CloseCustomerRequest(); // CloseCustomerRequest | 

            try
            {
                // Record that a customer relationship ended
                CustomerClosure result = apiInstance.CloseCustomer(closeCustomerRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomersApi.CloseCustomer: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CloseCustomerWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Record that a customer relationship ended
    ApiResponse<CustomerClosure> response = apiInstance.CloseCustomerWithHttpInfo(closeCustomerRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomersApi.CloseCustomerWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **closeCustomerRequest** | [**CloseCustomerRequest**](CloseCustomerRequest.md) |  |  |

### Return type

[**CustomerClosure**](CustomerClosure.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | Invalid request: a parameter is missing or wrong (see error.param). |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="erasecustomer"></a>
# **EraseCustomer**
> CustomerErased EraseCustomer (CustomerRefRequest customerRefRequest)

Erase a customer's records

Hides every verification for the customer now and deletes them for good after `purged_after_days`; restore undoes it until then. Refused while the organization has a retention hold.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using AddressProofs.Api;
using AddressProofs.Client;
using AddressProofs.Model;

namespace Example
{
    public class EraseCustomerExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://addressproofs.com/api/v1";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new CustomersApi(httpClient, config, httpClientHandler);
            var customerRefRequest = new CustomerRefRequest(); // CustomerRefRequest | 

            try
            {
                // Erase a customer's records
                CustomerErased result = apiInstance.EraseCustomer(customerRefRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomersApi.EraseCustomer: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the EraseCustomerWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Erase a customer's records
    ApiResponse<CustomerErased> response = apiInstance.EraseCustomerWithHttpInfo(customerRefRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomersApi.EraseCustomerWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **customerRefRequest** | [**CustomerRefRequest**](CustomerRefRequest.md) |  |  |

### Return type

[**CustomerErased**](CustomerErased.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | Invalid request: a parameter is missing or wrong (see error.param). |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **409** | The organization has a retention hold (conflict). |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="reopencustomer"></a>
# **ReopenCustomer**
> CustomerReopened ReopenCustomer (CustomerRefRequest customerRefRequest)

Undo a customer closure

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using AddressProofs.Api;
using AddressProofs.Client;
using AddressProofs.Model;

namespace Example
{
    public class ReopenCustomerExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://addressproofs.com/api/v1";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new CustomersApi(httpClient, config, httpClientHandler);
            var customerRefRequest = new CustomerRefRequest(); // CustomerRefRequest | 

            try
            {
                // Undo a customer closure
                CustomerReopened result = apiInstance.ReopenCustomer(customerRefRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomersApi.ReopenCustomer: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ReopenCustomerWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Undo a customer closure
    ApiResponse<CustomerReopened> response = apiInstance.ReopenCustomerWithHttpInfo(customerRefRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomersApi.ReopenCustomerWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **customerRefRequest** | [**CustomerRefRequest**](CustomerRefRequest.md) |  |  |

### Return type

[**CustomerReopened**](CustomerReopened.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | Invalid request: a parameter is missing or wrong (see error.param). |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="restorecustomer"></a>
# **RestoreCustomer**
> CustomerRestored RestoreCustomer (CustomerRefRequest customerRefRequest)

Restore an erased customer's records

Within the purge window after an erase.

### Example
```csharp
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using AddressProofs.Api;
using AddressProofs.Client;
using AddressProofs.Model;

namespace Example
{
    public class RestoreCustomerExample
    {
        public static void Main()
        {
            Configuration config = new Configuration();
            config.BasePath = "https://addressproofs.com/api/v1";
            // Configure Bearer token for authorization: bearerAuth
            config.AccessToken = "YOUR_BEARER_TOKEN";

            // create instances of HttpClient, HttpClientHandler to be reused later with different Api classes
            HttpClient httpClient = new HttpClient();
            HttpClientHandler httpClientHandler = new HttpClientHandler();
            var apiInstance = new CustomersApi(httpClient, config, httpClientHandler);
            var customerRefRequest = new CustomerRefRequest(); // CustomerRefRequest | 

            try
            {
                // Restore an erased customer's records
                CustomerRestored result = apiInstance.RestoreCustomer(customerRefRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling CustomersApi.RestoreCustomer: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the RestoreCustomerWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Restore an erased customer's records
    ApiResponse<CustomerRestored> response = apiInstance.RestoreCustomerWithHttpInfo(customerRefRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling CustomersApi.RestoreCustomerWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **customerRefRequest** | [**CustomerRefRequest**](CustomerRefRequest.md) |  |  |

### Return type

[**CustomerRestored**](CustomerRestored.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | Invalid request: a parameter is missing or wrong (see error.param). |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

