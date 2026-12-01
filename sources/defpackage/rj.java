package defpackage;

import androidx.car.app.CarContext;
import androidx.car.app.HostDispatcher;
import androidx.car.app.ScreenManager;
import androidx.lifecycle.Lifecycle;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class rj implements dv0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Lifecycle c;

    public /* synthetic */ rj(CarContext carContext, Lifecycle lifecycle) {
        this.a = (byte) 2;
        this.b = carContext;
        this.c = lifecycle;
    }

    @Override // defpackage.dv0
    public final bv0 a() {
        byte b = this.a;
        Lifecycle lifecycle = this.c;
        Object obj = this.b;
        switch (b) {
            case 0:
                String str = CarContext.APP_SERVICE;
                Objects.requireNonNull((HostDispatcher) obj);
                Objects.requireNonNull(lifecycle);
                ny0 ny0Var = new ny0();
                lifecycle.addObserver(new c40(lifecycle, (byte) 1));
                return ny0Var;
            case 1:
                String str2 = CarContext.APP_SERVICE;
                Objects.requireNonNull((HostDispatcher) obj);
                Objects.requireNonNull(lifecycle);
                hz1 hz1Var = new hz1();
                lifecycle.addObserver(new c40(lifecycle, (byte) 3));
                return hz1Var;
            default:
                String str3 = CarContext.APP_SERVICE;
                return new ScreenManager((CarContext) obj, lifecycle);
        }
    }

    public /* synthetic */ rj(CarContext carContext, HostDispatcher hostDispatcher, Lifecycle lifecycle, byte b) {
        this.a = b;
        this.b = hostDispatcher;
        this.c = lifecycle;
    }
}
