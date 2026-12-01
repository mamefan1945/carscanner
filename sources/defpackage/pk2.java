package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pk2 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<pk2> CREATOR = new tl3((byte) 19);
    public final int a;
    public final el2 b;

    public pk2(int i, el2 el2Var) {
        this.a = i;
        this.b = el2Var;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.r(parcel, 2, this.b, i);
        aj2.A(parcel, iZ);
    }
}
