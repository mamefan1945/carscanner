package androidx.car.app.model;

import android.os.Binder;
import defpackage.rk1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class a implements rk1 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Binder b;

    public /* synthetic */ a(Binder binder, byte b) {
        this.a = b;
        this.b = binder;
    }

    @Override // defpackage.rk1
    public final Object a() {
        byte b = this.a;
        Binder binder = this.b;
        switch (b) {
            case 0:
                return ((AlertCallbackDelegateImpl.AlertCallbackStub) binder).lambda$onAlertDismissed$1();
            case 1:
                return ((OnClickDelegateImpl.OnClickListenerStub) binder).lambda$onClick$0();
            default:
                return ((OnContentRefreshDelegateImpl.OnContentRefreshListenerStub) binder).lambda$onContentRefreshRequested$0();
        }
    }
}
