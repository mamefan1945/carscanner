package defpackage;

import android.os.Parcel;
import com.google.android.gms.maps.model.Tile;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class nq2 extends bj2 implements zq2 {
    @Override // defpackage.zq2
    public final Tile s0(int i, int i2, int i3) {
        Parcel parcelI1 = i1();
        parcelI1.writeInt(i);
        parcelI1.writeInt(i2);
        parcelI1.writeInt(i3);
        Parcel parcelH1 = h1(parcelI1, 1);
        Tile tile = (Tile) qz2.a(parcelH1, Tile.CREATOR);
        parcelH1.recycle();
        return tile;
    }
}
