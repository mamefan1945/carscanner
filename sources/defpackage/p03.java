package defpackage;

import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p03 extends jj2 {
    public final bj3 b;

    public p03(bj3 bj3Var) {
        super("com.google.android.apps.play.billingtestcompanion.aidl.IBillingOverrideServiceCallback", (byte) 1);
        this.b = bj3Var;
    }

    @Override // defpackage.jj2
    public final boolean j1(int i, Parcel parcel, Parcel parcel2) {
        if (i != 1) {
            return false;
        }
        int i2 = parcel.readInt();
        np2.b(parcel);
        this.b.a(Integer.valueOf(i2));
        return true;
    }
}
