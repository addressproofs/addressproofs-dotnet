# AddressProofs.Model.Verification

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Id** | **string** |  | 
**Object** | **string** |  | 
**Status** | **VerificationStatus** |  | 
**CustomerRef** | **string** |  | 
**Chain** | **string** |  | [optional] 
**ExpectedAddress** | **string** |  | [optional] 
**Url** | **string** | The signing link to send to the customer, while pending. Single-use. Always null for read-only keys and in webhooks, since the link authorizes submitting a proof. It points to the shared signing page (verify.addressproofs.com) or to the organization&#39;s own signing domain. | [optional] 
**RedirectUrl** | **string** |  | [optional] 
**Metadata** | **Dictionary&lt;string, Object&gt;** |  | [optional] 
**CreatedAt** | **DateTime** |  | 
**ExpiresAt** | **DateTime** |  | 
**SubmittedAt** | **DateTime?** |  | [optional] 
**CompletedAt** | **DateTime?** |  | [optional] 
**Address** | **string** | The proven address, once submitted. | [optional] 
**WireChain** | **string** | The chain the proof is for, e.g. BTC-mainnet, ETH-mainnet. | [optional] 
**SignatureFormat** | **string** | How it was proven, e.g. eip191, bip137, bip322-simple, ton-proof, test-payment, screenshot, declaration. | [optional] 
**Method** | **string** | How the customer proved it, e.g. wallet, walletconnect, hardware, air-gapped, multisig, xpub, test-payment, screenshot, declaration. | [optional] 
**Wallet** | **string** | The wallet or device name, as reported. | [optional] 
**Proves** | **string** | What the proof shows: control means the customer can move funds, view_only means they can see payments to the address but not spend from it, and null means nothing is proven yet (or the verification failed, expired or was canceled). | [optional] 
**Statement** | **string** | The exact statement the customer signed. | [optional] 
**Checks** | **List&lt;string&gt;** | What the server verified. | [optional] 
**OnChainChecks** | **List&lt;string&gt;** | Checks that depend on the chain&#39;s state, for you to confirm where relevant. | [optional] 
**Xpub** | [**VerificationXpub**](VerificationXpub.md) |  | [optional] 
**FailureReason** | **string** |  | [optional] 
**StatementNote** | **string** |  | [optional] 
**Language** | **string** |  | [optional] 
**AiReview** | [**AiReview**](AiReview.md) |  | [optional] 
**TestPayment** | [**TestPayment**](TestPayment.md) |  | [optional] 
**Review** | [**Review**](Review.md) |  | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)

