package mono.com.google.android.gms.ads.nativead;

import com.google.android.gms.ads.nativead.NativeAd;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class NativeAd_UnconfirmedClickListenerImplementor implements IGCUserPeer, NativeAd.UnconfirmedClickListener {
    public static final String __md_methods = "n_onUnconfirmedClickCancelled:()V:GetOnUnconfirmedClickCancelledHandler:Android.Gms.Ads.NativeAd.NativeAd+IUnconfirmedClickListenerInvoker, Xamarin.GooglePlayServices.Ads.Lite\nn_onUnconfirmedClickReceived:(Ljava/lang/String;)V:GetOnUnconfirmedClickReceived_Ljava_lang_String_Handler:Android.Gms.Ads.NativeAd.NativeAd+IUnconfirmedClickListenerInvoker, Xamarin.GooglePlayServices.Ads.Lite\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Gms.Ads.NativeAd.NativeAd+IUnconfirmedClickListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", NativeAd_UnconfirmedClickListenerImplementor.class, __md_methods);
    }

    public NativeAd_UnconfirmedClickListenerImplementor() {
        if (getClass() == NativeAd_UnconfirmedClickListenerImplementor.class) {
            TypeManager.Activate("Android.Gms.Ads.NativeAd.NativeAd+IUnconfirmedClickListenerImplementor, Xamarin.GooglePlayServices.Ads.Lite", "", this, new Object[0]);
        }
    }

    private native void n_onUnconfirmedClickCancelled();

    private native void n_onUnconfirmedClickReceived(String str);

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

    @Override // com.google.android.gms.ads.nativead.NativeAd.UnconfirmedClickListener
    public void onUnconfirmedClickCancelled() {
        n_onUnconfirmedClickCancelled();
    }

    @Override // com.google.android.gms.ads.nativead.NativeAd.UnconfirmedClickListener
    public void onUnconfirmedClickReceived(String str) {
        n_onUnconfirmedClickReceived(str);
    }
}
