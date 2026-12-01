package com.google.android.gms.location;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.b43;
import defpackage.b93;
import defpackage.d72;
import defpackage.hu0;
import defpackage.m73;
import defpackage.qh;
import java.util.Arrays;
import org.checkerframework.dataflow.qual.Pure;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LastLocationRequest extends AbstractSafeParcelable {
    public static final Parcelable.Creator<LastLocationRequest> CREATOR = new qh((byte) 23);
    public final long a;
    public final int b;
    public final boolean c;
    public final m73 d;

    public LastLocationRequest(long j, int i, boolean z, m73 m73Var) {
        this.a = j;
        this.b = i;
        this.c = z;
        this.d = m73Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof LastLocationRequest)) {
            return false;
        }
        LastLocationRequest lastLocationRequest = (LastLocationRequest) obj;
        return this.a == lastLocationRequest.a && this.b == lastLocationRequest.b && this.c == lastLocationRequest.c && d72.i(this.d, lastLocationRequest.d);
    }

    @Pure
    public int getGranularity() {
        return this.b;
    }

    @Pure
    public long getMaxUpdateAgeMillis() {
        return this.a;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Long.valueOf(this.a), Integer.valueOf(this.b), Boolean.valueOf(this.c)});
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder();
        sb.append("LastLocationRequest[");
        long j = this.a;
        if (j != hu0.MAX_VALUE) {
            sb.append("maxAge=");
            b93.a(j, sb);
        }
        int i = this.b;
        if (i != 0) {
            sb.append(", ");
            sb.append(b43.C(i));
        }
        if (this.c) {
            sb.append(", bypass");
        }
        m73 m73Var = this.d;
        if (m73Var != null) {
            sb.append(", impersonation=");
            sb.append(m73Var);
        }
        sb.append(']');
        return sb.toString();
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        long maxUpdateAgeMillis = getMaxUpdateAgeMillis();
        aj2.x(parcel, 1, 8);
        parcel.writeLong(maxUpdateAgeMillis);
        int granularity = getGranularity();
        aj2.x(parcel, 2, 4);
        parcel.writeInt(granularity);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(this.c ? 1 : 0);
        aj2.r(parcel, 5, this.d, i);
        aj2.A(parcel, iZ);
    }
}
