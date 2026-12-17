# AddressProofs.Model.WebhookEvent
The body POSTed to your webhook endpoint. Check the AddressProofs-Signature header before trusting it.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** | The delivery id (whd_…); retries keep it, so use it to ignore duplicates. | 
**Type** | **WebhookEventType** |  | 
**Created** | **int** | Unix seconds. | 
**Data** | [**WebhookEventData**](WebhookEventData.md) |  | 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

