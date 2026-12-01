package androidx.car.app;

import defpackage.rk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class d implements rk1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ CarAppBinder b;

    public /* synthetic */ d(CarAppBinder carAppBinder, byte b) {
        this.a = b;
        this.b = carAppBinder;
    }

    @Override // defpackage.rk1
    public final Object a() {
        Object objLambda$onAppResume$2;
        byte b = this.a;
        CarAppBinder carAppBinder = this.b;
        switch (b) {
            case 0:
                return carAppBinder.lambda$onAppPause$3();
            case 1:
                return carAppBinder.lambda$onAppStart$1();
            case 2:
                return carAppBinder.lambda$onAppStop$4();
            default:
                objLambda$onAppResume$2 = carAppBinder.lambda$onAppResume$2();
                return objLambda$onAppResume$2;
        }
    }
}
