package androidx.car.app;

import android.content.pm.PackageManager;
import android.location.LocationManager;
import androidx.lifecycle.Lifecycle;
import defpackage.o2;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
class AppManager$1 extends IAppManager.Stub {
    final /* synthetic */ b this$0;
    final /* synthetic */ CarContext val$carContext;

    public AppManager$1(b bVar, CarContext carContext) {
        this.this$0 = bVar;
        this.val$carContext = carContext;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static /* synthetic */ Object lambda$onBackPressed$0(CarContext carContext) {
        carContext.getOnBackPressedDispatcher().onBackPressed();
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static Object lambda$startLocationUpdates$1(CarContext carContext) {
        b bVar = (b) carContext.getCarService(b.class);
        ((LocationManager) bVar.a.getSystemService("location")).removeUpdates(bVar.e);
        ((LocationManager) bVar.a.getSystemService("location")).requestLocationUpdates("fused", 1000L, 1.0f, bVar.e, bVar.f.getLooper());
        return null;
    }

    /* JADX INFO: Access modifiers changed from: private */
    public static Object lambda$stopLocationUpdates$2(CarContext carContext) {
        b bVar = (b) carContext.getCarService(b.class);
        ((LocationManager) bVar.a.getSystemService("location")).removeUpdates(bVar.e);
        return null;
    }

    @Override // androidx.car.app.IAppManager
    public void getTemplate(IOnDoneCallback iOnDoneCallback) {
        Lifecycle lifecycle = this.this$0.d;
        ScreenManager screenManager = (ScreenManager) this.val$carContext.getCarService(ScreenManager.class);
        Objects.requireNonNull(screenManager);
        androidx.car.app.utils.f.c(lifecycle, iOnDoneCallback, "getTemplate", new o2(screenManager, (byte) 1));
    }

    @Override // androidx.car.app.IAppManager
    public void onBackPressed(IOnDoneCallback iOnDoneCallback) {
        androidx.car.app.utils.f.c(this.this$0.d, iOnDoneCallback, "onBackPressed", new a(this.val$carContext, (byte) 0));
    }

    @Override // androidx.car.app.IAppManager
    public void startLocationUpdates(IOnDoneCallback iOnDoneCallback) {
        PackageManager packageManager = this.val$carContext.getPackageManager();
        boolean z = packageManager.checkPermission("android.permission.ACCESS_FINE_LOCATION", this.val$carContext.getPackageName()) == -1;
        boolean z2 = packageManager.checkPermission("android.permission.ACCESS_COARSE_LOCATION", this.val$carContext.getPackageName()) == -1;
        if (z && z2) {
            androidx.car.app.utils.f.f(iOnDoneCallback, "startLocationUpdates", new SecurityException("Location permission(s) not granted."));
        }
        androidx.car.app.utils.f.c(this.this$0.d, iOnDoneCallback, "startLocationUpdates", new a(this.val$carContext, (byte) 2));
    }

    @Override // androidx.car.app.IAppManager
    public void stopLocationUpdates(IOnDoneCallback iOnDoneCallback) {
        androidx.car.app.utils.f.c(this.this$0.d, iOnDoneCallback, "stopLocationUpdates", new a(this.val$carContext, (byte) 1));
    }
}
