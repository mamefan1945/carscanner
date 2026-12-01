package com.google.android.gms.common;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.aj2;
import defpackage.d72;
import defpackage.eo2;
import defpackage.g9;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Feature extends AbstractSafeParcelable {
    public static final Parcelable.Creator<Feature> CREATOR = new eo2(1);
    public final String a;
    public final int b;
    public final long c;
    public final boolean d;

    public Feature(String str, int i, long j, boolean z) {
        this.a = str;
        this.b = i;
        this.c = j;
        this.d = z;
    }

    public final boolean equals(Object obj) {
        if (obj instanceof Feature) {
            Feature feature = (Feature) obj;
            if (d72.i(getName(), feature.getName()) && getVersion() == feature.getVersion() && getIsFullyRolledOut() == feature.getIsFullyRolledOut()) {
                return true;
            }
        }
        return false;
    }

    public boolean getIsFullyRolledOut() {
        return this.d;
    }

    public String getName() {
        return this.a;
    }

    public long getVersion() {
        long j = this.c;
        return j == -1 ? this.b : j;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{getName(), Long.valueOf(getVersion()), Boolean.valueOf(getIsFullyRolledOut())});
    }

    public final String toString() {
        g9 g9Var = new g9(this);
        g9Var.o(getName(), AppMeasurementSdk.ConditionalUserProperty.NAME);
        g9Var.o(Long.valueOf(getVersion()), "version");
        g9Var.o(Boolean.valueOf(getIsFullyRolledOut()), "is_fully_rolled_out");
        return g9Var.toString();
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 1, getName());
        aj2.x(parcel, 2, 4);
        parcel.writeInt(this.b);
        long version = getVersion();
        aj2.x(parcel, 3, 8);
        parcel.writeLong(version);
        boolean isFullyRolledOut = getIsFullyRolledOut();
        aj2.x(parcel, 4, 4);
        parcel.writeInt(isFullyRolledOut ? 1 : 0);
        aj2.A(parcel, iZ);
    }

    public Feature(String str, int i, long j) {
        this(str, i, j, false);
    }

    public Feature(String str, long j) {
        this(str, -1, j, false);
    }

    public Feature(String str, long j, boolean z) {
        this(str, -1, j, z);
    }
}
