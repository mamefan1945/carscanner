package crc64168e9620ca5a041a;

import com.android.billingclient.api.BillingResult;
import java.util.ArrayList;
import java.util.List;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PurchaseHistoryResponseListener implements IGCUserPeer, com.android.billingclient.api.PurchaseHistoryResponseListener {
    public static final String __md_methods = "n_onPurchaseHistoryResponse:(Lcom/android/billingclient/api/BillingResult;Ljava/util/List;)V:GetOnPurchaseHistoryResponse_Lcom_android_billingclient_api_BillingResult_Ljava_util_List_Handler:Android.BillingClient.Api.IPurchaseHistoryResponseListenerInvoker, Xamarin.Android.Google.BillingClient\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.InApp.PurchaseHistoryResponseListener, CarScannerMaui.Droid", PurchaseHistoryResponseListener.class, __md_methods);
    }

    public PurchaseHistoryResponseListener() {
        if (getClass() == PurchaseHistoryResponseListener.class) {
            TypeManager.Activate("CarScannerMaui.Droid.InApp.PurchaseHistoryResponseListener, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native void n_onPurchaseHistoryResponse(BillingResult billingResult, List list);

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

    @Override // com.android.billingclient.api.PurchaseHistoryResponseListener
    public void onPurchaseHistoryResponse(BillingResult billingResult, List list) {
        n_onPurchaseHistoryResponse(billingResult, list);
    }
}
