package mono.com.google.android.gms.maps;

import com.google.android.gms.maps.GoogleMap;
import com.google.android.gms.maps.model.MapCapabilities;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class GoogleMap_OnMapCapabilitiesChangedListenerImplementor implements IGCUserPeer, GoogleMap.OnMapCapabilitiesChangedListener {
    public static final String __md_methods = "n_onMapCapabilitiesChanged:(Lcom/google/android/gms/maps/model/MapCapabilities;)V:GetOnMapCapabilitiesChanged_Lcom_google_android_gms_maps_model_MapCapabilities_Handler:Android.Gms.Maps.GoogleMap+IOnMapCapabilitiesChangedListenerInvoker, Xamarin.GooglePlayServices.Maps\n";
    private ArrayList refList;

    static {
        Runtime.register("Android.Gms.Maps.GoogleMap+IOnMapCapabilitiesChangedListenerImplementor, Xamarin.GooglePlayServices.Maps", GoogleMap_OnMapCapabilitiesChangedListenerImplementor.class, __md_methods);
    }

    public GoogleMap_OnMapCapabilitiesChangedListenerImplementor() {
        if (getClass() == GoogleMap_OnMapCapabilitiesChangedListenerImplementor.class) {
            TypeManager.Activate("Android.Gms.Maps.GoogleMap+IOnMapCapabilitiesChangedListenerImplementor, Xamarin.GooglePlayServices.Maps", "", this, new Object[0]);
        }
    }

    private native void n_onMapCapabilitiesChanged(MapCapabilities mapCapabilities);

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

    @Override // com.google.android.gms.maps.GoogleMap.OnMapCapabilitiesChangedListener
    public void onMapCapabilitiesChanged(MapCapabilities mapCapabilities) {
        n_onMapCapabilitiesChanged(mapCapabilities);
    }
}
