package defpackage;

import android.os.Parcel;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.location.DeviceOrientation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class al3 extends jj2 implements sl3 {
    public static final /* synthetic */ int b = 0;

    @Override // defpackage.jj2
    public final boolean i1(Parcel parcel, int i) {
        ListenerHolder listenerHolder;
        if (i != 1) {
            return false;
        }
        DeviceOrientation deviceOrientation = (DeviceOrientation) pz2.a(parcel, DeviceOrientation.CREATOR);
        pz2.c(parcel);
        t53 t53Var = (t53) this;
        synchronized (t53Var) {
            listenerHolder = t53Var.c;
        }
        listenerHolder.notifyListener(new s53(deviceOrientation));
        return true;
    }
}
