# AddressProofs.Model.EvidenceBundle
Signed record of one verification. Verify `signature` over the canonical JSON of every field except `digest` and `signature` (see the evidence docs).

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Object** | **string** |  | [optional] 
**VarVersion** | **int** |  | [optional] 
**Organization** | **string** |  | [optional] 
**Verification** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**IssuedAt** | **DateTime** |  | [optional] 
**ExpiresAt** | **DateTime** |  | [optional] 
**SubmittedAt** | **DateTime?** |  | [optional] 
**CompletedAt** | **DateTime?** |  | [optional] 
**Subject** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**Statement** | **string** |  | [optional] 
**ProofAsReceived** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**VerificationResult** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**FailureReason** | **string** |  | [optional] 
**ServerTime** | **DateTime** |  | [optional] 
**Digest** | [**EvidenceBundleDigest**](EvidenceBundleDigest.md) |  | [optional] 
**Signature** | [**EvidenceBundleSignature**](EvidenceBundleSignature.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

