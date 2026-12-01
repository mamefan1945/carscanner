package com.google.android.gms.location;

import android.os.Parcel;
import android.os.Parcelable;
import android.os.SystemClock;
import android.os.WorkSource;
import androidx.work.multiprocess.RemoteWorkManager;
import com.google.android.gms.common.internal.ReflectedParcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.b43;
import defpackage.b93;
import defpackage.d72;
import defpackage.dh2;
import defpackage.e03;
import defpackage.hu0;
import defpackage.m73;
import defpackage.p5;
import defpackage.px2;
import defpackage.qf;
import defpackage.qh;
import defpackage.t10;
import defpackage.ui2;
import java.util.Arrays;
import org.checkerframework.dataflow.qual.Pure;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class LocationRequest extends AbstractSafeParcelable implements ReflectedParcelable {
    public static final Parcelable.Creator<LocationRequest> CREATOR = new qh((byte) 26);

    @Deprecated
    public static final int PRIORITY_BALANCED_POWER_ACCURACY = 102;

    @Deprecated
    public static final int PRIORITY_HIGH_ACCURACY = 100;

    @Deprecated
    public static final int PRIORITY_LOW_POWER = 104;

    @Deprecated
    public static final int PRIORITY_NO_POWER = 105;
    public int a;
    public long b;
    public long c;
    public long d;
    public long e;
    public int f;
    public float g;
    public boolean h;
    public long i;
    public final int j;
    public final int k;
    public final boolean l;
    public final WorkSource m;
    public final m73 n;

    public LocationRequest(int i, long j, long j2, long j3, long j4, long j5, int i2, float f, boolean z, long j6, int i3, int i4, boolean z2, WorkSource workSource, m73 m73Var) {
        this.a = i;
        if (i == 105) {
            this.b = hu0.MAX_VALUE;
        } else {
            this.b = j;
        }
        this.c = j2;
        this.d = j3;
        this.e = j4 == hu0.MAX_VALUE ? j5 : Math.min(Math.max(1L, j4 - SystemClock.elapsedRealtime()), j5);
        this.f = i2;
        this.g = f;
        this.h = z;
        this.i = j6 != -1 ? j6 : j;
        this.j = i3;
        this.k = i4;
        this.l = z2;
        this.m = workSource;
        this.n = m73Var;
    }

    public static String a(long j) {
        String string;
        if (j == hu0.MAX_VALUE) {
            return "∞";
        }
        StringBuilder sb = b93.b;
        synchronized (sb) {
            sb.setLength(0);
            b93.a(j, sb);
            string = sb.toString();
        }
        return string;
    }

    @Deprecated
    public static LocationRequest create() {
        return new LocationRequest(102, t10.MILLIS_IN_HOUR, RemoteWorkManager.DEFAULT_SESSION_TIMEOUT_MILLIS, 0L, hu0.MAX_VALUE, hu0.MAX_VALUE, Integer.MAX_VALUE, qf.HUE_RED, true, t10.MILLIS_IN_HOUR, 0, 0, false, new WorkSource(), null);
    }

    public final boolean equals(Object obj) {
        if (obj instanceof LocationRequest) {
            LocationRequest locationRequest = (LocationRequest) obj;
            if (this.a == locationRequest.a && ((isPassive() || this.b == locationRequest.b) && this.c == locationRequest.c && isBatched() == locationRequest.isBatched() && ((!isBatched() || this.d == locationRequest.d) && this.e == locationRequest.e && this.f == locationRequest.f && this.g == locationRequest.g && this.h == locationRequest.h && this.j == locationRequest.j && this.k == locationRequest.k && this.l == locationRequest.l && this.m.equals(locationRequest.m) && d72.i(this.n, locationRequest.n)))) {
                return true;
            }
        }
        return false;
    }

    @Pure
    public long getDurationMillis() {
        return this.e;
    }

    @Deprecated
    @Pure
    public long getExpirationTime() {
        long jElapsedRealtime = SystemClock.elapsedRealtime();
        long j = this.e;
        long j2 = jElapsedRealtime + j;
        return ((jElapsedRealtime ^ j2) & (j ^ j2)) < 0 ? hu0.MAX_VALUE : j2;
    }

    @Deprecated
    @Pure
    public long getFastestInterval() {
        return getMinUpdateIntervalMillis();
    }

    @Pure
    public int getGranularity() {
        return this.j;
    }

    @Deprecated
    @Pure
    public long getInterval() {
        return getIntervalMillis();
    }

    @Pure
    public long getIntervalMillis() {
        return this.b;
    }

    @Pure
    public long getMaxUpdateAgeMillis() {
        return this.i;
    }

    @Pure
    public long getMaxUpdateDelayMillis() {
        return this.d;
    }

    @Pure
    public int getMaxUpdates() {
        return this.f;
    }

    @Deprecated
    @Pure
    public long getMaxWaitTime() {
        return Math.max(this.d, this.b);
    }

    @Pure
    public float getMinUpdateDistanceMeters() {
        return this.g;
    }

    @Pure
    public long getMinUpdateIntervalMillis() {
        return this.c;
    }

    @Deprecated
    @Pure
    public int getNumUpdates() {
        return getMaxUpdates();
    }

    @Pure
    public int getPriority() {
        return this.a;
    }

    @Deprecated
    @Pure
    public float getSmallestDisplacement() {
        return getMinUpdateDistanceMeters();
    }

    public final int hashCode() {
        return Arrays.hashCode(new Object[]{Integer.valueOf(this.a), Long.valueOf(this.b), Long.valueOf(this.c), this.m});
    }

    @Pure
    public boolean isBatched() {
        long j = this.d;
        return j > 0 && (j >> 1) >= this.b;
    }

    @Deprecated
    @Pure
    public boolean isFastestIntervalExplicitlySet() {
        return true;
    }

    @Pure
    public boolean isPassive() {
        return this.a == 105;
    }

    public boolean isWaitForAccurateLocation() {
        return this.h;
    }

    @Deprecated
    public LocationRequest setExpirationDuration(long j) {
        e03.b(j > 0, "durationMillis must be greater than 0");
        this.e = j;
        return this;
    }

    @Deprecated
    public LocationRequest setExpirationTime(long j) {
        this.e = Math.max(1L, j - SystemClock.elapsedRealtime());
        return this;
    }

    @Deprecated
    public LocationRequest setFastestInterval(long j) {
        e03.c(j >= 0, "illegal fastest interval: %d", Long.valueOf(j));
        this.c = j;
        return this;
    }

    @Deprecated
    public LocationRequest setInterval(long j) {
        e03.b(j >= 0, "intervalMillis must be greater than or equal to 0");
        long j2 = this.c;
        long j3 = this.b;
        if (j2 == j3 / 6) {
            this.c = j / 6;
        }
        if (this.i == j3) {
            this.i = j;
        }
        this.b = j;
        return this;
    }

    @Deprecated
    public LocationRequest setMaxWaitTime(long j) {
        e03.c(j >= 0, "illegal max wait time: %d", Long.valueOf(j));
        this.d = j;
        return this;
    }

    @Deprecated
    public LocationRequest setNumUpdates(int i) {
        if (i > 0) {
            this.f = i;
            return this;
        }
        ui2.c(String.valueOf(i).length() + 20, i, "invalid numUpdates: ");
        return null;
    }

    @Deprecated
    public LocationRequest setPriority(int i) {
        px2.y(i);
        this.a = i;
        return this;
    }

    @Deprecated
    public LocationRequest setSmallestDisplacement(float f) {
        if (f >= qf.HUE_RED) {
            this.g = f;
            return this;
        }
        StringBuilder sb = new StringBuilder(String.valueOf(f).length() + 22);
        sb.append("invalid displacement: ");
        sb.append(f);
        throw new IllegalArgumentException(sb.toString());
    }

    @Deprecated
    public LocationRequest setWaitForAccurateLocation(boolean z) {
        this.h = z;
        return this;
    }

    public final String toString() {
        String str;
        StringBuilder sb = new StringBuilder();
        sb.append("Request[");
        if (isPassive()) {
            sb.append(px2.z(this.a));
            if (this.d > 0) {
                sb.append("/");
                b93.a(this.d, sb);
            }
        } else {
            sb.append("@");
            boolean zIsBatched = isBatched();
            long j = this.b;
            if (zIsBatched) {
                b93.a(j, sb);
                sb.append("/");
                b93.a(this.d, sb);
            } else {
                b93.a(j, sb);
            }
            sb.append(" ");
            sb.append(px2.z(this.a));
        }
        if (isPassive() || this.c != this.b) {
            sb.append(", minUpdateInterval=");
            sb.append(a(this.c));
        }
        if (this.g > 0.0d) {
            sb.append(", minUpdateDistance=");
            sb.append(this.g);
        }
        boolean zIsPassive = isPassive();
        long j2 = this.i;
        if (!zIsPassive ? j2 != this.b : j2 != hu0.MAX_VALUE) {
            sb.append(", maxUpdateAge=");
            sb.append(a(this.i));
        }
        if (this.e != hu0.MAX_VALUE) {
            sb.append(", duration=");
            b93.a(this.e, sb);
        }
        if (this.f != Integer.MAX_VALUE) {
            sb.append(", maxUpdates=");
            sb.append(this.f);
        }
        int i = this.k;
        if (i != 0) {
            sb.append(", ");
            if (i == 0) {
                str = "THROTTLE_BACKGROUND";
            } else if (i == 1) {
                str = "THROTTLE_ALWAYS";
            } else {
                if (i != 2) {
                    p5.g();
                    return null;
                }
                str = "THROTTLE_NEVER";
            }
            sb.append(str);
        }
        int i2 = this.j;
        if (i2 != 0) {
            sb.append(", ");
            sb.append(b43.C(i2));
        }
        if (this.h) {
            sb.append(", waitForAccurateLocation");
        }
        if (this.l) {
            sb.append(", bypass");
        }
        WorkSource workSource = this.m;
        if (!dh2.a(workSource)) {
            sb.append(", ");
            sb.append(workSource);
        }
        m73 m73Var = this.n;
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
        int priority = getPriority();
        aj2.x(parcel, 1, 4);
        parcel.writeInt(priority);
        long intervalMillis = getIntervalMillis();
        aj2.x(parcel, 2, 8);
        parcel.writeLong(intervalMillis);
        long minUpdateIntervalMillis = getMinUpdateIntervalMillis();
        aj2.x(parcel, 3, 8);
        parcel.writeLong(minUpdateIntervalMillis);
        int maxUpdates = getMaxUpdates();
        aj2.x(parcel, 6, 4);
        parcel.writeInt(maxUpdates);
        float minUpdateDistanceMeters = getMinUpdateDistanceMeters();
        aj2.x(parcel, 7, 4);
        parcel.writeFloat(minUpdateDistanceMeters);
        long maxUpdateDelayMillis = getMaxUpdateDelayMillis();
        aj2.x(parcel, 8, 8);
        parcel.writeLong(maxUpdateDelayMillis);
        boolean zIsWaitForAccurateLocation = isWaitForAccurateLocation();
        aj2.x(parcel, 9, 4);
        parcel.writeInt(zIsWaitForAccurateLocation ? 1 : 0);
        long durationMillis = getDurationMillis();
        aj2.x(parcel, 10, 8);
        parcel.writeLong(durationMillis);
        long maxUpdateAgeMillis = getMaxUpdateAgeMillis();
        aj2.x(parcel, 11, 8);
        parcel.writeLong(maxUpdateAgeMillis);
        int granularity = getGranularity();
        aj2.x(parcel, 12, 4);
        parcel.writeInt(granularity);
        aj2.x(parcel, 13, 4);
        parcel.writeInt(this.k);
        aj2.x(parcel, 15, 4);
        parcel.writeInt(this.l ? 1 : 0);
        aj2.r(parcel, 16, this.m, i);
        aj2.r(parcel, 17, this.n, i);
        aj2.A(parcel, iZ);
    }

    @Deprecated
    public LocationRequest() {
        this(102, t10.MILLIS_IN_HOUR, RemoteWorkManager.DEFAULT_SESSION_TIMEOUT_MILLIS, 0L, hu0.MAX_VALUE, hu0.MAX_VALUE, Integer.MAX_VALUE, qf.HUE_RED, true, t10.MILLIS_IN_HOUR, 0, 0, false, new WorkSource(), null);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public static final long IMPLICIT_MAX_UPDATE_AGE = -1;
        public static final long IMPLICIT_MIN_UPDATE_INTERVAL = -1;
        public int a;
        public long b;
        public long c;
        public long d;
        public long e;
        public int f;
        public float g;
        public boolean h;
        public long i;
        public int j;
        public int k;
        public boolean l;
        public WorkSource m;
        public final m73 n;

        public Builder(LocationRequest locationRequest) {
            int i;
            boolean z;
            m73 m73Var;
            this(locationRequest.getPriority(), locationRequest.getIntervalMillis());
            setMinUpdateIntervalMillis(locationRequest.getMinUpdateIntervalMillis());
            setMaxUpdateDelayMillis(locationRequest.getMaxUpdateDelayMillis());
            setDurationMillis(locationRequest.getDurationMillis());
            setMaxUpdates(locationRequest.getMaxUpdates());
            setMinUpdateDistanceMeters(locationRequest.getMinUpdateDistanceMeters());
            setWaitForAccurateLocation(locationRequest.isWaitForAccurateLocation());
            setMaxUpdateAgeMillis(locationRequest.getMaxUpdateAgeMillis());
            setGranularity(locationRequest.getGranularity());
            int i2 = locationRequest.k;
            if (i2 != 0 && i2 != 1) {
                i = 2;
                if (i2 != 2) {
                    i = i2;
                    z = false;
                }
                e03.c(z, "throttle behavior %d must be a ThrottleBehavior.THROTTLE_* constant", Integer.valueOf(i));
                this.k = i2;
                this.l = locationRequest.l;
                this.m = locationRequest.m;
                m73Var = locationRequest.n;
                if (m73Var != null || m73Var.f == null) {
                    this.n = m73Var;
                } else {
                    p5.g();
                    throw null;
                }
            }
            i = i2;
            z = true;
            e03.c(z, "throttle behavior %d must be a ThrottleBehavior.THROTTLE_* constant", Integer.valueOf(i));
            this.k = i2;
            this.l = locationRequest.l;
            this.m = locationRequest.m;
            m73Var = locationRequest.n;
            if (m73Var != null) {
            }
            this.n = m73Var;
        }

        public LocationRequest build() {
            int i = this.a;
            long j = this.b;
            long jMin = this.c;
            if (jMin == -1) {
                jMin = j;
            } else if (i != 105) {
                jMin = Math.min(jMin, j);
            }
            long jMax = Math.max(this.d, this.b);
            long j2 = jMin;
            long j3 = this.e;
            int i2 = this.f;
            float f = this.g;
            boolean z = this.h;
            long j4 = this.i;
            if (j4 == -1) {
                j4 = this.b;
            }
            return new LocationRequest(i, j, j2, jMax, hu0.MAX_VALUE, j3, i2, f, z, j4, this.j, this.k, this.l, new WorkSource(this.m), this.n);
        }

        public Builder setDurationMillis(long j) {
            e03.b(j > 0, "durationMillis must be greater than 0");
            this.e = j;
            return this;
        }

        public Builder setGranularity(int i) {
            int i2;
            boolean z;
            if (i != 0 && i != 1) {
                i2 = 2;
                if (i != 2) {
                    i2 = i;
                    z = false;
                }
                e03.c(z, "granularity %d must be a Granularity.GRANULARITY_* constant", Integer.valueOf(i2));
                this.j = i;
                return this;
            }
            i2 = i;
            z = true;
            e03.c(z, "granularity %d must be a Granularity.GRANULARITY_* constant", Integer.valueOf(i2));
            this.j = i;
            return this;
        }

        public Builder setIntervalMillis(long j) {
            e03.b(j >= 0, "intervalMillis must be greater than or equal to 0");
            this.b = j;
            return this;
        }

        public Builder setMaxUpdateAgeMillis(long j) {
            boolean z = true;
            if (j != -1 && j < 0) {
                z = false;
            }
            e03.b(z, "maxUpdateAgeMillis must be greater than or equal to 0, or IMPLICIT_MAX_UPDATE_AGE");
            this.i = j;
            return this;
        }

        public Builder setMaxUpdateDelayMillis(long j) {
            e03.b(j >= 0, "maxUpdateDelayMillis must be greater than or equal to 0");
            this.d = j;
            return this;
        }

        public Builder setMaxUpdates(int i) {
            e03.b(i > 0, "maxUpdates must be greater than 0");
            this.f = i;
            return this;
        }

        public Builder setMinUpdateDistanceMeters(float f) {
            e03.b(f >= qf.HUE_RED, "minUpdateDistanceMeters must be greater than or equal to 0");
            this.g = f;
            return this;
        }

        public Builder setMinUpdateIntervalMillis(long j) {
            boolean z = true;
            if (j != -1 && j < 0) {
                z = false;
            }
            e03.b(z, "minUpdateIntervalMillis must be greater than or equal to 0, or IMPLICIT_MIN_UPDATE_INTERVAL");
            this.c = j;
            return this;
        }

        public Builder setPriority(int i) {
            px2.y(i);
            this.a = i;
            return this;
        }

        public Builder setWaitForAccurateLocation(boolean z) {
            this.h = z;
            return this;
        }

        public Builder(long j) {
            this.a = 102;
            this.c = -1L;
            this.d = 0L;
            this.e = hu0.MAX_VALUE;
            this.f = Integer.MAX_VALUE;
            this.g = qf.HUE_RED;
            this.h = true;
            this.i = -1L;
            this.j = 0;
            this.k = 0;
            this.l = false;
            this.m = null;
            this.n = null;
            setIntervalMillis(j);
        }

        public Builder(int i, long j) {
            this(j);
            setPriority(i);
        }
    }
}
