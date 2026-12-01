package com.google.android.gms.location;

import android.os.Parcel;
import android.os.Parcelable;
import android.os.WorkSource;
import androidx.core.view.accessibility.d;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.b43;
import defpackage.b93;
import defpackage.d72;
import defpackage.dh2;
import defpackage.eo2;
import defpackage.hu0;
import defpackage.m73;
import defpackage.p5;
import defpackage.px2;
import java.util.Arrays;
import org.checkerframework.dataflow.qual.Pure;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CurrentLocationRequest extends AbstractSafeParcelable {
    public static final Parcelable.Creator<CurrentLocationRequest> CREATOR = new eo2((byte) 18);
    public final long a;
    public final int b;
    public final int c;
    public final long d;
    public final boolean e;
    public final int f;
    public final WorkSource g;
    public final m73 h;

    public CurrentLocationRequest(long j, int i, int i2, long j2, boolean z, int i3, WorkSource workSource, m73 m73Var) {
        this.a = j;
        this.b = i;
        this.c = i2;
        this.d = j2;
        this.e = z;
        this.f = i3;
        this.g = workSource;
        this.h = m73Var;
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof CurrentLocationRequest)) {
            return false;
        }
        CurrentLocationRequest currentLocationRequest = (CurrentLocationRequest) obj;
        return this.a == currentLocationRequest.a && this.b == currentLocationRequest.b && this.c == currentLocationRequest.c && this.d == currentLocationRequest.d && this.e == currentLocationRequest.e && this.f == currentLocationRequest.f && d72.i(this.g, currentLocationRequest.g) && d72.i(this.h, currentLocationRequest.h);
    }

    @Pure
    public long getDurationMillis() {
        return this.d;
    }

    @Pure
    public int getGranularity() {
        return this.b;
    }

    @Pure
    public long getMaxUpdateAgeMillis() {
        return this.a;
    }

    @Pure
    public int getPriority() {
        return this.c;
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Long.valueOf(this.a), Integer.valueOf(this.b), Integer.valueOf(this.c), Long.valueOf(this.d)});
    }

    public final String toString() {
        String str;
        StringBuilder sb = new StringBuilder();
        sb.append("CurrentLocationRequest[");
        sb.append(px2.z(this.c));
        long j = this.a;
        if (j != hu0.MAX_VALUE) {
            sb.append(", maxAge=");
            b93.a(j, sb);
        }
        long j2 = this.d;
        if (j2 != hu0.MAX_VALUE) {
            sb.append(", duration=");
            sb.append(j2);
            sb.append(d.MATH_TAG_STRING_LITERAL);
        }
        int i = this.b;
        if (i != 0) {
            sb.append(", ");
            sb.append(b43.C(i));
        }
        if (this.e) {
            sb.append(", bypass");
        }
        int i2 = this.f;
        if (i2 != 0) {
            sb.append(", ");
            if (i2 == 0) {
                str = "THROTTLE_BACKGROUND";
            } else if (i2 == 1) {
                str = "THROTTLE_ALWAYS";
            } else {
                if (i2 != 2) {
                    p5.g();
                    return null;
                }
                str = "THROTTLE_NEVER";
            }
            sb.append(str);
        }
        WorkSource workSource = this.g;
        if (!dh2.a(workSource)) {
            sb.append(", workSource=");
            sb.append(workSource);
        }
        m73 m73Var = this.h;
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
        int priority = getPriority();
        aj2.x(parcel, 3, 4);
        parcel.writeInt(priority);
        long durationMillis = getDurationMillis();
        aj2.x(parcel, 4, 8);
        parcel.writeLong(durationMillis);
        aj2.x(parcel, 5, 4);
        parcel.writeInt(this.e ? 1 : 0);
        aj2.r(parcel, 6, this.g, i);
        aj2.x(parcel, 7, 4);
        parcel.writeInt(this.f);
        aj2.r(parcel, 9, this.h, i);
        aj2.A(parcel, iZ);
    }
}
