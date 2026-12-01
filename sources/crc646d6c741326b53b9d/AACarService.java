package crc646d6c741326b53b9d;

import androidx.car.app.CarAppService;
import androidx.car.app.Session;
import androidx.car.app.validation.HostValidator;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AACarService extends CarAppService implements IGCUserPeer {
    public static final String __md_methods = "n_createHostValidator:()Landroidx/car/app/validation/HostValidator;:GetCreateHostValidatorHandler\nn_onCreateSession:()Landroidx/car/app/Session;:GetOnCreateSessionHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.AndroidAuto.AACarService, CarScannerMaui.Droid", AACarService.class, __md_methods);
    }

    public AACarService() {
        if (getClass() == AACarService.class) {
            TypeManager.Activate("CarScannerMaui.Droid.AndroidAuto.AACarService, CarScannerMaui.Droid", "", this, new Object[0]);
        }
    }

    private native HostValidator n_createHostValidator();

    private native Session n_onCreateSession();

    @Override // androidx.car.app.CarAppService
    public HostValidator createHostValidator() {
        return n_createHostValidator();
    }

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

    @Override // androidx.car.app.CarAppService
    public Session onCreateSession() {
        return n_onCreateSession();
    }
}
