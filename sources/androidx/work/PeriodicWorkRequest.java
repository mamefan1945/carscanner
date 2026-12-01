package androidx.work;

import defpackage.d72;
import defpackage.e1;
import defpackage.hu0;
import defpackage.jj1;
import java.time.Duration;
import java.util.concurrent.TimeUnit;
import kotlin.reflect.KClass;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class PeriodicWorkRequest extends WorkRequest {
    public static final Companion Companion = new Companion(0);
    public static final long MIN_PERIODIC_FLEX_MILLIS = 300000;
    public static final long MIN_PERIODIC_INTERVAL_MILLIS = 900000;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        private Companion() {
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder extends WorkRequest.Builder<Builder, PeriodicWorkRequest> {
        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(KClass<? extends ListenableWorker> kClass, long j, TimeUnit timeUnit, long j2, TimeUnit timeUnit2) {
            super(d72.j(kClass));
            kClass.getClass();
            timeUnit.getClass();
            timeUnit2.getClass();
            this.c.setPeriodic(timeUnit.toMillis(j), timeUnit2.toMillis(j2));
        }

        @Override // androidx.work.WorkRequest.Builder
        public final WorkRequest a() {
            if (this.a && this.c.constraints.requiresDeviceIdle()) {
                jj1.h("Cannot set backoff criteria on an idle mode job");
                return null;
            }
            if (!this.c.expedited) {
                return new PeriodicWorkRequest(this.b, this.c, this.d);
            }
            jj1.h("PeriodicWorkRequests cannot be expedited");
            return null;
        }

        public final Builder clearNextScheduleTimeOverride() {
            this.c.setNextScheduleTimeOverride(hu0.MAX_VALUE);
            this.c.setNextScheduleTimeOverrideGeneration(1);
            return this;
        }

        public final Builder setNextScheduleTimeOverride(long j) {
            if (j == hu0.MAX_VALUE) {
                jj1.h("Cannot set Long.MAX_VALUE as the schedule override time");
                return null;
            }
            this.c.setNextScheduleTimeOverride(j);
            this.c.setNextScheduleTimeOverrideGeneration(1);
            return this;
        }

        @Override // androidx.work.WorkRequest.Builder
        public final WorkRequest.Builder b() {
            return this;
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(KClass<? extends ListenableWorker> kClass, long j, TimeUnit timeUnit) {
            super(d72.j(kClass));
            kClass.getClass();
            timeUnit.getClass();
            this.c.setPeriodic(timeUnit.toMillis(j));
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(Class<? extends ListenableWorker> cls, Duration duration) {
            super(cls);
            cls.getClass();
            duration.getClass();
            this.c.setPeriodic(e1.g0(duration));
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(KClass<? extends ListenableWorker> kClass, Duration duration) {
            super(d72.j(kClass));
            kClass.getClass();
            duration.getClass();
            this.c.setPeriodic(e1.g0(duration));
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(Class<? extends ListenableWorker> cls, long j, TimeUnit timeUnit, long j2, TimeUnit timeUnit2) {
            super(cls);
            cls.getClass();
            timeUnit.getClass();
            timeUnit2.getClass();
            this.c.setPeriodic(timeUnit.toMillis(j), timeUnit2.toMillis(j2));
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(Class<? extends ListenableWorker> cls, long j, TimeUnit timeUnit) {
            super(cls);
            cls.getClass();
            timeUnit.getClass();
            this.c.setPeriodic(timeUnit.toMillis(j));
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(Class<? extends ListenableWorker> cls, Duration duration, Duration duration2) {
            super(cls);
            cls.getClass();
            duration.getClass();
            duration2.getClass();
            this.c.setPeriodic(e1.g0(duration), e1.g0(duration2));
        }

        /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
        public Builder(KClass<? extends ListenableWorker> kClass, Duration duration, Duration duration2) {
            super(d72.j(kClass));
            kClass.getClass();
            duration.getClass();
            duration2.getClass();
            this.c.setPeriodic(e1.g0(duration), e1.g0(duration2));
        }
    }
}
