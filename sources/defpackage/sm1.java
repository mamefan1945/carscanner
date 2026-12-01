package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sm1 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<sm1> CREATOR = new tl3(26);
    public final int a;
    public final boolean b;
    public final boolean c;
    public final int d;
    public final int e;

    public sm1(int i, boolean z, boolean z2, int i2, int i3) {
        this.a = i;
        this.b = z;
        this.c = z2;
        this.d = i2;
        this.e = i3;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(this.b ? 1 : 0);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(this.c ? 1 : 0);
        aj2.x(parcel, 4, 4);
        parcel.writeInt(this.d);
        aj2.x(parcel, 5, 4);
        parcel.writeInt(this.e);
        aj2.A(parcel, iZ);
    }
}
