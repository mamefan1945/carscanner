package defpackage;

import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ov2 extends bj2 implements jw2 {
    @Override // defpackage.jw2
    public final void G(oh3 oh3Var, int i) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, oh3Var);
        parcelI1.writeInt(i);
        n1(parcelI1, 5);
    }

    @Override // defpackage.jw2
    public final void U0(oh3 oh3Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, oh3Var);
        n1(parcelI1, 1);
    }

    @Override // defpackage.jw2
    public final boolean c() {
        Parcel parcelM1 = m1(i1(), 3);
        ClassLoader classLoader = sq2.a;
        boolean z = parcelM1.readInt() != 0;
        parcelM1.recycle();
        return z;
    }
}
