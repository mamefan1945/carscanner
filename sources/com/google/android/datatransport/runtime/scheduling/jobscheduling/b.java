package com.google.android.datatransport.runtime.scheduling.jobscheduling;

import defpackage.cs;
import defpackage.my1;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends SchedulerConfig.ConfigValue.Builder {
    public Long a;
    public Long b;
    public Set c;

    @Override // com.google.android.datatransport.runtime.scheduling.jobscheduling.SchedulerConfig.ConfigValue.Builder
    public final SchedulerConfig.ConfigValue build() {
        String strConcat = this.a == null ? " delta" : "";
        if (this.b == null) {
            strConcat = strConcat.concat(" maxAllowedDelay");
        }
        if (this.c == null) {
            strConcat = strConcat.concat(" flags");
        }
        if (strConcat.isEmpty()) {
            return new c(this.a.longValue(), this.b.longValue(), this.c);
        }
        my1.k("Missing required properties:".concat(strConcat));
        return null;
    }

    @Override // com.google.android.datatransport.runtime.scheduling.jobscheduling.SchedulerConfig.ConfigValue.Builder
    public final SchedulerConfig.ConfigValue.Builder setDelta(long j) {
        this.a = Long.valueOf(j);
        return this;
    }

    @Override // com.google.android.datatransport.runtime.scheduling.jobscheduling.SchedulerConfig.ConfigValue.Builder
    public final SchedulerConfig.ConfigValue.Builder setFlags(Set set) {
        if (set != null) {
            this.c = set;
            return this;
        }
        cs.h("Null flags");
        return null;
    }

    @Override // com.google.android.datatransport.runtime.scheduling.jobscheduling.SchedulerConfig.ConfigValue.Builder
    public final SchedulerConfig.ConfigValue.Builder setMaxAllowedDelay(long j) {
        this.b = Long.valueOf(j);
        return this;
    }
}
