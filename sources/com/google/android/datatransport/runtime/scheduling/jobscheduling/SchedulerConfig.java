package com.google.android.datatransport.runtime.scheduling.jobscheduling;

import android.app.job.JobInfo;
import androidx.work.WorkRequest;
import com.google.android.datatransport.Priority;
import com.google.android.datatransport.runtime.time.Clock;
import defpackage.cs;
import defpackage.my1;
import defpackage.t10;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class SchedulerConfig {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public Clock a;
        public HashMap b = new HashMap();

        public Builder addConfig(Priority priority, ConfigValue configValue) {
            this.b.put(priority, configValue);
            return this;
        }

        public SchedulerConfig build() {
            if (this.a == null) {
                cs.h("missing required property: clock");
                return null;
            }
            if (this.b.keySet().size() < Priority.values().length) {
                my1.k("Not all priorities have been configured");
                return null;
            }
            HashMap map = this.b;
            this.b = new HashMap();
            return new a(this.a, map);
        }

        public Builder setClock(Clock clock) {
            this.a = clock;
            return this;
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class ConfigValue {

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static abstract class Builder {
            public abstract ConfigValue build();

            public abstract Builder setDelta(long j);

            public abstract Builder setFlags(Set<Flag> set);

            public abstract Builder setMaxAllowedDelay(long j);
        }

        public static Builder builder() {
            b bVar = new b();
            bVar.setFlags(Collections.EMPTY_SET);
            return bVar;
        }

        public abstract long a();

        public abstract Set b();

        public abstract long c();
    }

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Flag {
        public static final Flag DEVICE_CHARGING;
        public static final Flag DEVICE_IDLE;
        public static final Flag NETWORK_UNMETERED;
        public static final /* synthetic */ Flag[] a;

        static {
            Flag flag = new Flag("NETWORK_UNMETERED", 0);
            NETWORK_UNMETERED = flag;
            Flag flag2 = new Flag("DEVICE_IDLE", 1);
            DEVICE_IDLE = flag2;
            Flag flag3 = new Flag("DEVICE_CHARGING", 2);
            DEVICE_CHARGING = flag3;
            a = new Flag[]{flag, flag2, flag3};
        }

        public static Flag valueOf(String str) {
            return (Flag) Enum.valueOf(Flag.class, str);
        }

        public static Flag[] values() {
            return (Flag[]) a.clone();
        }
    }

    public static Builder builder() {
        return new Builder();
    }

    public static SchedulerConfig getDefault(Clock clock) {
        return builder().addConfig(Priority.DEFAULT, ConfigValue.builder().setDelta(WorkRequest.DEFAULT_BACKOFF_DELAY_MILLIS).setMaxAllowedDelay(t10.MILLIS_IN_DAY).build()).addConfig(Priority.HIGHEST, ConfigValue.builder().setDelta(1000L).setMaxAllowedDelay(t10.MILLIS_IN_DAY).build()).addConfig(Priority.VERY_LOW, ConfigValue.builder().setDelta(t10.MILLIS_IN_DAY).setMaxAllowedDelay(t10.MILLIS_IN_DAY).setFlags(Collections.unmodifiableSet(new HashSet(Arrays.asList(Flag.DEVICE_IDLE)))).build()).setClock(clock).build();
    }

    public abstract Clock a();

    public abstract Map b();

    public JobInfo.Builder configureJob(JobInfo.Builder builder, Priority priority, long j, int i, boolean z) {
        builder.setMinimumLatency(getScheduleDelay(priority, j, i, z));
        Set setB = ((ConfigValue) b().get(priority)).b();
        if (setB.contains(Flag.NETWORK_UNMETERED)) {
            builder.setRequiredNetworkType(2);
        } else {
            builder.setRequiredNetworkType(1);
        }
        if (setB.contains(Flag.DEVICE_CHARGING)) {
            builder.setRequiresCharging(true);
        }
        if (setB.contains(Flag.DEVICE_IDLE)) {
            builder.setRequiresDeviceIdle(true);
        }
        return builder;
    }

    public Set<Flag> getFlags(Priority priority) {
        return ((ConfigValue) b().get(priority)).b();
    }

    public long getScheduleDelay(Priority priority, long j, int i, boolean z) {
        long time = j - a().getTime();
        ConfigValue configValue = (ConfigValue) b().get(priority);
        long jA = z ? 1L : configValue.a();
        int i2 = i - 1;
        return Math.min(Math.max((long) (Math.pow(3.0d, i2) * jA * Math.max(1.0d, Math.log(10000.0d) / Math.log((jA > 1 ? jA : 2L) * ((long) i2)))), time), configValue.c());
    }

    public JobInfo.Builder configureJob(JobInfo.Builder builder, Priority priority, long j, int i) {
        return configureJob(builder, priority, j, i, false);
    }

    public long getScheduleDelay(Priority priority, long j, int i) {
        return getScheduleDelay(priority, j, i, false);
    }
}
