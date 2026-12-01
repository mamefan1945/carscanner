package defpackage;

import android.os.IBinder;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jz2 extends bj2 {
    public jz2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.client.IAdManagerCreator", (byte) 5);
    }

    public final IBinder s1(m81 m81Var, hk3 hk3Var, String str, rv2 rv2Var, int i) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        sq2.c(parcelI1, hk3Var);
        parcelI1.writeString(str);
        sq2.e(parcelI1, rv2Var);
        parcelI1.writeInt(250505300);
        parcelI1.writeInt(i);
        Parcel parcelM1 = m1(parcelI1, 2);
        IBinder strongBinder = parcelM1.readStrongBinder();
        parcelM1.recycle();
        return strongBinder;
    }
}
