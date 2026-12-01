package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class da3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<da3> CREATOR = new ro2(12);
    public final int a;
    public final int b;
    public final String c;

    public da3(int i, int i2, String str) {
        this.a = i;
        this.b = i2;
        this.c = str;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(this.b);
        aj2.s(parcel, 3, this.c);
        aj2.A(parcel, iZ);
    }
}
