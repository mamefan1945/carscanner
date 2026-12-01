package defpackage;

import android.os.Parcel;
import com.google.android.gms.maps.model.Tile;
import com.google.android.gms.maps.model.TileProvider;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rn2 extends jj2 implements zq2 {
    public static final /* synthetic */ int c = 0;
    public final /* synthetic */ TileProvider b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public rn2(TileProvider tileProvider) {
        super("com.google.android.gms.maps.model.internal.ITileProviderDelegate", (byte) 4);
        this.b = tileProvider;
    }

    @Override // defpackage.jj2
    public final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        if (i != 1) {
            return false;
        }
        int i2 = parcel.readInt();
        int i3 = parcel.readInt();
        int i4 = parcel.readInt();
        qz2.b(parcel);
        Tile tile = this.b.getTile(i2, i3, i4);
        parcel2.writeNoException();
        if (tile == null) {
            parcel2.writeInt(0);
            return true;
        }
        parcel2.writeInt(1);
        tile.writeToParcel(parcel2, 1);
        return true;
    }

    @Override // defpackage.zq2
    public final Tile s0(int i, int i2, int i3) {
        return this.b.getTile(i, i2, i3);
    }
}
