package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ar extends AbstractSafeParcelable {
    public static final Parcelable.Creator<ar> CREATOR = new eo2((byte) 20);
    public final sm1 a;
    public final boolean b;
    public final boolean c;
    public final int[] d;
    public final int e;
    public final int[] f;

    public ar(sm1 sm1Var, boolean z, boolean z2, int[] iArr, int i, int[] iArr2) {
        this.a = sm1Var;
        this.b = z;
        this.c = z2;
        this.d = iArr;
        this.e = i;
        this.f = iArr2;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.r(parcel, 1, this.a, i);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(this.b ? 1 : 0);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(this.c ? 1 : 0);
        int[] iArr = this.d;
        if (iArr != null) {
            int iZ2 = aj2.z(parcel, 4);
            parcel.writeIntArray(iArr);
            aj2.A(parcel, iZ2);
        }
        aj2.x(parcel, 5, 4);
        parcel.writeInt(this.e);
        int[] iArr2 = this.f;
        if (iArr2 != null) {
            int iZ3 = aj2.z(parcel, 6);
            parcel.writeIntArray(iArr2);
            aj2.A(parcel, iZ3);
        }
        aj2.A(parcel, iZ);
    }
}
