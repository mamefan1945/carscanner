package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q01 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<q01> CREATOR = new tl3(20);
    public final int a;
    public final int b;
    public final int c;
    public final long d;
    public final long e;
    public final String f;
    public final String g;
    public final int h;
    public final int i;

    public q01(int i, int i2, int i3, long j, long j2, String str, String str2, int i4, int i5) {
        this.a = i;
        this.b = i2;
        this.c = i3;
        this.d = j;
        this.e = j2;
        this.f = str;
        this.g = str2;
        this.h = i4;
        this.i = i5;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(this.a);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(this.b);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(this.c);
        aj2.x(parcel, 4, 8);
        parcel.writeLong(this.d);
        aj2.x(parcel, 5, 8);
        parcel.writeLong(this.e);
        aj2.s(parcel, 6, this.f);
        aj2.s(parcel, 7, this.g);
        aj2.x(parcel, 8, 4);
        parcel.writeInt(this.h);
        aj2.x(parcel, 9, 4);
        parcel.writeInt(this.i);
        aj2.A(parcel, iZ);
    }
}
