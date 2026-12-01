package androidx.work;

import android.net.NetworkRequest;
import android.net.Uri;
import android.os.Build;
import defpackage.b50;
import defpackage.e1;
import defpackage.im0;
import defpackage.jj1;
import defpackage.l61;
import defpackage.o61;
import defpackage.qw;
import defpackage.uo;
import java.time.Duration;
import java.util.LinkedHashSet;
import java.util.Set;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Constraints {
    public static final Companion Companion = new Companion(0);
    public static final Constraints NONE = new Constraints(null, false, false, false, 15, null);
    public final NetworkType a;
    public final o61 b;
    public final boolean c;
    public final boolean d;
    public final boolean e;
    public final boolean f;
    public final long g;
    public final long h;
    public final Set i;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ContentUriTrigger {
        public final Uri a;
        public final boolean b;

        public ContentUriTrigger(Uri uri, boolean z) {
            uri.getClass();
            this.a = uri;
            this.b = z;
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!ContentUriTrigger.class.equals(obj != null ? obj.getClass() : null)) {
                return false;
            }
            obj.getClass();
            ContentUriTrigger contentUriTrigger = (ContentUriTrigger) obj;
            return this.a.equals(contentUriTrigger.a) && this.b == contentUriTrigger.b;
        }

        public final Uri getUri() {
            return this.a;
        }

        public final int hashCode() {
            return (this.a.hashCode() * 31) + (this.b ? 1231 : 1237);
        }

        public final boolean isTriggeredForDescendants() {
            return this.b;
        }
    }

    public Constraints(o61 o61Var, NetworkType networkType, boolean z, boolean z2, boolean z3, boolean z4, long j, long j2, Set set, int i, qw qwVar) {
        this(o61Var, (i & 2) != 0 ? NetworkType.NOT_REQUIRED : networkType, (i & 4) != 0 ? false : z, (i & 8) != 0 ? false : z2, (i & 16) != 0 ? false : z3, (i & 32) == 0 ? z4 : false, (i & 64) != 0 ? -1L : j, (i & 128) == 0 ? j2 : -1L, (i & 256) != 0 ? b50.INSTANCE : set);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj == null || !Constraints.class.equals(obj.getClass())) {
            return false;
        }
        Constraints constraints = (Constraints) obj;
        if (this.c == constraints.c && this.d == constraints.d && this.e == constraints.e && this.f == constraints.f && this.g == constraints.g && this.h == constraints.h && im0.c(getRequiredNetworkRequest(), constraints.getRequiredNetworkRequest()) && this.a == constraints.a) {
            return im0.c(this.i, constraints.i);
        }
        return false;
    }

    public final long getContentTriggerMaxDelayMillis() {
        return this.h;
    }

    public final long getContentTriggerUpdateDelayMillis() {
        return this.g;
    }

    public final Set<ContentUriTrigger> getContentUriTriggers() {
        return this.i;
    }

    public final NetworkRequest getRequiredNetworkRequest() {
        return (NetworkRequest) this.b.a;
    }

    public final NetworkType getRequiredNetworkType() {
        return this.a;
    }

    public final boolean hasContentUriTriggers() {
        return Build.VERSION.SDK_INT < 24 || !this.i.isEmpty();
    }

    public final int hashCode() {
        int iHashCode = ((((((((this.a.hashCode() * 31) + (this.c ? 1 : 0)) * 31) + (this.d ? 1 : 0)) * 31) + (this.e ? 1 : 0)) * 31) + (this.f ? 1 : 0)) * 31;
        long j = this.g;
        int i = (iHashCode + ((int) (j ^ (j >>> 32)))) * 31;
        long j2 = this.h;
        int iHashCode2 = (this.i.hashCode() + ((i + ((int) (j2 ^ (j2 >>> 32)))) * 31)) * 31;
        NetworkRequest requiredNetworkRequest = getRequiredNetworkRequest();
        return iHashCode2 + (requiredNetworkRequest != null ? requiredNetworkRequest.hashCode() : 0);
    }

    public final boolean requiresBatteryNotLow() {
        return this.e;
    }

    public final boolean requiresCharging() {
        return this.c;
    }

    public final boolean requiresDeviceIdle() {
        return this.d;
    }

    public final boolean requiresStorageNotLow() {
        return this.f;
    }

    public final String toString() {
        return "Constraints{requiredNetworkType=" + this.a + ", requiresCharging=" + this.c + ", requiresDeviceIdle=" + this.d + ", requiresBatteryNotLow=" + this.e + ", requiresStorageNotLow=" + this.f + ", contentTriggerUpdateDelayMillis=" + this.g + ", contentTriggerMaxDelayMillis=" + this.h + ", contentUriTriggers=" + this.i + ", }";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public boolean a;
        public boolean b;
        public o61 c;
        public NetworkType d;
        public boolean e;
        public boolean f;
        public long g;
        public long h;
        public final LinkedHashSet i;

        public Builder(Constraints constraints) {
            constraints.getClass();
            this.c = new o61(null);
            this.d = NetworkType.NOT_REQUIRED;
            this.g = -1L;
            this.h = -1L;
            this.i = new LinkedHashSet();
            this.a = constraints.requiresCharging();
            this.b = constraints.requiresDeviceIdle();
            this.d = constraints.getRequiredNetworkType();
            this.e = constraints.requiresBatteryNotLow();
            this.f = constraints.requiresStorageNotLow();
            if (Build.VERSION.SDK_INT >= 24) {
                this.g = constraints.getContentTriggerUpdateDelayMillis();
                this.h = constraints.getContentTriggerMaxDelayMillis();
                Set<ContentUriTrigger> contentUriTriggers = constraints.getContentUriTriggers();
                contentUriTriggers.getClass();
                this.i = new LinkedHashSet(contentUriTriggers);
            }
        }

        public final Builder addContentUriTrigger(Uri uri, boolean z) {
            uri.getClass();
            this.i.add(new ContentUriTrigger(uri, z));
            return this;
        }

        public final Constraints build() {
            Set setA0;
            long j;
            long j2;
            if (Build.VERSION.SDK_INT >= 24) {
                setA0 = uo.a0(this.i);
                j = this.g;
                j2 = this.h;
            } else {
                setA0 = b50.INSTANCE;
                j = -1;
                j2 = -1;
            }
            return new Constraints(this.c, this.d, this.a, this.b, this.e, this.f, j, j2, setA0);
        }

        public final Builder setRequiredNetworkRequest(NetworkRequest networkRequest, NetworkType networkType) {
            networkRequest.getClass();
            networkType.getClass();
            int i = Build.VERSION.SDK_INT;
            if (i < 28) {
                this.d = networkType;
                return this;
            }
            if (i >= 31) {
                l61.INSTANCE.getClass();
                if (networkRequest.getNetworkSpecifier() != null) {
                    jj1.h("NetworkRequests with NetworkSpecifiers set aren't supported.");
                    return null;
                }
            }
            this.c = new o61(networkRequest);
            this.d = NetworkType.NOT_REQUIRED;
            return this;
        }

        public final Builder setRequiredNetworkType(NetworkType networkType) {
            networkType.getClass();
            this.d = networkType;
            this.c = new o61(null);
            return this;
        }

        public final Builder setRequiresBatteryNotLow(boolean z) {
            this.e = z;
            return this;
        }

        public final Builder setRequiresCharging(boolean z) {
            this.a = z;
            return this;
        }

        public final Builder setRequiresDeviceIdle(boolean z) {
            this.b = z;
            return this;
        }

        public final Builder setRequiresStorageNotLow(boolean z) {
            this.f = z;
            return this;
        }

        public final Builder setTriggerContentMaxDelay(long j, TimeUnit timeUnit) {
            timeUnit.getClass();
            this.h = timeUnit.toMillis(j);
            return this;
        }

        public final Builder setTriggerContentUpdateDelay(long j, TimeUnit timeUnit) {
            timeUnit.getClass();
            this.g = timeUnit.toMillis(j);
            return this;
        }

        public final Builder setTriggerContentMaxDelay(Duration duration) {
            duration.getClass();
            this.h = e1.g0(duration);
            return this;
        }

        public final Builder setTriggerContentUpdateDelay(Duration duration) {
            duration.getClass();
            this.g = e1.g0(duration);
            return this;
        }

        public Builder() {
            this.c = new o61(null);
            this.d = NetworkType.NOT_REQUIRED;
            this.g = -1L;
            this.h = -1L;
            this.i = new LinkedHashSet();
        }
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public Constraints(NetworkType networkType, boolean z, boolean z2, boolean z3) {
        this(networkType, z, false, z2, z3);
        networkType.getClass();
    }

    public /* synthetic */ Constraints(NetworkType networkType, boolean z, boolean z2, boolean z3, boolean z4, int i, qw qwVar) {
        this((i & 1) != 0 ? NetworkType.NOT_REQUIRED : networkType, (i & 2) != 0 ? false : z, (i & 4) != 0 ? false : z2, (i & 8) != 0 ? false : z3, (i & 16) != 0 ? false : z4);
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public Constraints(NetworkType networkType, boolean z, boolean z2, boolean z3, boolean z4) {
        this(networkType, z, z2, z3, z4, -1L, 0L, null, 192, null);
        networkType.getClass();
    }

    public Constraints(NetworkType networkType, boolean z, boolean z2, boolean z3, boolean z4, long j, long j2, Set set, int i, qw qwVar) {
        this((i & 1) != 0 ? NetworkType.NOT_REQUIRED : networkType, (i & 2) != 0 ? false : z, (i & 4) != 0 ? false : z2, (i & 8) != 0 ? false : z3, (i & 16) != 0 ? false : z4, (i & 32) != 0 ? -1L : j, (i & 64) != 0 ? -1L : j2, (i & 128) != 0 ? b50.INSTANCE : set);
    }

    public Constraints(NetworkType networkType, boolean z, boolean z2, boolean z3, boolean z4, long j, long j2, Set<ContentUriTrigger> set) {
        networkType.getClass();
        set.getClass();
        this.b = new o61(null);
        this.a = networkType;
        this.c = z;
        this.d = z2;
        this.e = z3;
        this.f = z4;
        this.g = j;
        this.h = j2;
        this.i = set;
    }

    public /* synthetic */ Constraints(NetworkType networkType, boolean z, boolean z2, boolean z3, int i, qw qwVar) {
        this((i & 1) != 0 ? NetworkType.NOT_REQUIRED : networkType, (i & 2) != 0 ? false : z, (i & 4) != 0 ? false : z2, (i & 8) != 0 ? false : z3);
    }

    public Constraints(o61 o61Var, NetworkType networkType, boolean z, boolean z2, boolean z3, boolean z4, long j, long j2, Set<ContentUriTrigger> set) {
        o61Var.getClass();
        networkType.getClass();
        set.getClass();
        this.b = o61Var;
        this.a = networkType;
        this.c = z;
        this.d = z2;
        this.e = z3;
        this.f = z4;
        this.g = j;
        this.h = j2;
        this.i = set;
    }

    public Constraints(Constraints constraints) {
        constraints.getClass();
        this.c = constraints.c;
        this.d = constraints.d;
        this.b = constraints.b;
        this.a = constraints.a;
        this.e = constraints.e;
        this.f = constraints.f;
        this.i = constraints.i;
        this.g = constraints.g;
        this.h = constraints.h;
    }
}
