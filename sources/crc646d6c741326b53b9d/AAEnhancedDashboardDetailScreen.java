package crc646d6c741326b53b9d;

import androidx.car.app.CarContext;
import androidx.car.app.Screen;
import androidx.car.app.model.Template;
import java.util.ArrayList;
import mono.android.IGCUserPeer;
import mono.android.Runtime;
import mono.android.TypeManager;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class AAEnhancedDashboardDetailScreen extends Screen implements IGCUserPeer {
    public static final String __md_methods = "n_onGetTemplate:()Landroidx/car/app/model/Template;:GetOnGetTemplateHandler\n";
    private ArrayList refList;

    static {
        Runtime.register("CarScannerMaui.Droid.AndroidAuto.AAEnhancedDashboardDetailScreen, CarScannerMaui.Droid", AAEnhancedDashboardDetailScreen.class, "n_onGetTemplate:()Landroidx/car/app/model/Template;:GetOnGetTemplateHandler\n");
    }

    public AAEnhancedDashboardDetailScreen(CarContext carContext) {
        super(carContext);
        if (getClass() == AAEnhancedDashboardDetailScreen.class) {
            TypeManager.Activate("CarScannerMaui.Droid.AndroidAuto.AAEnhancedDashboardDetailScreen, CarScannerMaui.Droid", "AndroidX.Car.App.CarContext, Xamarin.AndroidX.Car.App.App", this, new Object[]{carContext});
        }
    }

    private native Template n_onGetTemplate();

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

    @Override // androidx.car.app.Screen
    public Template onGetTemplate() {
        return n_onGetTemplate();
    }
}
