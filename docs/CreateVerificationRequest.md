# AddressProofs.Model.CreateVerificationRequest

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**CustomerRef** | **string** | Your reference for the customer: 1-64 characters from A-Z a-z 0-9 . _ : @ / -. Shown to the customer and signed in the statement; don&#39;t put personal data in it. | 
**Chain** | **string** | Skip the chain picker and only accept proofs for this chain: a chain id (bitcoin, solana, cosmos-hub, lightning), a ticker (btc, sol), evm, an EVM network (base, arbitrum) or evm:&lt;chainId&gt;. A proof for another chain is refused; any EVM network satisfies an EVM chain. | [optional] 
**ExpectedAddress** | **string** | If set, a proof for any other address fails. | [optional] 
**RedirectUrl** | **string** | Where the signing page sends the customer afterwards. https only (http only for localhost). | [optional] 
**Metadata** | **Dictionary&lt;string, Object&gt;** | Your own data, returned as is. At most 4 KB of JSON. | [optional] 
**StatementNote** | **string** | A short note added to the signed statement: up to 140 printable ASCII characters, without { }. | [optional] 
**ExpiresInMinutes** | **int** | How long the link stays open (default: the organization&#39;s setting). | [optional] 
**Language** | **string** | The signing page&#39;s language (default: the customer&#39;s browser). | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

