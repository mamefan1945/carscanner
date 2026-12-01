package androidx.car.app;

import defpackage.rk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class a implements rk1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ CarContext b;

    public /* synthetic */ a(CarContext carContext, byte b) {
        this.a = b;
        this.b = carContext;
    }

    @Override // defpackage.rk1
    public final Object a() {
        byte b = this.a;
        CarContext carContext = this.b;
        switch (b) {
            case 0:
                return AppManager$1.lambda$onBackPressed$0(carContext);
            case 1:
                return AppManager$1.lambda$stopLocationUpdates$2(carContext);
            default:
                return AppManager$1.lambda$startLocationUpdates$1(carContext);
        }
    }
}
