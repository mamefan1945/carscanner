package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class en3 extends bj2 {
    public en3(IBinder iBinder) {
        super(iBinder, "com.google.android.play.core.assetpacks.protocol.IAssetPackExtractionServiceCallback", (byte) 6);
    }

    public final void s1(Bundle bundle) {
        Parcel parcelI1 = i1();
        int i = kh3.a;
        parcelI1.writeInt(1);
        bundle.writeToParcel(parcelI1, 0);
        k1(parcelI1, 3);
    }
}
