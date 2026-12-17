# AddressProofs.Model.AiReview
Screenshot proofs: the advisory AI check, when the organization turned it on. It never decides the result.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Model** | **string** |  | [optional] 
**At** | **DateTime** |  | [optional] 
**Findings** | [**AiReviewFindings**](AiReviewFindings.md) |  | [optional] 
**AddressMatch** | **bool?** |  | [optional] 
**App** | [**AiReviewApp**](AiReviewApp.md) |  | [optional] 
**Error** | **string** |  | [optional] 
**InferenceGeo** | **string** | Where the Claude API ran the check, as it reported it (requested: us). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

