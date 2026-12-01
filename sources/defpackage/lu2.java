package defpackage;

import android.os.IBinder;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lu2 extends bj2 implements tu2 {
    public lu2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.client.IAdListener", (byte) 5);
    }

    @Override // defpackage.tu2
    public final void j() {
        Parcel parcelI1 = i1();
        parcelI1.writeInt(1);
        n1(parcelI1, 2);
    }
}
