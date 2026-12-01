package defpackage;

import android.os.IBinder;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d73 extends bj2 implements r73 {
    public d73(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.client.IVideoController", (byte) 5);
    }

    @Override // defpackage.r73
    public final void N() {
        n1(i1(), 13);
    }

    @Override // defpackage.r73
    public final boolean R() {
        Parcel parcelM1 = m1(i1(), 12);
        ClassLoader classLoader = sq2.a;
        boolean z = parcelM1.readInt() != 0;
        parcelM1.recycle();
        return z;
    }

    @Override // defpackage.r73
    public final void f() {
        n1(i1(), 2);
    }

    @Override // defpackage.r73
    public final void g(boolean z) {
        Parcel parcelI1 = i1();
        ClassLoader classLoader = sq2.a;
        parcelI1.writeInt(z ? 1 : 0);
        n1(parcelI1, 3);
    }

    @Override // defpackage.r73
    public final void h() {
        n1(i1(), 1);
    }

    @Override // defpackage.r73
    public final boolean l() {
        Parcel parcelM1 = m1(i1(), 10);
        ClassLoader classLoader = sq2.a;
        boolean z = parcelM1.readInt() != 0;
        parcelM1.recycle();
        return z;
    }

    @Override // defpackage.r73
    public final int r() {
        Parcel parcelM1 = m1(i1(), 5);
        int i = parcelM1.readInt();
        parcelM1.recycle();
        return i;
    }

    @Override // defpackage.r73
    public final void s(z73 z73Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, z73Var);
        n1(parcelI1, 8);
    }

    @Override // defpackage.r73
    public final boolean x() {
        Parcel parcelM1 = m1(i1(), 4);
        ClassLoader classLoader = sq2.a;
        boolean z = parcelM1.readInt() != 0;
        parcelM1.recycle();
        return z;
    }
}
