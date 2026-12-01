package defpackage;

import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import com.google.android.gms.location.Geofence;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r83 extends AbstractSafeParcelable implements Geofence {
    public static final Parcelable.Creator<r83> CREATOR = new ro2((byte) 11);
    public final String a;
    public final long b;
    public final short c;
    public final double d;
    public final double e;
    public final float f;
    public final int g;
    public final int h;
    public final int i;

    public r83(String str, int i, short s, double d, double d2, float f, long j, int i2, int i3) {
        if (str == null || str.length() > 100) {
            jj1.h("requestId is null or too long: ".concat(String.valueOf(str)));
            throw null;
        }
        if (f <= qf.HUE_RED) {
            StringBuilder sb = new StringBuilder(String.valueOf(f).length() + 16);
            sb.append("invalid radius: ");
            sb.append(f);
            throw new IllegalArgumentException(sb.toString());
        }
        if (d > 90.0d || d < -90.0d) {
            StringBuilder sb2 = new StringBuilder(String.valueOf(d).length() + 18);
            sb2.append("invalid latitude: ");
            sb2.append(d);
            throw new IllegalArgumentException(sb2.toString());
        }
        if (d2 > 180.0d || d2 < -180.0d) {
            StringBuilder sb3 = new StringBuilder(String.valueOf(d2).length() + 19);
            sb3.append("invalid longitude: ");
            sb3.append(d2);
            throw new IllegalArgumentException(sb3.toString());
        }
        int i4 = i & 7;
        if (i4 == 0) {
            ui2.c(String.valueOf(i).length() + 35, i, "No supported transition specified: ");
            throw null;
        }
        this.c = s;
        this.a = str;
        this.d = d;
        this.e = d2;
        this.f = f;
        this.b = j;
        this.g = i4;
        this.h = i2;
        this.i = i3;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof r83) {
            r83 r83Var = (r83) obj;
            if (this.f == r83Var.f && this.d == r83Var.d && this.e == r83Var.e && this.c == r83Var.c && this.g == r83Var.g) {
                return true;
            }
        }
        return false;
    }

    @Override // com.google.android.gms.location.Geofence
    public final long getExpirationTime() {
        return this.b;
    }

    @Override // com.google.android.gms.location.Geofence
    public final double getLatitude() {
        return this.d;
    }

    @Override // com.google.android.gms.location.Geofence
    public final int getLoiteringDelay() {
        return this.i;
    }

    @Override // com.google.android.gms.location.Geofence
    public final double getLongitude() {
        return this.e;
    }

    @Override // com.google.android.gms.location.Geofence
    public final int getNotificationResponsiveness() {
        return this.h;
    }

    @Override // com.google.android.gms.location.Geofence
    public final float getRadius() {
        return this.f;
    }

    @Override // com.google.android.gms.location.Geofence
    public final String getRequestId() {
        return this.a;
    }

    @Override // com.google.android.gms.location.Geofence
    public final int getTransitionTypes() {
        return this.g;
    }

    public final int hashCode() {
        long jDoubleToLongBits = Double.doubleToLongBits(this.d);
        long jDoubleToLongBits2 = Double.doubleToLongBits(this.e);
        return ((((Float.floatToIntBits(this.f) + ((((((int) (jDoubleToLongBits ^ (jDoubleToLongBits >>> 32))) + 31) * 31) + ((int) (jDoubleToLongBits2 ^ (jDoubleToLongBits2 >>> 32)))) * 31)) * 31) + this.c) * 31) + this.g;
    }

    public final String toString() {
        String str;
        Locale locale = Locale.US;
        short s = this.c;
        if (s != -1) {
            str = s != 1 ? "UNKNOWN" : "CIRCLE";
        } else {
            str = "INVALID";
        }
        return String.format(locale, "Geofence[%s id:%s transitions:%d %.6f, %.6f %.0fm, resp=%ds, dwell=%dms, @%d]", str, this.a.replaceAll("\\p{C}", "?"), Integer.valueOf(this.g), Double.valueOf(this.d), Double.valueOf(this.e), Float.valueOf(this.f), Integer.valueOf(this.h / 1000), Integer.valueOf(this.i), Long.valueOf(this.b));
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 1, this.a);
        aj2.x(parcel, 2, 8);
        parcel.writeLong(this.b);
        aj2.x(parcel, 3, 4);
        parcel.writeInt(this.c);
        aj2.x(parcel, 4, 8);
        parcel.writeDouble(this.d);
        aj2.x(parcel, 5, 8);
        parcel.writeDouble(this.e);
        aj2.x(parcel, 6, 4);
        parcel.writeFloat(this.f);
        aj2.x(parcel, 7, 4);
        parcel.writeInt(this.g);
        aj2.x(parcel, 8, 4);
        parcel.writeInt(this.h);
        aj2.x(parcel, 9, 4);
        parcel.writeInt(this.i);
        aj2.A(parcel, iZ);
    }
}
