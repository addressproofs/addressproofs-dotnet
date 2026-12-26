# AddressProofs.Api.VerificationsApi

All URIs are relative to *https://addressproofs.com/api/v1*

| Method | HTTP request | Description |
|--------|--------------|-------------|
| [**CancelVerification**](VerificationsApi.md#cancelverification) | **POST** /verifications/{id}/cancel | Cancel a pending verification |
| [**CheckVerificationCoverage**](VerificationsApi.md#checkverificationcoverage) | **GET** /verifications/{id}/covers | Check whether a verified proof covers an address |
| [**CreateVerification**](VerificationsApi.md#createverification) | **POST** /verifications | Create a verification |
| [**GetVerification**](VerificationsApi.md#getverification) | **GET** /verifications/{id} | Get a verification |
| [**GetVerificationEvidence**](VerificationsApi.md#getverificationevidence) | **GET** /verifications/{id}/evidence | Get the signed evidence bundle |
| [**GetVerificationScreenshot**](VerificationsApi.md#getverificationscreenshot) | **GET** /verifications/{id}/screenshot | Download the customer&#39;s screenshot |
| [**ListVerifications**](VerificationsApi.md#listverifications) | **GET** /verifications | List verifications |
| [**ReviewVerification**](VerificationsApi.md#reviewverification) | **POST** /verifications/{id}/review | Approve or reject a verification that needs review |

<a id="cancelverification"></a>
# **CancelVerification**
> Verification CancelVerification (string id)

Cancel a pending verification

The link stops working. Only pending verifications can be canceled.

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
    public class CancelVerificationExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var id = ver_3kQ9mT2xLp8VwR4nYc6b;  // string | The verification id (ver_…).

            try
            {
                // Cancel a pending verification
                Verification result = apiInstance.CancelVerification(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.CancelVerification: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CancelVerificationWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Cancel a pending verification
    ApiResponse<Verification> response = apiInstance.CancelVerificationWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.CancelVerificationWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | The verification id (ver_…). |  |

### Return type

[**Verification**](Verification.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **404** | No such verification for this organization. |  -  |
| **409** | The verification isn&#39;t pending (conflict). |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="checkverificationcoverage"></a>
# **CheckVerificationCoverage**
> Coverage CheckVerificationCoverage (string id, string address, int? maxIndex = null)

Check whether a verified proof covers an address

A whole-wallet (xpub) proof covers every receive and change address of the account up to `max_index`. Any other proof covers only its own address.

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
    public class CheckVerificationCoverageExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var id = ver_3kQ9mT2xLp8VwR4nYc6b;  // string | The verification id (ver_…).
            var address = "address_example";  // string | 
            var maxIndex = 1000;  // int? |  (optional)  (default to 1000)

            try
            {
                // Check whether a verified proof covers an address
                Coverage result = apiInstance.CheckVerificationCoverage(id, address, maxIndex);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.CheckVerificationCoverage: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CheckVerificationCoverageWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Check whether a verified proof covers an address
    ApiResponse<Coverage> response = apiInstance.CheckVerificationCoverageWithHttpInfo(id, address, maxIndex);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.CheckVerificationCoverageWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | The verification id (ver_…). |  |
| **address** | **string** |  |  |
| **maxIndex** | **int?** |  | [optional] [default to 1000] |

### Return type

[**Coverage**](Coverage.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **400** | Invalid request: a parameter is missing or wrong (see error.param). |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **404** | No such verification for this organization. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="createverification"></a>
# **CreateVerification**
> Verification CreateVerification (CreateVerificationRequest createVerificationRequest)

Create a verification

Creates a single-use signing link for one customer. Uses one credit on trial plans.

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
    public class CreateVerificationExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var createVerificationRequest = new CreateVerificationRequest(); // CreateVerificationRequest | 

            try
            {
                // Create a verification
                Verification result = apiInstance.CreateVerification(createVerificationRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.CreateVerification: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the CreateVerificationWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Create a verification
    ApiResponse<Verification> response = apiInstance.CreateVerificationWithHttpInfo(createVerificationRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.CreateVerificationWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **createVerificationRequest** | [**CreateVerificationRequest**](CreateVerificationRequest.md) |  |  |

### Return type

[**Verification**](Verification.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: application/json
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **201** | Created |  -  |
| **400** | Invalid request: a parameter is missing or wrong (see error.param). |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **402** | Free verifications are used up (credits_exhausted). |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getverification"></a>
# **GetVerification**
> Verification GetVerification (string id)

Get a verification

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
    public class GetVerificationExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var id = ver_3kQ9mT2xLp8VwR4nYc6b;  // string | The verification id (ver_…).

            try
            {
                // Get a verification
                Verification result = apiInstance.GetVerification(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.GetVerification: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetVerificationWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get a verification
    ApiResponse<Verification> response = apiInstance.GetVerificationWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.GetVerificationWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | The verification id (ver_…). |  |

### Return type

[**Verification**](Verification.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **404** | No such verification for this organization. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getverificationevidence"></a>
# **GetVerificationEvidence**
> EvidenceBundle GetVerificationEvidence (string id)

Get the signed evidence bundle

A JSON record of the check, signed with Ed25519. Verify it against the keys at `/.well-known/jwks.json` (see the evidence docs).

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
    public class GetVerificationEvidenceExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var id = ver_3kQ9mT2xLp8VwR4nYc6b;  // string | The verification id (ver_…).

            try
            {
                // Get the signed evidence bundle
                EvidenceBundle result = apiInstance.GetVerificationEvidence(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.GetVerificationEvidence: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetVerificationEvidenceWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Get the signed evidence bundle
    ApiResponse<EvidenceBundle> response = apiInstance.GetVerificationEvidenceWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.GetVerificationEvidenceWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | The verification id (ver_…). |  |

### Return type

[**EvidenceBundle**](EvidenceBundle.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | OK |  -  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **404** | No such verification for this organization. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="getverificationscreenshot"></a>
# **GetVerificationScreenshot**
> FileParameter GetVerificationScreenshot (string id)

Download the customer's screenshot

For screenshot proofs only. The image as uploaded (JPEG, PNG or WebP); its SHA-256 is in the `X-Content-SHA256` header and in the evidence bundle.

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
    public class GetVerificationScreenshotExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var id = ver_3kQ9mT2xLp8VwR4nYc6b;  // string | The verification id (ver_…).

            try
            {
                // Download the customer's screenshot
                FileParameter result = apiInstance.GetVerificationScreenshot(id);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.GetVerificationScreenshot: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the GetVerificationScreenshotWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Download the customer's screenshot
    ApiResponse<FileParameter> response = apiInstance.GetVerificationScreenshotWithHttpInfo(id);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.GetVerificationScreenshotWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | The verification id (ver_…). |  |

### Return type

[**FileParameter**](FileParameter.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: image/jpeg, image/png, image/webp, application/json


### HTTP response details
| Status code | Description | Response headers |
|-------------|-------------|------------------|
| **200** | The image. |  * X-Content-SHA256 - Hex SHA-256 of the image. <br>  |
| **401** | Missing, malformed or revoked API key. |  -  |
| **403** | The organization is suspended (account_suspended), or the API key&#39;s access level is too low for this call (insufficient_scope): read keys can only GET, and customer erase, close, reopen and restore need an admin key. |  -  |
| **404** | No such verification for this organization. |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

<a id="listverifications"></a>
# **ListVerifications**
> VerificationList ListVerifications (VerificationStatus? status = null, string? customerRef = null, int? limit = null, string? cursor = null)

List verifications

Newest first. Use `next_cursor` as `cursor` for the next page.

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
    public class ListVerificationsExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var status = new VerificationStatus?(); // VerificationStatus? |  (optional) 
            var customerRef = "customerRef_example";  // string? |  (optional) 
            var limit = 25;  // int? |  (optional)  (default to 25)
            var cursor = "cursor_example";  // string? |  (optional) 

            try
            {
                // List verifications
                VerificationList result = apiInstance.ListVerifications(status, customerRef, limit, cursor);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.ListVerifications: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ListVerificationsWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // List verifications
    ApiResponse<VerificationList> response = apiInstance.ListVerificationsWithHttpInfo(status, customerRef, limit, cursor);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.ListVerificationsWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **status** | [**VerificationStatus?**](VerificationStatus?.md) |  | [optional]  |
| **customerRef** | **string?** |  | [optional]  |
| **limit** | **int?** |  | [optional] [default to 25] |
| **cursor** | **string?** |  | [optional]  |

### Return type

[**VerificationList**](VerificationList.md)

### Authorization

[bearerAuth](../README.md#bearerAuth)

### HTTP request headers

 - **Content-Type**: Not defined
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

<a id="reviewverification"></a>
# **ReviewVerification**
> Verification ReviewVerification (string id, ReviewRequest reviewRequest)

Approve or reject a verification that needs review

For `needs_review` (and `awaiting_payment`) verifications: approving makes it `verified`, rejecting makes it `failed`. A rejection needs a note.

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
    public class ReviewVerificationExample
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
            var apiInstance = new VerificationsApi(httpClient, config, httpClientHandler);
            var id = ver_3kQ9mT2xLp8VwR4nYc6b;  // string | The verification id (ver_…).
            var reviewRequest = new ReviewRequest(); // ReviewRequest | 

            try
            {
                // Approve or reject a verification that needs review
                Verification result = apiInstance.ReviewVerification(id, reviewRequest);
                Debug.WriteLine(result);
            }
            catch (ApiException  e)
            {
                Debug.Print("Exception when calling VerificationsApi.ReviewVerification: " + e.Message);
                Debug.Print("Status Code: " + e.ErrorCode);
                Debug.Print(e.StackTrace);
            }
        }
    }
}
```

#### Using the ReviewVerificationWithHttpInfo variant
This returns an ApiResponse object which contains the response data, status code and headers.

```csharp
try
{
    // Approve or reject a verification that needs review
    ApiResponse<Verification> response = apiInstance.ReviewVerificationWithHttpInfo(id, reviewRequest);
    Debug.Write("Status Code: " + response.StatusCode);
    Debug.Write("Response Headers: " + response.Headers);
    Debug.Write("Response Body: " + response.Data);
}
catch (ApiException e)
{
    Debug.Print("Exception when calling VerificationsApi.ReviewVerificationWithHttpInfo: " + e.Message);
    Debug.Print("Status Code: " + e.ErrorCode);
    Debug.Print(e.StackTrace);
}
```

### Parameters

| Name | Type | Description | Notes |
|------|------|-------------|-------|
| **id** | **string** | The verification id (ver_…). |  |
| **reviewRequest** | [**ReviewRequest**](ReviewRequest.md) |  |  |

### Return type

[**Verification**](Verification.md)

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
| **404** | No such verification for this organization. |  -  |
| **409** | The verification can&#39;t be reviewed in its current status (conflict). |  -  |
| **429** | Too many requests (rate_limited). Retry after a minute. |  -  |

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

