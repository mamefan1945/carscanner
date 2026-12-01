package defpackage;

import android.os.Bundle;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class df3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<df3> CREATOR = new ro2(18);
    public Bundle a;
    public Feature[] b;
    public int c;
    public ar d;

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.n(parcel, 1, this.a);
        aj2.u(parcel, 2, this.b, i);
        int i2 = this.c;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i2);
        aj2.r(parcel, 4, this.d, i);
        aj2.A(parcel, iZ);
    }
}
