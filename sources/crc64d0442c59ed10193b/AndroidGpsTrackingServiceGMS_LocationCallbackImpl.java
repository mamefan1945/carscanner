package crc64d0442c59ed10193b;

import com.google.android.gms.location.LocationAvailability;
import com.google.android.gms.location.LocationResult;
import crc64e95e69e34d869711.LocationCallback;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AndroidGpsTrackingServiceGMS_LocationCallbackImpl extends LocationCallback implements IGCUserPeer {
    public static final String __md_methods = "n_onLocationResult:(Lcom/google/android/gms/location/LocationResult;)V:GetOnLocationResult_Lcom_google_android_gms_location_LocationResult_Handler\nn_onLocationAvailability:(Lcom/google/android/gms/location/LocationAvailability;)V:GetOnLocationAvailability_Lcom_google_android_gms_location_LocationAvailability_Handler\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.Services.AndroidGpsTrackingServiceGMS+LocationCallbackImpl, CarScannerMaui.Droid", AndroidGpsTrackingServiceGMS_LocationCallbackImpl.class, "n_onLocationResult:(Lcom/google/android/gms/location/LocationResult;)V:GetOnLocationResult_Lcom_google_android_gms_location_LocationResult_Handler\nn_onLocationAvailability:(Lcom/google/android/gms/location/LocationAvailability;)V:GetOnLocationAvailability_Lcom_google_android_gms_location_LocationAvailability_Handler\n");
    }

    public AndroidGpsTrackingServiceGMS_LocationCallbackImpl() {
        if (getClass() == AndroidGpsTrackingServiceGMS_LocationCallbackImpl.class) {
            TypeManager.Activate("CarScannerMaui.Droid.Services.AndroidGpsTrackingServiceGMS+LocationCallbackImpl, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native void n_onLocationAvailability(LocationAvailability locationAvailability);

    private native void n_onLocationResult(LocationResult locationResult);

    @Override // crc64e95e69e34d869711.LocationCallback, mono.android.IGCUserPeer
    public void monodroidAddReference(Object obj) {
        ArrayList arrayList = this.refList;
        if (arrayList == null) {
            arrayList = new ArrayList();
            this.refList = arrayList;
        }
        arrayList.add(obj);
    }

    @Override // crc64e95e69e34d869711.LocationCallback, mono.android.IGCUserPeer
    public void monodroidClearReferences() {
        ArrayList arrayList = this.refList;
        if (arrayList != null) {
            arrayList.clear();
        }
    }

    @Override // crc64e95e69e34d869711.LocationCallback, com.google.android.gms.location.LocationCallback
    public void onLocationAvailability(LocationAvailability locationAvailability) {
        n_onLocationAvailability(locationAvailability);
    }

    @Override // crc64e95e69e34d869711.LocationCallback, com.google.android.gms.location.LocationCallback
    public void onLocationResult(LocationResult locationResult) {
        n_onLocationResult(locationResult);
    }
}
