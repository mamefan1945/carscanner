package crc64f0146600faa7a777;

import com.android.billingclient.api.BillingResult;
import com.android.billingclient.api.PurchasesResponseListener;
import java.util.ArrayList;
import java.util.List;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class InternalPurchasesResponseListener implements IGCUserPeer, PurchasesResponseListener {
    public static final String __md_methods = "n_onQueryPurchasesResponse:(Lcom/android/billingclient/api/BillingResult;Ljava/util/List;)V:GetOnQueryPurchasesResponse_Lcom_android_billingclient_api_BillingResult_Ljava_util_List_Handler:Android.BillingClient.Api.IPurchasesResponseListenerInvoker, Xamarin.Android.Google.BillingClient\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.BillingClient.Api.InternalPurchasesResponseListener, Xamarin.Android.Google.BillingClient", InternalPurchasesResponseListener.class, __md_methods);
    }

    public InternalPurchasesResponseListener() {
        if (getClass() == InternalPurchasesResponseListener.class) {
            TypeManager.Activate("Android.BillingClient.Api.InternalPurchasesResponseListener, Xamarin.Android.Google.BillingClient", "", this, new Object[0]);
        }
    }

    private native void n_onQueryPurchasesResponse(BillingResult billingResult, List list);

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

    @Override // com.android.billingclient.api.PurchasesResponseListener
    public void onQueryPurchasesResponse(BillingResult billingResult, List list) {
        n_onQueryPurchasesResponse(billingResult, list);
    }
}
