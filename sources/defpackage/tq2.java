package defpackage;

import android.os.Parcel;
import com.google.android.gms.ads.admanager.AppEventListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tq2 extends rq2 implements x13 {
    public static final /* synthetic */ int b = 0;
    public final AppEventListener a;

    public tq2(AppEventListener appEventListener) {
        super("com.google.android.gms.ads.internal.client.IAppEventListener");
        this.a = appEventListener;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i != 1) {
            return false;
        }
        String string = parcel.readString();
        String string2 = parcel.readString();
        sq2.b(parcel);
        this.a.onAppEvent(string, string2);
        parcel2.writeNoException();
        return true;
    }
}
