package com.google.android.datatransport.runtime.time;

import com.google.android.datatransport.runtime.dagger.internal.Factory;
import com.google.android.datatransport.runtime.dagger.internal.Preconditions;
import defpackage.l22;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TimeModule_UptimeClockFactory implements Factory<Clock> {
    public static TimeModule_UptimeClockFactory create() {
        return l22.a;
    }

    public static Clock uptimeClock() {
        return (Clock) Preconditions.checkNotNullFromProvides(new UptimeClock());
    }

    @Override // javax.inject.Provider
    public Clock get() {
        return uptimeClock();
    }
}
