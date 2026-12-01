package androidx.car.app;

import android.location.Location;
import android.location.LocationListener;
import android.os.Bundle;
import android.os.HandlerThread;
import androidx.lifecycle.Lifecycle;
import defpackage.bv0;
import defpackage.ta;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b implements bv0 {
    public final CarContext a;
    public final IAppManager.Stub b;
    public final HostDispatcher c;
    public final Lifecycle d;
    public final HandlerThread f = new HandlerThread("LocationUpdateThread");
    public final ta e = new LocationListener() { // from class: ta
        @Override // android.location.LocationListener
        public final void onLocationChanged(List list) {
            int size = list.size();
            for (int i = 0; i < size; i++) {
                onLocationChanged((Location) list.get(i));
            }
        }

        @Override // android.location.LocationListener
        public final void onLocationChanged(Location location) {
            this.a.c.dispatch("app", "sendLocation", new o2(location, (byte) 2));
        }

        @Override // android.location.LocationListener
        public final void onFlushComplete(int i) {
        }

        @Override // android.location.LocationListener
        public final void onProviderDisabled(String str) {
        }

        @Override // android.location.LocationListener
        public final void onProviderEnabled(String str) {
        }

        @Override // android.location.LocationListener
        public final void onStatusChanged(String str, int i, Bundle bundle) {
        }
    };

    /* JADX WARN: Type inference failed for: r1v2, types: [ta] */
    public b(CarContext carContext, HostDispatcher hostDispatcher, Lifecycle lifecycle) {
        this.a = carContext;
        this.c = hostDispatcher;
        this.d = lifecycle;
        this.b = new AppManager$1(this, carContext);
    }
}
