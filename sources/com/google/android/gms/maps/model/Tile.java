package com.google.android.gms.maps.model;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.tl3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Tile extends AbstractSafeParcelable {
    public static final Parcelable.Creator<Tile> CREATOR = new tl3(27);
    public final byte[] data;
    public final int height;
    public final int width;

    public Tile(int i, int i2, byte[] bArr) {
        this.width = i;
        this.height = i2;
        this.data = bArr;
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int i2 = this.width;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(i2);
        int i3 = this.height;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i3);
        byte[] bArr = this.data;
        if (bArr != null) {
            int iZ2 = aj2.z(parcel, 4);
            parcel.writeByteArray(bArr);
            aj2.A(parcel, iZ2);
        }
        aj2.A(parcel, iZ);
    }
}
