package com.google.android.gms.maps.model;

import android.os.IBinder;
import android.os.Parcel;
import android.os.Parcelable;
import android.util.Log;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.b2;
import defpackage.d72;
import defpackage.du;
import defpackage.e03;
import defpackage.m81;
import defpackage.qf;
import defpackage.ro2;
import defpackage.wh;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Cap extends AbstractSafeParcelable {
    public static final Parcelable.Creator<Cap> CREATOR = new ro2((byte) 1);
    public final int a;
    public final BitmapDescriptor b;
    public final Float c;

    private Cap(int i, BitmapDescriptor bitmapDescriptor, Float f) {
        boolean z = true;
        boolean z2 = f != null && f.floatValue() > qf.HUE_RED;
        if (i == 3) {
            z = bitmapDescriptor != null && z2;
            i = 3;
        }
        e03.b(z, "Invalid Cap: type=" + i + " bitmapDescriptor=" + bitmapDescriptor + " bitmapRefWidth=" + f);
        this.a = i;
        this.b = bitmapDescriptor;
        this.c = f;
    }

    public final Cap a() {
        int i = this.a;
        if (i == 0) {
            return new wh(0, (byte) 0);
        }
        if (i == 1) {
            return new wh(1, (byte) 2);
        }
        if (i == 2) {
            return new wh(2, (byte) 1);
        }
        if (i != 3) {
            Log.w("Cap", "Unknown Cap type: " + i);
            return this;
        }
        BitmapDescriptor bitmapDescriptor = this.b;
        e03.i("bitmapDescriptor must not be null", bitmapDescriptor != null);
        Float f = this.c;
        e03.i("bitmapRefWidth must not be null", f != null);
        return new du(bitmapDescriptor, f.floatValue());
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Cap)) {
            return false;
        }
        Cap cap = (Cap) obj;
        return this.a == cap.a && d72.i(this.b, cap.b) && d72.i(this.c, cap.c);
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.a), this.b, this.c});
    }

    public String toString() {
        return b2.r(new StringBuilder("[Cap: type="), "]", this.a);
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 2, 4);
        parcel.writeInt(this.a);
        BitmapDescriptor bitmapDescriptor = this.b;
        aj2.p(parcel, 3, bitmapDescriptor == null ? null : bitmapDescriptor.zza().asBinder());
        aj2.o(parcel, 4, this.c);
        aj2.A(parcel, iZ);
    }

    public Cap(int i, IBinder iBinder, Float f) {
        this(i, iBinder == null ? null : new BitmapDescriptor(m81.k1(iBinder)), f);
    }

    public Cap(int i) {
        this(i, (BitmapDescriptor) null, (Float) null);
    }

    public Cap(BitmapDescriptor bitmapDescriptor, float f) {
        this(3, bitmapDescriptor, Float.valueOf(f));
    }
}
