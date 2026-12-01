package crc64f0146600faa7a777;

import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.ProductDetailsResponseListener;
import com.android.billingclient.api.QueryProductDetailsResult;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class InternalProductDetailsResponseListener implements IGCUserPeer, ProductDetailsResponseListener {
    public static final String __md_methods = "n_onProductDetailsResponse:(Lcom/android/billingclient/api/BillingResult;Lcom/android/billingclient/api/QueryProductDetailsResult;)V:GetOnProductDetailsResponse_Lcom_android_billingclient_api_BillingResult_Lcom_android_billingclient_api_QueryProductDetailsResult_Handler:Android.BillingClient.Api.IProductDetailsResponseListenerInvoker, Xamarin.Android.Google.BillingClient\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.BillingClient.Api.InternalProductDetailsResponseListener, Xamarin.Android.Google.BillingClient", InternalProductDetailsResponseListener.class, __md_methods);
    }

    public InternalProductDetailsResponseListener() {
        if (getClass() == InternalProductDetailsResponseListener.class) {
            TypeManager.Activate("Android.BillingClient.Api.InternalProductDetailsResponseListener, Xamarin.Android.Google.BillingClient", "", this, new Object[0]);
        }
    }

    private native void n_onProductDetailsResponse(BillingResult billingResult, QueryProductDetailsResult queryProductDetailsResult);

    @Override // mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // com.android.billingclient.api.ProductDetailsResponseListener
    public void onProductDetailsResponse(BillingResult billingResult, QueryProductDetailsResult queryProductDetailsResult) {
        n_onProductDetailsResponse(billingResult, queryProductDetailsResult);
    }
}
