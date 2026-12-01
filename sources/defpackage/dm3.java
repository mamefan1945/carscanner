package defpackage;

import android.os.Parcel;
import com.google.android.gms.location.LocationRequest;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dm3 extends bj2 {
    public final void s1(k83 k83Var) {
        Parcel parcelI1 = i1();
        pz2.b(parcelI1, k83Var);
        l1(parcelI1, 59);
    }

    public final void t1(a83 a83Var, LocationRequest locationRequest, i53 i53Var) {
        Parcel parcelI1 = i1();
        pz2.b(parcelI1, a83Var);
        pz2.b(parcelI1, locationRequest);
        parcelI1.writeStrongBinder(i53Var);
        l1(parcelI1, 88);
    }
}
