package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hj2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<hj2> CREATOR = new tl3((byte) 18);
    public final int a;
    public final String b;
    public final long c;
    public final int d;
    public final boolean e;

    public hj2(int i, String str, long j, int i2, boolean z) {
        this.a = i;
        this.b = str;
        this.c = j;
        this.d = i2;
        this.e = z;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.s(parcel, 2, this.b);
        aj2.x(parcel, 3, 8);
        parcel.writeLong(this.c);
        aj2.x(parcel, 4, 4);
        parcel.writeInt(this.d);
        aj2.x(parcel, 5, 4);
        parcel.writeInt(this.e ? 1 : 0);
        aj2.A(parcel, iZ);
    }
}
