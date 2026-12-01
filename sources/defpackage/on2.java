package defpackage;

import android.os.IBinder;
import android.os.IInterface;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class on2 extends jj2 implements wn2 {
    public static wn2 k1(IBinder iBinder) {
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IMarkerDelegate");
        return iInterfaceQueryLocalInterface instanceof wn2 ? (wn2) iInterfaceQueryLocalInterface : new kn2(iBinder, "com.google.android.gms.maps.model.internal.IMarkerDelegate", (byte) 3);
    }
}
