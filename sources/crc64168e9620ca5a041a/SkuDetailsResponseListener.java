package crc64168e9620ca5a041a;

import com.android.billingclient.api.BillingResult;
import java.util.ArrayList;
import java.util.List;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class SkuDetailsResponseListener implements IGCUserPeer, com.android.billingclient.api.SkuDetailsResponseListener {
    public static final String __md_methods = "n_onSkuDetailsResponse:(Lcom/android/billingclient/api/BillingResult;Ljava/util/List;)V:GetOnSkuDetailsResponse_Lcom_android_billingclient_api_BillingResult_Ljava_util_List_Handler:Android.BillingClient.Api.ISkuDetailsResponseListenerInvoker, Xamarin.Android.Google.BillingClient\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.InApp.SkuDetailsResponseListener, CarScannerMaui.Droid", SkuDetailsResponseListener.class, __md_methods);
    }

    public SkuDetailsResponseListener() {
        if (getClass() == SkuDetailsResponseListener.class) {
            TypeManager.Activate("CarScannerMaui.Droid.InApp.SkuDetailsResponseListener, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native void n_onSkuDetailsResponse(BillingResult billingResult, List list);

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

    @Override // com.android.billingclient.api.SkuDetailsResponseListener
    public void onSkuDetailsResponse(BillingResult billingResult, List list) {
        n_onSkuDetailsResponse(billingResult, list);
    }
}
